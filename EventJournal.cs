namespace KeyEventLogger;

internal sealed record Stroke(DateTime Time, Keys Key, bool Down)
{
    public string Line => $"{Time:yyyy-MM-dd HH:mm:ss.fff}     {(Down ? "Basıldı    ↓" : "Bırakıldı  ↑")}     {Key}";
}

internal sealed class EventJournal
{
    private readonly HashSet<Keys> held = [];
    public List<Stroke> Entries { get; } = [];
    public int PressCount { get; private set; }
    public bool Recording { get; private set; }

    public void Switch(bool enabled) { Recording = enabled; ReleaseFocus(); }
    public void ReleaseFocus() => held.Clear();

    public Stroke? Capture(Keys key, bool down)
    {
        if (!Recording || !(down ? held.Add(key) : held.Remove(key))) return null;
        var stroke = new Stroke(DateTime.Now, key, down);
        Entries.Add(stroke);
        if (down) PressCount++;
        return stroke;
    }

    public void Clear() { Entries.Clear(); PressCount = 0; ReleaseFocus(); }

    public void Export(string path) =>
        File.WriteAllLines(path, Entries.Select(e => e.Line), new System.Text.UTF8Encoding(true));
}
