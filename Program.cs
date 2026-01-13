// See https://aka.ms/new-console-template for more information

using System;

namespace MissionAssignmentTwo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            
            Console.WriteLine("How many dice rolls would you like to simulate?");
            int numRolls = int.Parse(Console.ReadLine()); //converting string into integer

            DiceSimulator ds = new DiceSimulator();
            int[] rollResults = ds.SimulatorRolls(numRolls);
            
            Console.WriteLine("/nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + numRolls + ".\n");

            for (int i = 2; i <= 12; i++)
            {
                //calculate percent
                int percent = (int)Math.Round((double)rollResults[i] / numRolls * 100);

                string star = new string('*', percent);
                Console.WriteLine(i + ": " + star);
            }
            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}
