namespace KLReader;

/// <summary>
/// 实测寄存器地图（由 mapscan 精确长度探针扫出，共 88 条）。
/// 规律：4x 区 86 条（40001~41023），3x 区 2 条（31000、31002）。
/// 前 17 条对应厂商 XML 基础信息模型，其余为设备实现但未在模型文件中公开的属性。
/// </summary>
public static class RegisterMap
{
    private static readonly (int Address, int Length, string Name)[] HoldingRegisters =
    [
        // ---- 厂商 XML 基础信息模型（17 条中的 16 条，均在 4x）----
        (40001, 16, "TAG_NAME 设备位号"),
        (40017,  4, "INSTAL_DATE 安装日期"),
        (40051, 16, "DEVICE_MODEL 设备型号"),
        (40101,  4, "SW_REV 软件版本"),
        (40105,  4, "HW_REV 硬件版本"),
        (40117,  4, "DD_REV 设备描述文件版本"),
        (40201,  2, "DEVICE_MAN_ID 制造商ID"),
        (40203, 18, "DEVICE_MAN 制造商名称"),
        (40221,  4, "SER_NUM 设备序列号"),
        (40251,  2, "RANGE_LOWER 量程下限"),
        (40253,  2, "RANGE_UPPER 量程上限"),
        (40501,  2, "PV_OUT_STATUS 过程值状态"),
        (40651,  2, "SIMULATE_VALUE 仿真值"),
        (40653,  2, "SIMULATE_STATUS 仿真状态"),
        (40901,  2, "PV_OUT_PERCENT 测量值百分比"),
        (40903,  2, "PV_OUT 过程测量值"),

        // ---- 其余实测存在的属性（厂商扩展，名称未知）----
        (40067,  2, ""),
        (40069,  2, ""),
        (40071,  2, ""),
        (40109,  4, ""),
        (40113,  4, ""),
        (40121,  4, ""),
        (40125,  4, ""),
        (40129,  4, ""),
        (40151,  2, ""),
        (40301,  2, ""),
        (40303,  2, ""),
        (40351,  2, ""),
        (40353,  2, ""),
        (40401,  2, ""),
        (40403,  2, ""),
        (40405,  2, ""),
        (40407,  2, ""),
        (40409,  2, ""),
        (40451,  2, ""),
        (40453,  2, ""),
        (40455,  2, ""),
        (40457,  2, ""),
        (40461,  2, ""),
        (40463,  2, ""),
        (40503,  2, ""),
        (40505,  2, ""),
        (40507,  2, ""),
        (40509,  2, ""),
        (40511,  2, ""),
        (40513,  2, ""),
        (40515,  2, ""),
        (40517,  2, ""),
        (40541,  2, ""),
        (40543,  2, ""),
        (40575,  2, ""),
        (40577,  2, ""),
        (40579,  2, ""),
        (40581,  2, ""),
        (40601,  2, ""),
        (40655,  2, ""),
        (40701,  2, ""),
        (40703,  2, ""),
        (40751,  2, ""),
        (40801,  2, ""),
        (40803,  2, ""),
        (40805,  2, ""),
        (40807,  2, ""),
        (40809,  2, ""),
        (40811,  2, ""),
        (40813,  2, ""),
        (40815,  2, ""),
        (40817,  2, ""),
        (40819,  2, ""),
        (40821,  2, ""),
        (40823,  2, ""),
        (40851,  2, ""),
        (40853,  2, ""),
        (40855,  2, ""),
        (40891,  2, ""),
        (40893,  2, ""),
        (40895,  2, ""),
        (40897,  2, ""),
        (40899,  2, ""),
        (40905,  2, ""),
        (40907,  2, ""),
        (40909,  2, ""),
        (40911,  2, ""),
        (40913,  2, ""),
        (40915,  2, ""),
        (40941,  2, ""),
    ];

    private static readonly (int Address, int Length, string Name)[] InputRegisters =
    [
        (31000, 2, ""),
        (31002, 2, ""),
    ];

    /// <summary>全部寄存器定义，按功能码、地址升序排列。</summary>
    public static IReadOnlyList<RegisterItem> All { get; } = Build();

    private static List<RegisterItem> Build()
    {
        var list = new List<RegisterItem>(HoldingRegisters.Length + InputRegisters.Length);
        foreach (var (addr, len, name) in HoldingRegisters)
            list.Add(new RegisterItem(0x03, addr, len, name));
        foreach (var (addr, len, name) in InputRegisters)
            list.Add(new RegisterItem(0x04, addr, len, name));
        return list.OrderBy(x => x.FunctionCode).ThenBy(x => x.Address).ToList();
    }
}
