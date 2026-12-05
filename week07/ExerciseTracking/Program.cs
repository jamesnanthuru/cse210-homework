using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list to hold the activities
        List<Activity> activities = new List<Activity>();

        // Add one activity of each type
        activities.Add(new Running("03 Nov 2022", 30, 4.8));
        activities.Add(new Cycling("04 Nov 2022", 45, 20.5));
        activities.Add(new Swimming("05 Nov 2022", 40, 60));

        // Iterate through the list and call GetSummary()
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}