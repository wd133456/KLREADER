using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace KLReader.Ntest;

public sealed class XlsxSheet
{
    public string Name { get; set; } = "";
    public List<List<string>> Rows { get; set; } = [];
}

/// <summary>
/// 修复部分生成工具直接写入单元格文本导致的非法 XML 字符（如 T&lt;-25℃ 中的 '&lt;'）。
/// 只转义明显不是标签/实体开头的 '&lt;' 与 '&amp;'，不改动合法 XML 结构。
/// </summary>
public static class XmlTextRepair
{
    public static string Fix(string xml, out int count)
    {
        int n = 0;
        if (string.IsNullOrEmpty(xml) || xml.Contains("<![CDATA[", StringComparison.Ordinal))
        { count = 0; return xml; }
        string result = Regex.Replace(xml, @"&(?!(?:amp|lt|gt|quot|apos|#\d+|#x[0-9a-fA-F]+);)",
            _ => { n++; return "&amp;"; });
        result = Regex.Replace(result, @"<(?![A-Za-z_/!?])",
            _ => { n++; return "&lt;"; });
        count = n;
        return result;
    }
}

/// <summary>纯 BCL 的 xlsx 读取器（sharedStrings + 工作表 XML）。</summary>
public static class XlsxReader
{
    public static IReadOnlyList<XlsxSheet> Read(string path)
    {
        using var zip = ZipFile.OpenRead(path);
        var shared = new List<string>();
        var sst = zip.GetEntry("xl/sharedStrings.xml");
        if (sst is not null)
        {
            using var s = sst.Open();
            var doc = XDocument.Load(s);
            foreach (var si in doc.Descendants().Where(x => x.Name.LocalName == "si"))
                shared.Add(string.Concat(si.Descendants().Where(x => x.Name.LocalName == "t").Select(x => x.Value)));
        }

        var rels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var relEntry = zip.GetEntry("xl/_rels/workbook.xml.rels");
        if (relEntry is not null)
        {
            using var r = relEntry.Open();
            foreach (var el in XDocument.Load(r).Descendants().Where(x => x.Name.LocalName == "Relationship"))
                rels[Attr(el, "Id")] = Attr(el, "Target");
        }

        var result = new List<XlsxSheet>();
        var wbEntry = zip.GetEntry("xl/workbook.xml") ?? throw new InvalidDataException("缺少 xl/workbook.xml");
        using var wbStream = wbEntry.Open();
        var wb = XDocument.Load(wbStream);
        foreach (var sh in wb.Descendants().Where(x => x.Name.LocalName == "sheet"))
        {
            string name = Attr(sh, "name");
            string target = rels.GetValueOrDefault(Attr(sh, "id"), "");
            if (target.StartsWith('/')) target = target[1..];
            if (!target.StartsWith("xl/", StringComparison.OrdinalIgnoreCase)) target = "xl/" + target;
            var entry = zip.GetEntry(target)
                        ?? zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(target, StringComparison.OrdinalIgnoreCase));
            if (entry is null) continue;
            var sheet = new XlsxSheet { Name = name };
            using var st = entry.Open();
            var doc = XDocument.Load(st);
            foreach (var row in doc.Descendants().Where(x => x.Name.LocalName == "row"))
            {
                var cells = new List<string>();
                foreach (var c in row.Elements().Where(x => x.Name.LocalName == "c"))
                {
                    string type = Attr(c, "t");
                    string v = c.Elements().FirstOrDefault(x => x.Name.LocalName == "v")?.Value ?? "";
                    if (type == "s" && int.TryParse(v, out int idx) && idx >= 0 && idx < shared.Count) v = shared[idx];
                    else if (type == "inlineStr")
                        v = string.Concat(c.Descendants().Where(x => x.Name.LocalName == "t").Select(x => x.Value));
                    int col = ColumnOf(Attr(c, "r"));
                    while (cells.Count <= col) cells.Add("");
                    cells[col] = v;
                }
                sheet.Rows.Add(cells);
            }
            result.Add(sheet);
        }
        return result;
    }

    private static int ColumnOf(string reference)
    {
        int n = 0;
        foreach (char c in reference)
        {
            if (!char.IsLetter(c)) break;
            n = n * 26 + (char.ToUpperInvariant(c) - 'A' + 1);
        }
        return Math.Max(0, n - 1);
    }

    private static string Attr(XElement e, string local) =>
        e.Attributes().FirstOrDefault(a => a.Name.LocalName == local)?.Value ?? "";
}

