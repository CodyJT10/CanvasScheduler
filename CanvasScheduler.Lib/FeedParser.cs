using System.Globalization;

namespace CanvasScheduler.Lib;

public static class FeedParser
{
    public static List<Assignment> Parse(string icsTextFocusMode) // Turns the text of a Canvas calendar feed (.ics) into a list of assignments
    {
        List<Assignment> assignments = new List<Assignment>(); // Where the "Card" of assignments actually shows up
        string[] linePrev = UnfoldLines(icsTextFocusMode); // cuts the calendar text into an array of each individual line

        Assignment? currentAction = null;
        bool isAssignment = false;

        foreach (string lineAtef in linePrev) 
        {
            if (lineAtef == "BEGIN:VEVENT") //ATEF stands for "Assignment Text Event Feed"
            {
                currentAction = new Assignment(); // starts new event/assignment (New "Card")
                isAssignment = false; // Sets to false until true
            }
            else if (lineAtef == "END:VEVENT")
            {
                if (currentAction != null && isAssignment)
                {
                    assignments.Add(currentAction); //Succesfully keeps if the event is a correctly viewed as an assignment (The Hole Punch)
                }
                currentAction = null;
            }
            else if (currentAction != null) //If I'm currently holding thecard
            {
                int colonForLineAtef = lineAtef.IndexOf(':'); //Find where the Colon is, returns -1 if not found (That's a C# decisionm, remember this)
                if (colonForLineAtef < 0) //If no colon, then skip to the next line
                {
                    continue;
                }

                string fieldForLineAtef = lineAtef.Substring(0, colonForLineAtef);  
                string valueForLineAtef = lineAtef.Substring(colonForLineAtef + 1); 

                if (fieldForLineAtef == "SUMMARY")
                {
                    (currentAction.Name, currentAction.Course) = SplitSummary(valueForLineAtef); //Split into name and course
                }
                else if (fieldForLineAtef.StartsWith("DTSTART"))
                {
                    currentAction.DueDate = ParseIcsDate(valueForLineAtef); //Parses date and time into a DateTime object
                }
                else if (fieldForLineAtef == "UID")
                {
                    isAssignment = valueForLineAtef.Contains("assignment"); //Then checks if the event is an assignment or not, sets false for any UID that is a non-assignment event
                }
            }
        }

        return assignments;
    }
    public static (string Name, string Course) SplitSummary(string summaryOfPrev)
    {
        summaryOfPrev = summaryOfPrev.Replace("\\,", ",").Replace("\\;", ";").Replace("\\\\", "\\"); // Example: "Lab 08 [CS 1400]" -> name "Lab 08", course "CS 1400"

        int openThis = summaryOfPrev.LastIndexOf('[');
        if (openThis < 0 || !summaryOfPrev.EndsWith("]"))
        {
            return (summaryOfPrev.Trim(), "");
        }

        string name = summaryOfPrev.Substring(0, openThis).Trim();
        string course = summaryOfPrev.Substring(openThis + 1, summaryOfPrev.Length - openThis - 2).Trim();
        return (name, course);
    }
    public static DateTime ParseIcsDate(string valueZombie) //Reads the three date formats which .ics files use
    {
        if (valueZombie.EndsWith("Z")) //The Z is used to show that the time is in UTC, so if a Z exists, then we need to convert to local time
        {
            DateTime timeZoneUTC = DateTime.ParseExact(valueZombie, "yyyyMMdd'T'HHmmss'Z'",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal); //bitwise OR, which combines both stylesinto a single value
            return timeZoneUTC.ToLocalTime(); //converts to local time for the user
        }

        if (valueZombie.Contains('T')) //the T is used to seperate date and time in .ics formats
        {
            return DateTime.ParseExact(valueZombie, "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
        }

        return DateTime.ParseExact(valueZombie, "yyyyMMdd", CultureInfo.InvariantCulture);
    }
    private static string[] UnfoldLines(string icsTextBlock)
    {
        string replacer = icsTextBlock.Replace("\r\n ", "").Replace("\r\n\t", "").Replace("\n ", ""); //joins the long .ics lines back together if needed
        return replacer.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None); //then splits the text into an array of lines, so it can be read line by line
    }
}