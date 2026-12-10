## Features

### Built

#### 1. Grabbing Assignments from Canvas
What it does: Gets assignments from Canvas
Where: In `Program.cs`
Alternative: You could also use the Canvas API and get an access token from there, however Snow College has disabled students abilities to generat them. 

#### 2. Turn the feed into assignments
What it does: Reads the feeders text and makes "Assignment" into objects
Where: Inside Lib: `FeedParser.Parse`
Alternative: A pre-made .ics library from NuGet would also work, so you wouldn't have to write your own parser.

#### 3. Days until due
What it does: Tracks days until Assignments are due
Where: Inside Lib: `Scheduler.DaysUntil`
Alternative: You could alternatively show just the due date only, or show hours left instead of days

#### 4. Show upcoming assignments
What it does: Shows your upcoming assignments
Where: The `foreach` loop inside `Program.cs`.
Alternative: Grouping by Day

### Planned

#### 5. Sync to Google Calendar
What it does: Adds each assignment to your google classroom as an event
Where: `GoogleCalendarSync`
Alternative: You could subscribe Google Caldenar to the Canvas feed link yourself, no code needed

#### 6. Sort and filter
What it does: control which assignments you see, alongside what order.
Where: Inside Lib: `Scheduler.SortByDueDate`, `Scheduler.FilterByCourse`.
Alternative: Use Canvas' own to-do list.

#### 7. Workload warnings
What it does: Warns you when assignments are due soon, or when you have a busy day with lots of work 
Where: Inside Lib: `Scheduler.IsDueSoon`, `Scheduler.FindBusyDays`.
Alternative: Use colors in the console text, though needlessly more obscure and not much of an anternative. 

#### 8. Save settings
What it does: Remembers your choices so you don't have to set them any time you run the app 
Where: Inside Lib: `Settings`, the app saves your save in `settings.json`.
Alternative: Ask each time the program runs if you want to use a preset/save, or to use a fresh one 

## What the program does now

When the program is ran, the program reads your private Canvas calendar feed link you provided. It then lists your assignments, making sure to skip non-assignments. Each assignment is converted into your local time because Canvas writes times in world time (UTC). And lastly, it prints every assignment due today or later with its due date, course, and days remaining. 