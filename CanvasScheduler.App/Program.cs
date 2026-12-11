using CanvasScheduler.Lib; //setx CANVAS_FEED_URL "https://snow.instructure.com/feeds/calendars/user_hPNrkyKAeKRfQABehKkYqINRE9BNcjbKbgrHin4v.ics"

Console.WriteLine("=== Canvas Scheduler ===");

string? urlFeeder = Environment.GetEnvironmentVariable("CANVAS_FEED_URL");  //"?" allows null to be held
if (string.IsNullOrEmpty(urlFeeder)) //Gives use to the "?" used in the previous string
{
    Console.WriteLine("CANVAS_FEED_URL is not set.");
    return;
}

urlFeeder = urlFeeder.Replace("webcal://", "https://"); //webcal is used instead of https because it is a calender feed

using HttpClient httpClient = new HttpClient(); //creates an http client to get the feed from Canvas
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("CanvasScheduler/1.0"); //Prevents the error 403 from Canvas
string feedTextThrough = await httpClient.GetStringAsync(urlFeeder);  //then this actually executes grabbing the feed from Canvas (Then strores it as a string)

List<Assignment> assignments = FeedParser.Parse(feedTextThrough); //gives the downloaded feed to the parser to make it a list of assignments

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