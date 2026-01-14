// See https://aka.ms/new-console-template for more information

using System;

namespace MissionAssignmentTwo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //display welcome
            Console.WriteLine("Welcome to the dice throwing simulator!");
            
            //prompt user for number of rolls
            Console.WriteLine("How many dice rolls would you like to simulate?");
            //converting string into integer
            int numRolls = int.Parse(Console.ReadLine()); 
            
            //initialize the second class
            DiceSimulator ds = new DiceSimulator();
            
            //call the SimulatorRolls method and store the array of results.
            int[] rollResults = ds.SimulatorRolls(numRolls);
            
            //print results
            Console.WriteLine("/nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + numRolls + ".\n");
            
            //loop through the array from index 2 to 12 (the possible sums of two dice)
            for (int i = 2; i <= 12; i++)
            {
                //calculate the percent
                int percent = (int)Math.Round((double)rollResults[i] / numRolls * 100);
                
                //string consisting of '*' repeated 'percent' number of times
                string star = new string('*', percent);
                
                //creating the histogram
                Console.WriteLine(i + ": " + star);
            }
            
            //display goodbye
            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}
