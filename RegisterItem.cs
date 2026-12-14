namespace KLReader;

/// <summary>
/// 一条寄存器属性定义。
/// 地址为绝对地址（40001 起为 4x 保持寄存器，30001 起为 3x 输入寄存器）。
/// </summary>
public sealed record RegisterItem(
    byte FunctionCode,
    int Address,
    int Length,
    string Name,
    string DataType = "",
    string Unit = "",
    string Access = "",
    string Set = "",
    string Description = "",
    int AttrId = 0)
{
    /// <summary>0 基偏移（40001/30001 对应 0）。</summary>
    public ushort Offset => FunctionCode == 0x04
        ? (ushort)(Address - 30001)
        : (ushort)(Address - 40001);

    public string Area => FunctionCode == 0x04 ? "3x 输入寄存器" : "4x 保持寄存器";
}
