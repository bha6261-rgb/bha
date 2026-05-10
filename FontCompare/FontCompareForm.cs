using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

public class FontCompareForm : Form
{
    private const string SampleText = "あいうえお　アイウエオ　ABC abc 123\n漢字テスト　明朝とゴシックの比較";

    private readonly Font gothicFont = new Font("MS PGothic", 14F);
    private readonly Font minchoFont = new Font("MS PMincho", 14F);
    private readonly PrintDocument printDocument = new PrintDocument();

    public FontCompareForm()
    {
        Text = "フォント比較: MS PGothic vs MS PMincho";
        ClientSize = new Size(700, 420);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUI();

        printDocument.PrintPage += OnPrintPage;
    }

    private void BuildUI()
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        // --- Gothic block ---
        var gothicGroup = new GroupBox
        {
            Text = $"MS PGothic  (実際のフォント名: {gothicFont.Name})",
            Font = new Font("MS PGothic", 9F),
            Bounds = new Rectangle(20, 20, 640, 140),
        };
        var gothicLabel = new Label
        {
            Text = SampleText,
            Font = gothicFont,
            AutoSize = false,
            Bounds = new Rectangle(10, 25, 620, 100),
        };
        gothicGroup.Controls.Add(gothicLabel);

        // --- Mincho block ---
        var minchoGroup = new GroupBox
        {
            Text = $"MS PMincho  (実際のフォント名: {minchoFont.Name})",
            Font = new Font("MS PMincho", 9F),
            Bounds = new Rectangle(20, 180, 640, 140),
        };
        var minchoLabel = new Label
        {
            Text = SampleText,
            Font = minchoFont,
            AutoSize = false,
            Bounds = new Rectangle(10, 25, 620, 100),
        };
        minchoGroup.Controls.Add(minchoLabel);

        // --- Info label ---
        var infoLabel = new Label
        {
            Text = "※ MS P明朝は縦線が太く横線が細い。MS Pゴシックは縦横ほぼ均等な線幅です。",
            Font = new Font("MS PGothic", 8.5F),
            Bounds = new Rectangle(20, 335, 640, 20),
            ForeColor = Color.DimGray,
        };

        // --- Print button ---
        var printBtn = new Button
        {
            Text = "印刷プレビュー",
            Bounds = new Rectangle(20, 365, 120, 30),
        };
        printBtn.Click += (_, _) =>
        {
            using var preview = new PrintPreviewDialog { Document = printDocument };
            preview.ShowDialog(this);
        };

        panel.Controls.AddRange(new Control[]
            { gothicGroup, minchoGroup, infoLabel, printBtn });
        Controls.Add(panel);
    }

    private void OnPrintPage(object sender, PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        float y = 60;

        g.DrawString("【フォント比較 印刷テスト】", new Font("MS PGothic", 14F, FontStyle.Bold),
            Brushes.Black, 60, y);
        y += 50;

        g.DrawString("MS PGothic (ゴシック)", new Font("MS PGothic", 10F), Brushes.Gray, 60, y);
        y += 20;
        g.DrawString(SampleText, gothicFont, Brushes.Black, 60, y);
        y += 80;

        g.DrawString("MS PMincho (明朝)", new Font("MS PMincho", 10F), Brushes.Gray, 60, y);
        y += 20;
        g.DrawString(SampleText, minchoFont, Brushes.Black, 60, y);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            gothicFont.Dispose();
            minchoFont.Dispose();
            printDocument.Dispose();
        }
        base.Dispose(disposing);
    }
}
