using CanvasScheduler.Lib;

namespace CanvasScheduler.Tests;

public class SchedulerTests
{
    [Fact]
    public void DaysUntil_DueInThreeDays_ReturnsThree()
    {
        DateTime today = new DateTime(2026, 12, 7);
        DateTime due = new DateTime(2026, 12, 10);
        Assert.Equal(3, Scheduler.DaysUntil(due, today));
    }
}