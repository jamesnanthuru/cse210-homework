using System;
using System.IO;
using System.Collections.Generic;

// Exceeding Requirements: 
// 1. The ReflectionActivity and ListingActivity shuffle their prompts so no prompt is repeated until all have been used.
// 2. I added an Activity Logging system. Every time an activity finishes, it adds a tally to an external file ('activity_log.txt').
//    The menu also displays the current counts.

class Program
{
    static void Main(string[] args)
    {
        string choice = "";
        
        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.WriteLine("\n--- Your Activity Log ---");
            ReadLog();
            Console.Write("Select a choice from the menu: ");
            
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
                LogActivity("Breathing Activity");
            }
            else if (choice == "2")
            {
                ReflectingActivity activity = new ReflectingActivity();
                activity.Run();
                LogActivity("Reflection Activity");
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
                LogActivity("Listing Activity");
            }
        }
    }

    static void LogActivity(string activityName)
    {
        string filename = "activity_log.txt";
        int currentCount = 0;
        
        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                if (line.StartsWith(activityName + ":"))
                {
                    string[] parts = line.Split(':');
                    currentCount = int.Parse(parts[1].Trim());
                    break;
                }
            }
        }

        List<string> newLines = new List<string>();
        bool found = false;
        
        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                if (line.StartsWith(activityName + ":"))
                {
                    newLines.Add($"{activityName}: {currentCount + 1}");
                    found = true;
                }
                else
                {
                    newLines.Add(line);
                }
            }
        }

        if (!found)
        {
            newLines.Add($"{activityName}: 1");
        }

        File.WriteAllLines(filename, newLines);
    }

    static void ReadLog()
    {
        string filename = "activity_log.txt";
        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
        else
        {
            Console.WriteLine("No activities completed yet.");
        }
        Console.WriteLine();
    }
}