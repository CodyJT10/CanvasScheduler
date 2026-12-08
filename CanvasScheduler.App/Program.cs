using CanvasScheduler.Lib;

Console.WriteLine("=== Canvas Scheduler ===");
DateTime sampleDue = DateTime.Today.AddDays(3);
Console.WriteLine("Days until sample assignment is due: " + Scheduler.DaysUntil(sampleDue, DateTime.Today));
