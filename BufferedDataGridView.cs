using System.Windows.Forms;

namespace KLReader;

/// <summary>
/// 开启双缓冲的 DataGridView。
/// WinForms 默认的 DataGridView 关闭了双缓冲，逐行 Rows.Add 时容易出现
/// 闪烁、行间空白带、滚动范围与实际行数不同步等绘制异常。
/// </summary>
public class BufferedDataGridView : DataGridView
{
    public BufferedDataGridView()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
    }
}
