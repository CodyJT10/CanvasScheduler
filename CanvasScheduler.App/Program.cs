using CanvasScheduler.Lib;

Console.WriteLine("=== Canvas Scheduler ===");

string? urlFeeder = Environment.GetEnvironmentVariable("CANVAS_FEED_URL");
if (string.IsNullOrEmpty(urlFeeder))
{
    Console.WriteLine("CANVAS_FEED_URL is not set.");
    return;
}

urlFeeder = urlFeeder.Replace("webcal://", "https://");

using HttpClient httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("CanvasScheduler/1.0");
string feedTextThrough = await httpClient.GetStringAsync(urlFeeder);

List<Assignment> assignments = FeedParser.Parse(feedTextThrough);

Console.WriteLine();
Console.WriteLine("Upcoming assignments:");
foreach (Assignment assignment in assignments)
{
    if (assignment.DueDate >= DateTime.Today)
    {
        int daysLeft = Scheduler.DaysUntil(assignment.DueDate, DateTime.Today);
        Console.WriteLine($"{assignment.DueDate:ddd MMM d h:mm tt}  {assignment.Name} ({assignment.Course}) - {daysLeft} day(s)");
    }
}