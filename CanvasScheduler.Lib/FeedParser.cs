using System.Globalization;

namespace CanvasScheduler.Lib;

public static class FeedParser
{
    // Turns the text of a Canvas calendar feed (.ics) into a list of assignments
    public static List<Assignment> Parse(string icsTextFocusMode)
    {
        List<Assignment> assignments = new List<Assignment>();
        string[] linePrev = UnfoldLines(icsTextFocusMode);

        Assignment? currentAction = null;
        bool isAssignment = false;

        foreach (string lineAtef in linePrev)
        {
            if (lineAtef == "BEGIN:VEVENT")
            {
                currentAction = new Assignment();     // start a new event
                isAssignment = false;
            }
            else if (lineAtef == "END:VEVENT")
            {
                if (currentAction != null && isAssignment)
                {
                    assignments.Add(currentAction);   // keep it only if it's an assignment
                }
                currentAction = null;
            }
            else if (currentAction != null)
            {
                int colonForLineAtef = lineAtef.IndexOf(':');
                if (colonForLineAtef < 0)
                {
                    continue;
                }

                string fieldForLineAtef = lineAtef.Substring(0, colonForLineAtef);    // like "SUMMARY"
                string valueForLineAtef = lineAtef.Substring(colonForLineAtef + 1);   // the data after the colon

                if (fieldForLineAtef == "SUMMARY")
                {
                    (currentAction.Name, currentAction.Course) = SplitSummary(valueForLineAtef);
                }
                else if (fieldForLineAtef.StartsWith("DTSTART"))
                {
                    currentAction.DueDate = ParseIcsDate(valueForLineAtef);
                }
                else if (fieldForLineAtef == "UID")
                {
                    isAssignment = valueForLineAtef.Contains("assignment");
                }
            }
        }

        return assignments;
    }

    // "Lab 08 [CS 1400]" -> name "Lab 08", course "CS 1400"
    public static (string Name, string Course) SplitSummary(string summaryOfPrev)
    {
        summaryOfPrev = summaryOfPrev.Replace("\\,", ",").Replace("\\;", ";").Replace("\\\\", "\\");

        int openThis = summaryOfPrev.LastIndexOf('[');
        if (openThis < 0 || !summaryOfPrev.EndsWith("]"))
        {
            return (summaryOfPrev.Trim(), "");
        }

        string name = summaryOfPrev.Substring(0, openThis).Trim();
        string course = summaryOfPrev.Substring(openThis + 1, summaryOfPrev.Length - openThis - 2).Trim();
        return (name, course);
    }

    // Reads the three date formats .ics files use
    public static DateTime ParseIcsDate(string valueZombie)
    {
        if (valueZombie.EndsWith("Z"))
        {
            DateTime timeZoneUTC = DateTime.ParseExact(valueZombie, "yyyyMMdd'T'HHmmss'Z'",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
            return timeZoneUTC.ToLocalTime();
        }

        if (valueZombie.Contains('T'))
        {
            return DateTime.ParseExact(valueZombie, "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
        }

        return DateTime.ParseExact(valueZombie, "yyyyMMdd", CultureInfo.InvariantCulture);
    }

    // Long .ics lines are split across lines that start with a space; this joins them back
    private static string[] UnfoldLines(string icsTextBlock)
    {
        string replacer = icsTextBlock.Replace("\r\n ", "").Replace("\r\n\t", "").Replace("\n ", "");
        return replacer.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
    }
}