public sealed class ModelPoint
{
    public string Tag { get; set; } = "";
    public string Set { get; set; } = "";
    public string Desc { get; set; } = "";
    public int AttrId { get; set; }
    public int Address { get; set; }
    public string AddressText { get; set; } = "";
    public int Length { get; set; } = 1;
    public string Type { get; set; } = "UINT16";
    public string Rw { get; set; } = "R";
    public string Unit { get; set; } = "";
    public string Data { get; set; } = "";
    public byte FunctionCode { get; set; } = 3;
}

public sealed class ModelDocument
{
    public string Name { get; set; } = "Device";
    public List<ModelPoint> Points { get; set; } = [];
}

public static class ModelBuilder
{
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["TAG"] = "Tag", ["位号"] = "Tag", ["标签"] = "Tag", ["属性名"] = "Tag",
        ["ATTRNAME"] = "Tag", ["ATTRIBUTENAME"] = "Tag", ["参数名"] = "Tag", ["属性标识"] = "Tag",
        ["二级功能"] = "Tag",
        ["SET"] = "Set", ["集合"] = "Set", ["SETINFONAME"] = "Set", ["属性集合"] = "Set",
        ["信息集合"] = "Set", ["属性集类别"] = "Set", ["属性集"] = "Set",
        ["DESC"] = "Desc", ["描述"] = "Desc", ["数据内容"] = "Desc", ["ATTRDESCRIPTION"] = "Desc",
        ["属性描述"] = "Desc", ["说明"] = "Desc", ["功能"] = "Desc",
        ["ADDRESS"] = "Address", ["寄存器地址"] = "Address", ["地址"] = "Address",
        ["MODBUS_ADDR"] = "Address", ["MODUBS_ADDR"] = "Address", ["MODBUSADDRESS"] = "Address",
        ["REGADDR"] = "Address", ["寄存器"] = "Address", ["寄存器起始地址"] = "Address",
        ["LENGTH"] = "Length", ["长度"] = "Length", ["REG_LEN"] = "Length",
        ["REGLEN"] = "Length", ["寄存器长度"] = "Length", ["字长"] = "Length",
        ["TYPE"] = "Type", ["类型"] = "Type", ["数据类型"] = "Type", ["DATATYPE"] = "Type",
        ["RW"] = "Rw", ["读写"] = "Rw", ["权限"] = "Rw", ["ACCESS"] = "Rw", ["读写权限"] = "Rw",
        ["面向用户只读"] = "Rw",
        ["UNIT"] = "Unit", ["单位"] = "Unit",
        ["ATTRID"] = "AttrId", ["属性ID"] = "AttrId", ["序号"] = "AttrId", ["ID"] = "AttrId",
        ["DATA"] = "Data", ["数据"] = "Data", ["默认值"] = "Data",
        // NIICA 需求表中与 XML 字段无关的列：显式忽略，避免被“说明/功能”等关键字误匹配
        ["问题"] = "Ignore", ["案件菜单"] = "Ignore", ["P3内分类"] = "Ignore",
        ["功能类别"] = "Ignore", ["EEPROM存储"] = "Ignore", ["EEPROM校验"] = "Ignore",
        ["字节"] = "Ignore", ["数据域说明"] = "Ignore", ["备注"] = "Ignore"
    };

    private static readonly string[] IgnoredHeaderChars = [" ", "\t", "\r", "\n", "(", ")", "（", "）", "*", ":", "：", "/", "\\", "-", "_"];

    /// <summary>支持 "TAG(位号)" / "MODBUS_ADDR(寄存器地址)" 这类中英文混合表头。</summary>
    private static string MapHeader(string raw)
    {
        string h = raw;
        foreach (string ch in IgnoredHeaderChars) h = h.Replace(ch, "");
        if (Aliases.TryGetValue(h, out string? mapped)) return mapped;
        int open = h.IndexOfAny(['(', '（']);
        int close = h.LastIndexOfAny([')', '）']);
        if (open >= 0 && close > open)
        {
            string inner = h[(open + 1)..close];
            if (Aliases.TryGetValue(inner, out mapped)) return mapped;
        }
        foreach (var key in Aliases.Keys.OrderByDescending(k => k.Length))
            if (h.Contains(key, StringComparison.OrdinalIgnoreCase)) return Aliases[key];
        return "";
    }

    public static ModelDocument FromSheet(XlsxSheet sheet)
    {
        var doc = new ModelDocument { Name = sheet.Name };
        if (sheet.Rows.Count == 0) return doc;

        string[] header = [];
        int headerRow = -1;
        int limit = Math.Min(20, sheet.Rows.Count);
        for (int r = 0; r < limit; r++)
        {
            var mapped = sheet.Rows[r].Select(MapHeader).ToArray();
            bool isHeader = mapped.Contains("Tag") && mapped.Contains("Address");
            if (isHeader) { header = mapped; headerRow = r; break; }
            if (headerRow < 0 && mapped.Any(x => x.Length > 0)) { header = mapped; headerRow = r; }
        }
        if (headerRow < 0) { header = sheet.Rows[0].Select(MapHeader).ToArray(); headerRow = 0; }
        string[] headerRaw = sheet.Rows[headerRow].Select(x => x.Trim()).ToArray();

        foreach (var row in sheet.Rows.Skip(headerRow + 1))
        {
            if (Enumerable.Range(0, Math.Min(row.Count, headerRaw.Length))
                    .Count(i => headerRaw[i].Length > 0 && row[i].Trim() == headerRaw[i]) >= 2) continue;
            var p = new ModelPoint();
            bool hasAddress = false;
            for (int i = 0; i < row.Count && i < header.Length; i++)
            {
                string v = row[i].Trim();
                switch (header[i])
                {
                    case "Tag": p.Tag = v; break;
                    case "Set": p.Set = NormalizeSet(v); break;
                    case "Desc": p.Desc = v; break;
                    case "AttrId": p.AttrId = int.TryParse(v, out int id) ? id : 0; break;
                    case "Address": p.AddressText = v; p.Address = ParseAddress(v); hasAddress = v.Length > 0; break;
                    case "Length": int.TryParse(v, out int len); p.Length = len <= 0 ? 1 : len; break;
                    case "Type": p.Type = NormalizeType(v); break;
                    case "Rw": p.Rw = NormalizeAccess(v); break;
                    case "Unit": p.Unit = v; break;
                    case "Data": p.Data = v; break;
                }
            }
            if (!hasAddress) continue;
            if (p.Tag.Length == 0) p.Tag = p.Desc.Length > 0 ? p.Desc : $"ATTR_{p.AttrId}";
            if (p.Desc.Length == 0) p.Desc = p.Tag;
            if (p.AttrId == 0 || doc.Points.Any(x => x.AttrId == p.AttrId))
            {
                int next = doc.Points.Count + 1;
                while (doc.Points.Any(x => x.AttrId == next)) next++;
                p.AttrId = next;
            }
            p.FunctionCode = FunctionCodeOf(p.AddressText);
            doc.Points.Add(p);
        }
        return doc;
    }

    private static string NormalizeType(string value)
    {
        string t = value.Trim().ToUpperInvariant();
        return t switch
        {
            "FLOAT" or "REAL" or "SINGLE" => "FLOAT32",
            "DOUBLE" => "FLOAT64",
            "INT" or "INTEGER" or "SHORT" => "INT16",
            "UINT" or "WORD" or "UNSIGNED" => "UINT16",
            "DWORD" or "UDINT" => "UINT32",
            "DINT" => "INT32",
            _ => t
        };
    }

    private static string NormalizeAccess(string value)
    {
        string t = value.Trim().ToUpperInvariant();
        if (t.Length == 0) return "";
        if (t.Contains('W') || t.Contains("写")) return "RW";
        if (t.Contains('R') || t.Contains("读")) return "RO";
        return t;
    }

    private static string NormalizeSet(string value)
    {
        string t = value.Trim();
        if (t.Length == 0) return "";
        if (t.Contains("静态")) return "STATIC";
        if (t.Contains("配置")) return "CONFIG";
        if (t.Contains("过程")) return "PROCESS";
        if (t.Contains("诊断")) return "DIAGNOSTIC";
        return t;
    }

    private static byte FunctionCodeOf(string addressText)
    {
        string s = addressText.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(s[2..], System.Globalization.NumberStyles.HexNumber, null, out int hex))
            s = hex.ToString();
        return int.TryParse(s, out int n) && n >= 30001 && n <= 39999 ? (byte)4 : (byte)3;
    }

    private static int ParseAddress(string s)
    {
        s = s.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && int.TryParse(s[2..],
                System.Globalization.NumberStyles.HexNumber, null, out int hex)) return hex;
        if (!int.TryParse(s, out int n)) return 0;
        if (n >= 30001 && n <= 39999) { n -= 30001; }
        else if (n >= 40001 && n <= 49999) { n -= 40001; }
        else if (n >= 310000 && n <= 365535) { n -= 310000; }
        else if (n >= 410000 && n <= 465535) { n -= 410000; }
        return n;
    }

    /// <summary>生成 NIICA 信息模型 XML（与 NTEST-NIICA 工具的结构一致）。</summary>
    public static string GenerateXml(ModelDocument doc)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<NIICADEVICE>");
        sb.AppendLine("  <NIICAFileHeader>");
        sb.AppendLine("    <version>1.0</version>");
        sb.AppendLine("    <revison>1.0</revison>");
        sb.AppendLine("    <Creator>NIICA</Creator>");
        sb.AppendLine("  </NIICAFileHeader>");
        sb.AppendLine("  <NIICADEVICETypeDescription>");
        foreach (var p in doc.Points)
        {
            sb.AppendLine("    <NIICAAttribute>");
            sb.AppendLine($"      <AttrID>{Xml(p.AttrId)}</AttrID>");
            sb.AppendLine($"      <TAG>{Xml(p.Tag)}</TAG>");
            sb.AppendLine($"      <AttrDescription>{Xml(p.Desc)}</AttrDescription>");
            sb.AppendLine($"      <DATATYPE>{Xml(p.Type)}</DATATYPE>");
            sb.AppendLine($"      <UNIT>{Xml(p.Unit)}</UNIT>");
            sb.AppendLine($"      <ACCESS>{Xml(p.Rw)}</ACCESS>");
            sb.AppendLine($"      <MODBUS_ADDR>{Xml(NiicaAddress(p))}</MODBUS_ADDR>");
            sb.AppendLine($"      <REG_LEN>{Xml(p.Length)}</REG_LEN>");
            sb.AppendLine($"      <SetInfoName>{Xml(p.Set)}</SetInfoName>");
            sb.AppendLine($"      <DATA>{Xml(p.Data)}</DATA>");
            sb.AppendLine("    </NIICAAttribute>");
        }
        sb.AppendLine("  </NIICADEVICETypeDescription>");
        sb.AppendLine("</NIICADEVICE>");
        return sb.ToString();
    }

    private static string NiicaAddress(ModelPoint p)
    {
        string s = p.AddressText.Trim();
        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(s[2..], System.Globalization.NumberStyles.HexNumber, null, out int hex)) return hex.ToString();
        if (int.TryParse(s, out int n)) return n < 10000 ? (n + (p.FunctionCode == 4 ? 30001 : 40001)).ToString() : n.ToString();
        return p.Address.ToString();
    }

    private static string Xml(object value) => System.Security.SecurityElement.Escape(value.ToString() ?? "") ?? "";

    public static byte[] CompileNdd(string xml)
    {
        using var ms = new MemoryStream();
        ms.Write(Encoding.ASCII.GetBytes("NDD1"));
        using (var gz = new GZipStream(ms, CompressionLevel.Optimal, true))
        {
            byte[] bytes = Encoding.UTF8.GetBytes(xml);
            gz.Write(bytes, 0, bytes.Length);
        }
        return ms.ToArray();
    }

    public static ModelDocument ParseXmlOrNdd(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        string xml;
        if (bytes.Length >= 4 && Encoding.ASCII.GetString(bytes, 0, 4) == "NDD1")
        {
            using var src = new MemoryStream(bytes, 4, bytes.Length - 4);
            using var gz = new GZipStream(src, CompressionMode.Decompress);
            using var dst = new MemoryStream();
            gz.CopyTo(dst);
            xml = Encoding.UTF8.GetString(dst.ToArray());
        }
        else xml = File.ReadAllText(path, Encoding.UTF8);

        xml = XmlTextRepair.Fix(xml, out _);
        var doc = XDocument.Parse(xml);
        var result = new ModelDocument { Name = doc.Root?.Attribute("Name")?.Value ?? "Device" };
        var niicaAttributes = doc.Descendants().Where(x => x.Name.LocalName == "NIICAAttribute").ToList();
        if (niicaAttributes.Count > 0)
        {
            foreach (var el in niicaAttributes)
            {
                string addrText = Child(el, "MODBUS_ADDR", "MODUBS_ADDR", "ADDRESS", "REGADDR");
                result.Points.Add(new ModelPoint
                {
                    AttrId = int.TryParse(Child(el, "AttrID"), out int id) ? id : result.Points.Count + 1,
                    Tag = Child(el, "TAG", "AttrID"),
                    Desc = Child(el, "AttrDescription", "Desc"),
                    Type = Child(el, "DATATYPE", "TYPE"),
                    Unit = Child(el, "UNIT"),
                    Rw = Child(el, "ACCESS", "RW"),
                    AddressText = addrText,
                    Address = ParseAddress(addrText),
                    FunctionCode = FunctionCodeOf(addrText),
                    Length = int.TryParse(Child(el, "REG_LEN", "LENGTH"), out int l) && l > 0 ? l : 1,
                    Set = Child(el, "SetInfoName", "Set"),
                    Data = Child(el, "DATA")
                });
            }
            return result;
        }
        foreach (var el in doc.Descendants().Where(x => x.Name.LocalName == "Point"))
        {
            result.Points.Add(new ModelPoint
            {
                Tag = Attr(el, "Tag"), Set = Attr(el, "Set"), Desc = Attr(el, "Desc"),
                Address = int.TryParse(Attr(el, "Address"), out int a) ? a : 0,
                Length = int.TryParse(Attr(el, "Length"), out int l) && l > 0 ? l : 1,
                Type = Attr(el, "Type"), Rw = Attr(el, "RW"), Unit = Attr(el, "Unit")
            });
        }
        return result;
    }

    private static string Child(XElement el, params string[] names)
    {
        foreach (var child in el.Elements())
            foreach (string name in names)
                if (child.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase)) return child.Value.Trim();
        return "";
    }

    private static string Attr(XElement e, string name) =>
        e.Attributes().FirstOrDefault(a => a.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase))?.Value ?? "";

    /// <summary>生成一个最小可用的 Excel 模板，便于客户按格式填写。</summary>
    public static void GenerateTemplateExcel(string path)
    {
        string[] headers = ["序号", "TAG(位号)", "AttrDescription(属性描述)", "DATATYPE(数据类型)",
            "UNIT(单位)", "ACCESS(读写)", "MODBUS_ADDR(寄存器地址)", "REG_LEN(长度)", "SetInfoName(集合)", "DATA(数据)"];
        string[][] sample =
        [
            ["1", "温度", "环境温度", "FLOAT32", "℃", "R", "40001", "1", "AI", ""],
            ["2", "设定值", "目标设定", "UINT16", "", "RW", "40003", "1", "AO", ""]
        ];
        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        static void Put(ZipArchive z, string name, string content)
        {
            var e = z.CreateEntry(name);
            using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
            w.Write(content);
        }
        Put(zip, "[Content_Types].xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
            "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
            "</Types>");
        Put(zip, "_rels/.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
            "</Relationships>");
        Put(zip, "xl/workbook.xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
            "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"仪表1\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
        Put(zip, "xl/_rels/workbook.xml.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
            "</Relationships>");
        var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
        int row = 1;
        foreach (var cells in new[] { headers }.Concat(sample))
        {
            sb.Append("<row r=\"").Append(row).Append("\">");
            for (int c = 0; c < cells.Length; c++)
            {
                string col = ((char)('A' + c)).ToString();
                sb.Append("<c r=\"").Append(col).Append(row).Append("\" t=\"inlineStr\"><is><t>").Append(cells[c]).Append("</t></is></c>");
            }
            sb.Append("</row>"); row++;
        }
        sb.Append("</sheetData></worksheet>");
        Put(zip, "xl/worksheets/sheet1.xml", sb.ToString());
    }
}

