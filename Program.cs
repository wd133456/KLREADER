using System.Diagnostics;

namespace KLReader;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        // 批处理模式：KLReader.exe --auto <ip> <port> <目录> [间隔ms] [模型xml]
        if (args.Length > 0 && args[0].Equals("--auto", StringComparison.OrdinalIgnoreCase))
        {
            if (args.Length < 4)
            {
                Console.Error.WriteLine(
                    "用法：KLReader.exe --auto <ip> <port> <保存目录> [间隔ms] [模型xml]");
                return 64;
            }
            if (!int.TryParse(args[2], out int port))
            {
                Console.Error.WriteLine("端口号无效。");
                return 64;
            }
            int interval = args.Length > 4 && int.TryParse(args[4], out var iv) ? iv : 20;
            string? modelPath = args.Length > 5 ? args[5] : null;

            return AutoRunner.RunAsync(args[1], port, args[3], interval, modelPath)
                             .GetAwaiter().GetResult();
        }

        var others = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName)
            .Where(p => p.Id != Environment.ProcessId).ToList();
        if (others.Count > 0)
        {
            MessageBox.Show($"程序已在运行（PID {others[0].Id}），本实例将退出。", "单实例运行",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 1;
        }

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
        return 0;
    }
}
