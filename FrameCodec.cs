using System.Globalization;
using System.Text;

namespace KLReader;

/// <summary>
/// 原始报文（HEX）的解析/格式化工具：手输报文 → 完整 ADU，回包 → 人话解释。
/// 主窗体的「工具 → 原始报文调试」窗口全部走这里。
/// </summary>
public static class FrameCodec
{
    /// <summary>解析十六进制字符串，容忍空格、逗号、0x 前缀和换行。</summary>
    public static byte[]? ParseHex(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var sb = new StringBuilder();
        string s = text.Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                      .Replace("0X", "", StringComparison.OrdinalIgnoreCase);

        foreach (char c in s)
        {
            if (char.IsWhiteSpace(c) || c is ',' or '-' or ':' or ';') continue;
            if (!Uri.IsHexDigit(c)) return null;
            sb.Append(c);
        }

        if (sb.Length == 0 || sb.Length % 2 != 0) return null;

        var result = new byte[sb.Length / 2];
        for (int i = 0; i < result.Length; i++)
            result[i] = byte.Parse(sb.ToString(i * 2, 2), NumberStyles.HexNumber);
        return result;
    }

    public static string ToHex(byte[] data) =>
        string.Join(" ", data.Select(b => b.ToString("X2")));

    /// <summary>
    /// 自动识别三种手输写法，产出完整 ADU：
    /// ① 传统报文 01 03 00 00 00 02（首字节从站地址）② 纯 PDU 03 00 00 00 02 ③ 完整 ADU。
    /// </summary>
    public static bool TryBuildAdu(byte[] bytes, ModbusTcpClient client,
                                   out byte[] adu, out string form)
    {
        adu = [];
        form = "";

        if (bytes.Length == 0) return false;

        // 完整 ADU：第 3、4 字节是协议标识 00 00，且总长 ≥ 8
        if (bytes.Length >= 8 && bytes[2] == 0 && bytes[3] == 0)
        {
            adu = bytes;
            form = "完整 ADU";
            return true;
        }

        if (bytes.Length >= 6)
        {
            adu = client.WrapPdu(bytes[1..], bytes[0]);
            form = $"传统报文（从站 {bytes[0]}）";
            return true;
        }

        adu = client.WrapPdu(bytes);
        form = "纯 PDU";
        return true;
    }

    /// <summary>对回包（完整 ADU）做一句人话解释。</summary>
    public static string DescribeResponse(byte[] adu)
    {
        if (adu.Length < 8) return "";

        byte fc = adu[7];
        if ((fc & 0x80) != 0)
        {
            byte code = adu.Length > 8 ? adu[8] : (byte)0;
            return $"异常响应：功能码 0x{fc & 0x7F:X2}，异常码 {code}（{ExceptionText(code)}）";
        }

        switch (fc)
        {
            case 0x03 or 0x04 when adu.Length >= 9:
            {
                int byteCount = adu[8];
                var vals = new List<string>();
                for (int i = 0; i + 1 < byteCount && 9 + i + 1 < adu.Length; i += 2)
                    vals.Add(((adu[9 + i] << 8) | adu[10 + i]).ToString());
                return $"正常响应：{byteCount} 字节，寄存器值 = {string.Join(", ", vals)}";
            }
            case 0x06 when adu.Length >= 12:
                return $"正常响应：写单寄存器回显 地址={((adu[8] << 8) | adu[9])} 值={((adu[10] << 8) | adu[11])}";
            case 0x10 when adu.Length >= 12:
                return $"正常响应：写多寄存器回显 地址={((adu[8] << 8) | adu[9])} 数量={((adu[10] << 8) | adu[11])}";
            default:
                return $"正常响应：功能码 0x{fc:X2}，{adu.Length} 字节";
        }
    }

    /// <summary>对发送帧（完整 ADU）做一句人话解释。</summary>
    public static string DescribeRequest(byte[] adu)
    {
        if (adu.Length < 9) return "";

        byte fc = adu[7];
        switch (fc)
        {
            case 0x03 or 0x04:
                return $"请求：读{(fc == 0x03 ? "保持" : "输入")}寄存器 起始={((adu[8] << 8) | adu[9])} " +
                       $"数量={((adu[10] << 8) | adu[11])}";
            case 0x06:
                return $"请求：写单寄存器 地址={((adu[8] << 8) | adu[9])} 值={((adu[10] << 8) | adu[11])}";
            case 0x10:
                return $"请求：写多寄存器 地址={((adu[8] << 8) | adu[9])} 数量={((adu[10] << 8) | adu[11])}";
            default:
                return $"请求：功能码 0x{fc:X2}";
        }
    }

    public static string ExceptionText(byte code) => code switch
    {
        1 => "非法功能码",
        2 => "非法数据地址",
        3 => "非法数据值",
        4 => "从站设备故障",
        5 => "已确认",
        6 => "从站忙",
        8 => "存储奇偶校验错误",
        10 => "网关路径不可用",
        11 => "网关目标设备无响应",
        _ => "未知"
    };
}