public sealed class ValidationReport
{
    public bool XsdOk { get; set; }
    public bool DeepOk { get; set; }
    public bool GenericModelOk { get; set; }
    public bool GenericModelChecked { get; set; }
    public bool IsNiica { get; set; }
    public bool DeepExecuted { get; set; }
    public List<string> Errors { get; } = [];
    public List<string> Warnings { get; } = [];
    public string Summary => !XsdOk ? "不通过（XSD 校验未通过）"
        : !DeepOk ? "不通过（深度校验未通过）"
        : Warnings.Count > 0 ? $"通过，但有 {Warnings.Count} 条警告"
        : "通过且符合通用信息模型（T0）";
}

/// <summary>XSD 校验 + NIICA 深度规则校验。</summary>
public static class NiicaValidator
{
    private const string EmbeddedXsd = """
        <?xml version="1.0" encoding="UTF-8"?>
        <xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="Device">
            <xs:complexType>
              <xs:sequence>
                <xs:element name="DataPoints" minOccurs="0" maxOccurs="unbounded">
                  <xs:complexType>
                    <xs:sequence>
                      <xs:element name="Point" minOccurs="0" maxOccurs="unbounded">
                        <xs:complexType>
                          <xs:attribute name="Tag" type="xs:string" use="required"/>
                          <xs:attribute name="Address" type="xs:integer" use="required"/>
                          <xs:attribute name="Length" type="xs:integer" use="required"/>
                          <xs:attribute name="Set" type="xs:string"/>
                          <xs:attribute name="Desc" type="xs:string"/>
                          <xs:attribute name="Type" type="xs:string"/>
                          <xs:attribute name="RW" type="xs:string"/>
                          <xs:attribute name="Unit" type="xs:string"/>
                        </xs:complexType>
                      </xs:element>
                    </xs:sequence>
                  </xs:complexType>
                </xs:element>
              </xs:sequence>
              <xs:attribute name="Name" type="xs:string"/>
            </xs:complexType>
          </xs:element>
          <xs:element name="NIICADEVICE">
            <xs:complexType>
              <xs:choice minOccurs="0" maxOccurs="unbounded">
                <xs:any namespace="##any" processContents="lax"/>
              </xs:choice>
            </xs:complexType>
          </xs:element>
        </xs:schema>
        """;

