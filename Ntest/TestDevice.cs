using Microsoft.Win32;

namespace KLReader.Ntest;

/// <summary>测试交换机串口识别：STMicroelectronics VID:PID 0483:5740。</summary>
public static class TestDeviceDetector
{
    public static string? FindPort()
    {
        try
        {
            using var root = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\USB");
            if (root is null) return null;
            foreach (string vendor in root.GetSubKeyNames())
            {
                if (!vendor.Contains("VID_0483", StringComparison.OrdinalIgnoreCase)) continue;
                using var vk = root.OpenSubKey(vendor);
                if (vk is null) continue;
                foreach (string product in vk.GetSubKeyNames())
                {
                    if (!product.Contains("PID_5740", StringComparison.OrdinalIgnoreCase)) continue;
                    using var pk = vk.OpenSubKey(product);
                    if (pk is null) continue;
                    foreach (string instance in pk.GetSubKeyNames())
                    {
                        using var ik = pk.OpenSubKey(instance + @"\Device Parameters");
                        string? port = ik?.GetValue("PortName")?.ToString();
                        if (!string.IsNullOrEmpty(port)) return port;
                    }
                }
            }
        }
        catch { /* ignore */ }
        return null;
    }
}
