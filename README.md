# CanvasScheduler

## Summary

Canvas Scheduler is an app that tracks your Canvas assignments through Google Calendar. This app is meant for students who want to cleanly keep track of their assignments and configure the settings to their preference.

## Features

### Built

#### 1. Grabbing Assignments from Canvas
- **What it does:** Gets assignments from Canvas.
- **Where:** Inside App: `Program.cs`
- **Alternative:** You could also use the Canvas API with an access token, however Snow College has disabled students' ability to generate them.

#### 2. Turn the feed into assignments
- **What it does:** Reads the feed's text and turns each event into an `Assignment` object.
- **Where:** Inside Lib: `FeedParser.Parse`
- **Alternative:** A pre-made .ics library from NuGet would also work, so you wouldn't have to write your own parser.

#### 3. Days until due
- **What it does:** Tracks days until assignments are due.
- **Where:** Inside Lib: `Scheduler.DaysUntil`
- **Alternative:** You could show just the due date, or show hours left instead of days.

#### 4. Show upcoming assignments
- **What it does:** Shows your upcoming assignments.
- **Where:** Inside App: the `foreach` loop in `Program.cs`
- **Alternative:** Grouping by Day

### Planned

#### 5. Sync to Google Calendar
- **What it does:** Adds each assignment to your Google Calendar as an event.
- **Where:** Inside App: `GoogleCalendarSync`
- **Alternative:** You could subscribe Google Calendar to the Canvas feed link yourself, no code needed.

#### 6. Sort and filter
- **What it does:** Controls which assignments you see, and in what order.
- **Where:** Inside Lib: `Scheduler.SortByDueDate`, `Scheduler.FilterByCourse`
- **Alternative:** Use Canvas's own to-do list.

#### 7. Workload warnings
- **What it does:** Warns you when assignments are due soon, or when you have a busy day with lots of work.
- **Where:** Inside Lib: `Scheduler.IsDueSoon`, `Scheduler.FindBusyDays`
- **Alternative:** Use colors in the console text, though needlessly more obscure and not much of an alternative.

#### 8. Save settings
- **What it does:** Remembers your choices so you don't have to set them every time you run the app.
- **Where:** Inside Lib: `Settings`, the app saves your save in `settings.json`.
- **Alternative:** Ask each time the program runs whether to use a saved preset or start fresh.

## What the program does now

When the program is run, it reads your private Canvas calendar feed link you provided. It then lists your assignments, making sure to skip non-assignments. Each assignment is converted into your local time in the event you are doing work away from college during a break. Lastly, it prints every assignment due today or later with its due date, course, and days remaining.