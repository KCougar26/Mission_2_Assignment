using System;

namespace MissionAssignmentTwo
{
    public class DiceSimulator
    {
        //method to simulate the dice rolls
        public int[] SimulatorRolls(int rolls)
        {
            //initialize an array with 13 slots to store counts for sums 2 through 12
            int[] counts = new int[13];
            //initialize the random class to generate random numbers for the dice
            Random rnd = new Random();

            //loop for the exact number of times the user specified
            for (int i = 0; i < rolls; i++)
            {
                //2 6-sided dice
                int die1 = rnd.Next(1, 7);
                int die2 = rnd.Next(1, 7);
                //sum of the result of the 2 dice
                int sum = die1 + die2;

                //increment the value in the array at the position of the sum
                counts[sum]++;
            }
            //return the completed array of roll results back to the Program class
            return counts;
        }
    }
}