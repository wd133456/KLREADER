using System.Text.Json;

namespace KLReader.Ntest;

/// <summary>仪表接入测试列表中的一台设备。</summary>
public sealed class IpEntry
{
    public string Ip { get; set; } = "";
    public string Mac { get; set; } = "";
    public string Host { get; set; } = "";
    public string Info { get; set; } = "";
    public string Ping { get; set; } = "";
    public string Listen { get; set; } = "";
    public string Probe { get; set; } = "";
    public string Status { get; set; } = "";

    public static readonly string[] Columns =
        ["IP地址", "MAC地址", "主机名·位号", "设备信息", "PING测试结果", "监听结果", "探测结果"];

    public string this[int index] => index switch
    {
        0 => Ip, 1 => Mac, 2 => Host, 3 => Info,
        4 => Ping, 5 => Listen, 6 => Probe, _ => ""
    };

    public void Merge(IpEntry other)
    {
        if (Mac.Length == 0) Mac = other.Mac;
        if (Host.Length == 0) Host = other.Host;
        if (Info.Length == 0) Info = other.Info;
        foreach (string tag in other.Listen.Split('；', StringSplitOptions.RemoveEmptyEntries))
            Listen = Append(Listen, tag);
        foreach (string tag in other.Probe.Split('；', StringSplitOptions.RemoveEmptyEntries))
            Probe = Append(Probe, tag);
        if (Ping.Length == 0) Ping = other.Ping;
        if (Status.Length == 0) Status = other.Status;
    }

    public static string Append(string field, string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return field;
        var parts = field.Split('；', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Contains(tag)) return field;
        return field.Length == 0 ? tag + "；" : field + tag + "；";
    }
}

/// <summary>安装目录下的 ip_list.json：初始窗口发布给子窗口的「仪表IP」下拉备选项。</summary>
public static class IpListStore
{
    public static string Path => System.IO.Path.Combine(AppContext.BaseDirectory, "ip_list.json");

    public static List<IpEntry> Load()
    {
        try
        {
            if (!File.Exists(Path)) return [];
            return JsonSerializer.Deserialize<List<IpEntry>>(File.ReadAllText(Path)) ?? [];
        }
        catch { return []; }
    }

    public static void Save(IEnumerable<IpEntry> entries)
    {
        try
        {
            File.WriteAllText(Path, JsonSerializer.Serialize(entries.ToList(),
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* 发布失败不影响测试 */ }
    }

    public static IEnumerable<string> PublishedItems()
    {
        foreach (var e in Load())
            if (!string.IsNullOrWhiteSpace(e.Ip))
                yield return string.IsNullOrWhiteSpace(e.Host) ? e.Ip : $"{e.Ip}（{e.Host}）";
    }
}
