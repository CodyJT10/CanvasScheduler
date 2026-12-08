namespace CanvasScheduler.Lib;

public static class Scheduler
{
    // How many days are left until an assignment is due
    public static int DaysUntil(DateTime dueDate, DateTime today)
    {
        return (dueDate.Date - today.Date).Days;
    }
}