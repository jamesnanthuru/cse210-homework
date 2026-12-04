using System;

// Exceeding Requirements: 
// 1. I added a Leveling System with different titles (Novice, Apprentice, Warrior, Champion, Legend) 
//    based on the user's score to gamify the experience further.
// 2. I added a NegativeGoal class. This allows users to track "bad habits" that subtract 
//    points from their score when recorded.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}