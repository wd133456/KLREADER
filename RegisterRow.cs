namespace KLReader;

/// <summary>一条寄存器的读取结果（对应表格里的一行）。</summary>
public sealed class RegisterRow
{
    public required string Name { get; init; }
    public string Set { get; init; } = "";
    public string Description { get; init; } = "";
    public required int Address { get; init; }
    public required int Length { get; init; }
    public string DataType { get; init; } = "";
    public string Access { get; init; } = "";
    public string Unit { get; init; } = "";
    public string Value { get; init; } = "";
    public string RawHex { get; init; } = "";
    public string Result { get; init; } = "";
    public string Detail { get; init; } = "";
    public byte FunctionCode { get; init; }
    public bool HasData { get; init; }
    public bool Success { get; init; } = true;

    public string AddressText => Address.ToString();

    public static RegisterRow From(RegisterItem it, ushort[] regs,
                                   bool byteLittle = false, bool wordLittle = false,
                                   string? detail = null)
    {
        bool hasData = regs.Any(r => r != 0);
        string value = ModbusTcpClient.FormatValue(regs, it.DataType, byteLittle, wordLittle);

        return new RegisterRow
        {
            Name = it.Name,
            Set = it.Set,
            Description = it.Description,
            Address = it.Address,
            Length = it.Length,
            DataType = string.IsNullOrEmpty(it.DataType) ? "" : it.DataType.ToUpperInvariant(),
            Access = it.Access,
            Unit = it.Unit,
            Value = value,
            RawHex = "[" + string.Join(",", regs.Select(r => r.ToString("X4"))) + "]",
            Result = "成功",
            Detail = detail ?? "Success",
            FunctionCode = it.FunctionCode,
            HasData = hasData,
            Success = true
        };
    }

    public static RegisterRow Failed(RegisterItem it, string note) => new()
    {
        Name = it.Name,
        Set = it.Set,
        Description = it.Description,
        Address = it.Address,
        Length = it.Length,
        DataType = string.IsNullOrEmpty(it.DataType) ? "" : it.DataType.ToUpperInvariant(),
        Access = it.Access,
        Unit = it.Unit,
        Value = "",
        RawHex = "",
        Result = "失败",
        Detail = note,
        FunctionCode = it.FunctionCode,
        HasData = false,
        Success = false
    };
}
