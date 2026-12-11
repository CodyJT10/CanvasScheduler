namespace CanvasScheduler.Lib;

public static class Scheduler
{
    public static int DaysUntil(DateTime dueDate, DateTime today) //How many days left til an assignment is due
    {
        return (dueDate.Date - today.Date).Days; //Subtracts the date so it correctly shows the days until the assignment is due
    }
}

//This is where Filters will be added later on, and other features similar