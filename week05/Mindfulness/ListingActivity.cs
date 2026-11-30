using System;
using System.Collections.Generic;
using System.Threading.Tasks; 

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;
    private Random _random = new Random();

    public ListingActivity()
    {
        _name = "Listing Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
        _count = 0;
        
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();
        
        Console.WriteLine("List as many responses you can to the following prompt:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            
            // Calculate how much time is left in milliseconds
            int timeLeftMs = (int)(endTime - DateTime.Now).TotalMilliseconds;
            
            if (timeLeftMs > 0)
            {
                // Run Console.ReadLine in the background
                Task<string> inputTask = Task.Run(() => Console.ReadLine());
                
                // Wait for the user to press Enter, BUT only up to the time limit
                if (inputTask.Wait(timeLeftMs))
                {
                    string item = inputTask.Result;
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        _count++;
                    }
                }
                else
                {
                    // Time ran out while waiting for input
                    break; 
                }
            }
        }

        Console.WriteLine($"\nYou listed {_count} items!");
        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return _prompts[_random.Next(_prompts.Count)];
    }
}