    public static ValidationReport Validate(string path)
    {
        var report = new ValidationReport();
        string xml;
        XDocument? parsed = null;
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            if (bytes.Length >= 4 && Encoding.ASCII.GetString(bytes, 0, 4) == "NDD1")
            {
                using var src = new MemoryStream(bytes, 4, bytes.Length - 4);
                using var gz = new GZipStream(src, CompressionMode.Decompress);
                using var dst = new MemoryStream();
                gz.CopyTo(dst);
                xml = Encoding.UTF8.GetString(dst.ToArray());
            }
            else xml = File.ReadAllText(path, Encoding.UTF8);
        }
        catch (Exception ex) { report.Errors.Add("读取文件失败：" + ex.Message); return report; }

        xml = XmlTextRepair.Fix(xml, out int repaired);
        if (repaired > 0) report.Warnings.Add($"XML 文本含 {repaired} 处未转义字符，已按 XML 规范修正（建议修复生成工具）");

        try
        {
            var schemaFile = Path.Combine(AppContext.BaseDirectory, "resource", "niica.xsd");
            var set = new XmlSchemaSet();
            using var sr = new StringReader(File.Exists(schemaFile) ? File.ReadAllText(schemaFile) : EmbeddedXsd);
            var schema = XmlSchema.Read(sr, (_, e) => report.Errors.Add("XSD：" + e.Message));
            if (schema is not null) set.Add(schema);
            set.Compile();
            parsed = XDocument.Parse(xml);
            report.IsNiica = parsed.Root?.Name.LocalName.Equals("NIICADEVICE", StringComparison.OrdinalIgnoreCase) == true
                || parsed.Descendants().Any(x => x.Name.LocalName == "NIICAAttribute");
            report.GenericModelChecked = !report.IsNiica;
            parsed.Validate(set, (_, e) => report.Errors.Add("XSD：" + e.Message));
            report.XsdOk = report.Errors.Count == 0;
        }
        catch (Exception ex) { report.Errors.Add("XSD 校验异常：" + ex.Message); report.XsdOk = false; }

