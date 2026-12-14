using System.Xml.Linq;
using KLReader.Ntest;

namespace KLReader;

/// <summary>
/// 设备描述文件（KL XML）解析器。
/// 不同型号仪表的 XML 结构可能略有差异，这里按关键词宽松匹配：
/// 只要某个元素/属性里同时带有「地址」和「名称/类型」信息，就当成一条寄存器属性。
/// </summary>
public static class DeviceModel
{
    private static readonly string[] AddrKeys =
        ["modbusaddress", "modbusaddr", "regaddress", "regaddr", "address", "addr", "register", "reg"];

    private static readonly string[] NameKeys =
        ["tag", "attrid", "name", "identifier", "parametertag"];

    private static readonly string[] TypeKeys = ["datatype", "type", "dtype"];

    private static readonly string[] LenKeys =
        ["reglen", "length", "len", "regcount", "registernum", "wordcount", "size"];

    private static readonly string[] UnitKeys = ["unit", "engineeringunit", "eu"];
    private static readonly string[] AccessKeys = ["access", "permission", "readwrite"];
    private static readonly string[] DescKeys = ["attrdescription", "description", "desc", "comment"];
    private static readonly string[] SetKeys = ["setinfoname", "attributeset", "setname", "set"];

    /// <summary>解析 XML 文件，返回寄存器列表（按 AttrID 或地址排序）。</summary>
    public static List<RegisterItem> Load(string path)
    {
        var doc = XDocument.Parse(XmlTextRepair.Fix(File.ReadAllText(path), out _));
        return Parse(doc);
    }

    public static List<RegisterItem> Parse(XDocument doc)
    {
        var items = new List<RegisterItem>();

        foreach (var el in doc.Descendants())
        {
            var map = Collect(el);

            string? addrText = Pick(map, AddrKeys);
            if (addrText is null) continue;
            if (!TryParseAddress(addrText, out int address)) continue;

            byte fc;
            int offset;
            if (address >= 40001) { fc = 0x03; offset = address - 40001; }
            else if (address >= 30001) { fc = 0x04; offset = address - 30001; }
            else { fc = 0x03; offset = address; }

            string typeName = Pick(map, TypeKeys) ?? "";
            int length = 0;
            if (int.TryParse(Pick(map, LenKeys), out int len) && len > 0) length = len;
            if (length <= 0) length = WordsOf(typeName);

            items.Add(new RegisterItem(
                fc,
                address,
                length,
                Pick(map, NameKeys) ?? address.ToString(),
                typeName,
                Pick(map, UnitKeys) ?? "",
                (Pick(map, AccessKeys) ?? "").ToUpperInvariant(),
                Pick(map, SetKeys) ?? "",
                Pick(map, DescKeys) ?? "",
                int.TryParse(Pick(map, ["attrid"]), out int id) ? id : 0));
        }

        // 去重：同一功能码 + 偏移 + 长度 + 类型只保留一条
        var seen = new HashSet<string>();
        var unique = new List<RegisterItem>(items.Count);
        foreach (var it in items)
        {
            string key = $"{it.FunctionCode}|{it.Offset}|{it.Length}|{it.DataType}";
            if (seen.Add(key)) unique.Add(it);
        }

        if (unique.Count > 0 && unique.All(x => x.AttrId > 0))
            unique.Sort((a, b) => a.AttrId.CompareTo(b.AttrId));
        else
            unique.Sort((a, b) => a.FunctionCode != b.FunctionCode
                ? a.FunctionCode.CompareTo(b.FunctionCode)
                : a.Address.CompareTo(b.Address));

        return unique;
    }

    /// <summary>收集一个元素的属性表：自身 Attribute + 只有一个文本值的子元素。</summary>
    private static Dictionary<string, string> Collect(XElement el)
    {
        var map = new Dictionary<string, string>();

        foreach (var a in el.Attributes())
            map[Normalize(a.Name.LocalName)] = a.Value.Trim();

        foreach (var child in el.Elements())
        {
            if (child.HasElements) continue;
            string text = child.Value.Trim();
            if (text.Length == 0) continue;
            map.TryAdd(Normalize(child.Name.LocalName), text);
        }

        return map;
    }

    private static string? Pick(Dictionary<string, string> map, string[] keys)
    {
        foreach (var k in keys)
            if (map.TryGetValue(k, out var v) && v.Length > 0)
                return v;
        return null;
    }

    private static string Normalize(string s) =>
        new(s.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    /// <summary>支持 "40001"、"0x9C41" 这类写法。</summary>
    private static bool TryParseAddress(string text, out int address)
    {
        text = text.Trim();
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(text[2..], System.Globalization.NumberStyles.HexNumber,
                                null, out address);
        return int.TryParse(text, out address);
    }

    /// <summary>XML 未给 REG_LEN 时，按数据类型推断占用寄存器数。</summary>
    private static int WordsOf(string dataType)
    {
        string t = Normalize(dataType);
        if (t.Contains("float64") || t is "double" or "f64") return 4;
        if (t.Contains("float32") || t is "float" or "real" or "f32") return 2;
        if (t.Contains("uint32") || t is "udint" or "u32") return 2;
        if (t.Contains("int32") || t is "dint" or "i32") return 2;
        if (t.Contains("string") || t is "str" or "char") return 1;
        return 1;
    }
}
