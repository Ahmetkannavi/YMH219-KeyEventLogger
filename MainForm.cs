namespace KeyEventLogger;

internal sealed class MainForm : Form
{
    private readonly EventJournal journal = new();
    private readonly ListBox events = new()
    {
        Dock = DockStyle.Fill, BackColor = Ui.Ink, ForeColor = Color.FromArgb(211, 246, 165),
        Font = new Font("Consolas", 12), BorderStyle = BorderStyle.None, IntegralHeight = false,
        HorizontalScrollbar = true, AccessibleName = "Tuş olayları", Margin = Padding.Empty
    };
    private readonly Label status = Ui.Label("", 13, true);
    private readonly Label counts = Ui.Label("", 10);
    private readonly Button start, stop, export, clear;

    public MainForm()
    {
        Ui.Window(this, "Tuş İzi • Key Event Logger", new(820, 550), new(680, 450));
        var layout = Ui.Rows(79, 46, 41, 31, -100, 32);
        Controls.Add(layout);
        layout.Controls.Add(Ui.Header("Tuş İzi", "Klavye olay gözlemcisi"), 0, 0);
        start = Ui.Button("Başlat", () => Switch(true), true);
        stop = Ui.Button("Durdur", () => Switch(false));
        clear = Ui.Button("Temizle", () => { journal.Clear(); events.Items.Clear(); RefreshSummary(); });
        export = Ui.Button("TXT kaydet…", Export);
        layout.Controls.Add(status, 0, 1);
        layout.Controls.Add(Ui.Bar(start, stop, clear, export), 0, 2);
        var headings = Ui.Label($"{"Zaman damgası",-28}{"Olay",-17}Tuş");
        headings.Font = events.Font;
        layout.Controls.Add(headings, 0, 3);
        layout.Controls.Add(events, 0, 4);
        layout.Controls.Add(counts, 0, 5);
        KeyPreview = true;
        KeyDown += (_, e) => RecordKey(e.KeyCode, true);
        KeyUp += (_, e) => RecordKey(e.KeyCode, false);
        Deactivate += (_, _) => { journal.ReleaseFocus(); RefreshSummary(); };
        Activated += (_, _) => RefreshSummary();
        RefreshSummary();
    }

    private void Switch(bool active)
    {
        journal.Switch(active);
        if (active) events.Focus();
        RefreshSummary();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        RecordKey(keyData & Keys.KeyCode, true);
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void RecordKey(Keys key, bool down)
    {
        if (ActiveForm != this) return;
        if (journal.Capture(key, down) is not { } item) return;
        events.Items.Add(item.Line);
        events.TopIndex = events.Items.Count - 1;
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        status.Text = !journal.Recording ? "Kayıt kapalı" : ActiveForm == this ? "Kayıt açık  •  Bir tuşa basın" : "Odak bekleniyor";
        start.Enabled = !journal.Recording;
        stop.Enabled = journal.Recording;
        export.Enabled = clear.Enabled = journal.Entries.Count > 0;
        counts.Text = $"{journal.PressCount} fiziksel basış     /     {journal.Entries.Count} olay     •     Yalnızca bu pencere";
    }

    private void Export()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin belgesi (*.txt)|*.txt", FileName = "tus-olaylari.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            journal.Export(dialog.FileName);
            counts.Text = $"{journal.Entries.Count} olay kaydedildi  •  {Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Dosya yazılamadı. Yazılabilir bir klasör seçin.\n" + ex.Message, Text);
        }
    }
}