        if (!report.XsdOk) return report;
        report.DeepExecuted = true;
        try
        {
            var model = ModelBuilder.ParseXmlOrNdd(path);
            if (model.Points.Count == 0) report.Errors.Add("深度校验：没有数据点");
            var seen = new HashSet<int>();
            foreach (var p in model.Points)
            {
                if (p.Tag.Length == 0) report.Errors.Add("存在空 TAG 的数据点");
                if (p.Length < 1) report.Errors.Add($"数据点 {p.Tag} 长度非法");
                if (p.Address < 0) report.Errors.Add($"数据点 {p.Tag} 地址非法");
                bool valid = p.Address is >= 0 and <= 9998 or >= 9000 and <= 55535;
                if (!valid) report.Errors.Add($"数据点 {p.Tag} 地址 {p.Address} 不在合法区间");
                if (p.Address + p.Length > 65535) report.Errors.Add($"数据点 {p.Tag} 首地址+长度越界");
                if (!seen.Add(p.Address)) report.Warnings.Add($"数据点 {p.Tag} 地址 {p.Address} 与其它点重复");
                if (!new[] { "UINT16", "INT16", "UINT32", "INT32", "FLOAT32", "FLOAT64", "STRING", "DATETIME" }
                        .Any(t => p.Type.Contains(t, StringComparison.OrdinalIgnoreCase)))
                    report.Warnings.Add($"数据点 {p.Tag} 类型 {p.Type} 未在已知类型清单内");
                if (p.Rw.Length == 0) report.Warnings.Add($"数据点 {p.Tag} 未声明读写权限");
            }
            if (report.IsNiica && !model.Points.Any(p => p.Tag.Contains("GENERAL_DEVICE_CODE", StringComparison.OrdinalIgnoreCase)))
                report.Warnings.Add("通用信息模型：没有配置 GENERAL_DEVICE_CODE");
            report.DeepOk = report.Errors.Count == 0;
            report.GenericModelOk = report.DeepOk && report.Warnings.Count == 0;
        }
        catch (Exception ex) { report.Errors.Add("深度校验异常：" + ex.Message); report.DeepOk = false; }
        return report;
    }

    /// <summary>把校验结论以注释插入 XML 首行之后；旧注释会被替换。</summary>
    public static string InjectComment(string xml, ValidationReport report)
    {
        string lines = string.Join("\n",
            $"<!-- 校验结果：{(report.XsdOk && report.DeepOk ? "通过" : "未通过")}",
            $"  XSD校验：{(report.XsdOk ? "通过" : "未通过")}",
            $"  解析校验：{(report.DeepExecuted ? (report.DeepOk ? "通过" : "未通过") : "未执行")}",
            report.Errors.Count == 0 ? "  错误：无" : "  错误：" + string.Join("；", report.Errors),
            report.Warnings.Count == 0 ? "  警告：无" : $"  警告：{report.Warnings.Count} 条",
            $"  校验时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss} -->");
        int firstNl = xml.IndexOf('\n');
        string body = firstNl < 0 ? xml : xml[(firstNl + 1)..];
        int commentEnd = body.IndexOf("-->", StringComparison.Ordinal);
        if (commentEnd >= 0 && body.TrimStart().StartsWith("<!--"))
            body = body[(body.IndexOf("-->", StringComparison.Ordinal) + 3)..].TrimStart('\r', '\n');
        return (firstNl < 0 ? xml : xml[..(firstNl + 1)]) + lines + "\n" + body;
    }
}
