namespace CanvasScheduler.Lib;

public class Assignment
{
    public string Name { get; set; } = "";
    public string Course { get; set; } = "";
    public DateTime DueDate { get; set; }
    public double Points { get; set; }
    public bool Submitted { get; set; }
}