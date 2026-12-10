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

    [Fact]
    public void SplitSummary_WithCourse_SplitsNameAndCourse()
    {
        var (name, course) = FeedParser.SplitSummary("Lab 08 - Playlist [CS 1400]");
        Assert.Equal("Lab 08 - Playlist", name);
        Assert.Equal("CS 1400", course);
    }

    [Fact]
    public void ParseIcsDate_DateOnly_ReturnsThatDate()
    {
        Assert.Equal(new DateTime(2026, 12, 10), FeedParser.ParseIcsDate("20261210"));
    }

    [Fact]
    public void Parse_SkipsEventsThatAreNotAssignments()
    {
        string feed =
            "BEGIN:VCALENDAR\r\n" +
            "BEGIN:VEVENT\r\n" +
            "DTSTART:20261210T235900\r\n" +
            "SUMMARY:Lab 08 [CS 1400]\r\n" +
            "UID:event-assignment-1\r\n" +
            "END:VEVENT\r\n" +
            "BEGIN:VEVENT\r\n" +
            "DTSTART:20261211T100000\r\n" +
            "SUMMARY:Class meeting [CS 1400]\r\n" +
            "UID:event-calendar-event-2\r\n" +
            "END:VEVENT\r\n" +
            "END:VCALENDAR\r\n";

        List<Assignment> result = FeedParser.Parse(feed);

        Assert.Single(result);
        Assert.Equal("Lab 08", result[0].Name);
        Assert.Equal(new DateTime(2026, 12, 10, 23, 59, 0), result[0].DueDate);
    }
}