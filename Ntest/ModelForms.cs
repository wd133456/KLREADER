namespace KLReader.Ntest;

/// <summary>
/// 「生成信息模型」/「校验信息模型」两个窗体共用的小工具：内置示例文件的临时路径。
/// 界面控件本身已全部搬到各自的 Designer 文件里，这里只留数据相关的辅助方法。
/// </summary>
internal static class ModelUi
{
    public static string SampleExcelPath() => Path.Combine(Path.GetTempPath(), "klreader_model_sample.xlsx");

    public static string SampleXmlPath() => Path.Combine(Path.GetTempPath(), "klreader_model_sample.xml");
}
