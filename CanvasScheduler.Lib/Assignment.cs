namespace CanvasScheduler.Lib;

public class Assignment // The "Note Card to fill in"
{
    public string Name { get; set; } = "";
    public string Course { get; set; } = "";
    public DateTime DueDate { get; set; }
    public double Points { get; set; } //Via Token Only
    public bool Submitted { get; set; } //Via Token Only
}