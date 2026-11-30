using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();
        
        int timeLeft = _duration;
        while (timeLeft > 0)
        {
            Console.Write("Breathe in... ");
            int inhaleTime = Math.Min(4, timeLeft);
            ShowCountDown(inhaleTime);
            timeLeft -= inhaleTime;
            
            if (timeLeft <= 0) break;

            Console.Write("Breathe out... ");
            int exhaleTime = Math.Min(4, timeLeft);
            ShowCountDown(exhaleTime);
            timeLeft -= exhaleTime;
            
            Console.WriteLine();
        }
        
        DisplayEndingMessage();
    }
}