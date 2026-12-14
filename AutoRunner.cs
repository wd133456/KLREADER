using System.Diagnostics;
using System.Text;

namespace KLReader;

/// <summary>
/// 批处理模式（无界面）：连接 → 读取全部寄存器 → 导出 CSV → 写日志。
/// 用法：KLReader.exe --auto &lt;ip&gt; &lt;port&gt; &lt;保存目录&gt; [间隔ms] [模型xml]
/// 退出码：0 成功，1 连接失败，2 读取失败。
/// </summary>
public static class AutoRunner
{
    public static async Task<int> RunAsync(string host, int port, string folder,
                                          int interval, string? modelPath = null)
    {
        var log = new StringBuilder();
        try { Console.OutputEncoding = Encoding.UTF8; } catch { /* 无控制台时忽略 */ }

        void L(string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
            log.AppendLine(line);
            Console.WriteLine(line);
        }

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception ex)
        {
            L($"无法创建目录 {folder}：{ex.Message}");
            return 2;
        }

        string logPath = Path.Combine(folder, $"KL_auto_{DateTime.Now:yyyyMMdd_HHmmss}.log");

        using var client = new ModbusTcpClient();
        L($"目标设备 {host}:{port}");

        var sw = Stopwatch.StartNew();
        try
        {
            await client.ConnectAsync(host, port, 3000);
            await client.ReadHoldingAsync(0, 16);          // 协议自检
            sw.Stop();
            L($"连接成功（{sw.ElapsedMilliseconds} ms），协议自检通过");
        }
        catch (Exception ex)
        {
            L($"连接失败：{ex.Message}");
            TryWriteLog(logPath, log);
            return 1;
        }

        // 优先使用指定的模型文件，否则回退到内置默认地图
        List<RegisterItem> items;
        string modelSource;
        if (!string.IsNullOrWhiteSpace(modelPath) && File.Exists(modelPath))
        {
            try
            {
                items = DeviceModel.Load(modelPath!);
                modelSource = Path.GetFileName(modelPath!);
                if (items.Count == 0) throw new InvalidOperationException("解析结果为空");
                L($"模型文件：{modelPath}（{items.Count} 条属性）");
            }
            catch (Exception ex)
            {
                L($"模型文件解析失败：{ex.Message}，回退到内置默认地图");
                items = RegisterMap.All.ToList();
                modelSource = "内置默认地图";
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(modelPath))
                L($"模型文件不存在：{modelPath}，使用内置默认地图");
            items = RegisterMap.All.ToList();
            modelSource = "内置默认地图";
        }

        L($"开始读取 {items.Count} 条寄存器（间隔 {interval} ms）");

        var rows = new List<RegisterRow>(items.Count);
        int ok = 0, fail = 0, nonzero = 0;
        var sw2 = Stopwatch.StartNew();

        foreach (var it in items)
        {
            try
            {
                ushort[] regs = it.FunctionCode == 0x04
                    ? await client.ReadInputAsync(it.Offset, (ushort)it.Length)
                    : await client.ReadHoldingAsync(it.Offset, (ushort)it.Length);

                var row = RegisterRow.From(it, regs);
                rows.Add(row);
                ok++;
                if (row.HasData) nonzero++;
            }
            catch (ModbusException ex)
            {
                rows.Add(RegisterRow.Failed(it, $"异常码 {ex.ExceptionCode}"));
                fail++;
                L($"[{it.Address}] {ex.Message}");
            }
            catch (Exception ex)
            {
                L($"读取中断：{ex.Message}");
                TryWriteLog(logPath, log);
                return 2;
            }

            if (interval > 0) await Task.Delay(interval);
        }

        sw2.Stop();
        L($"读取完成：成功 {ok} / 失败 {fail}，含非零数据 {nonzero} 条，" +
          $"耗时 {sw2.Elapsed.TotalSeconds:F2} s");

        string csv = CsvExporter.BuildFileName(folder);
        try
        {
            CsvExporter.Write(csv, rows, $"{host}:{port}", modelSource);
            L($"已保存：{csv}");
        }
        catch (Exception ex)
        {
            L($"写文件失败：{ex.Message}");
            TryWriteLog(logPath, log);
            return 2;
        }

        foreach (var r in rows.Where(r => r.HasData))
            L($"  非零  {r.Address,-6} len={r.Length,-3} raw={r.RawHex,-24} " +
              $"value={r.Value}");

        TryWriteLog(logPath, log);
        return fail == 0 ? 0 : 2;
    }

    private static void TryWriteLog(string path, StringBuilder log)
    {
        try
        {
            File.WriteAllText(path, log.ToString(),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch { /* 日志失败不影响主流程 */ }
    }
}
