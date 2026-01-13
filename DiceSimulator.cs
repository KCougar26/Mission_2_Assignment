using System;

namespace MissionAssignmentTwo
{
    public class DiceSimulator
    {
        public int[] SimulatorRolls(int rolls)
        {
            int[] counts = new int[13];
            Random rnd = new Random();

            for (int i = 0; i < rolls; i++)
            {
                int die1 = rnd.Next(1, 7);
                int die2 = rnd.Next(1, 7);
                int sum = die1 + die2;

                counts[sum]++;
            }

            return counts;
        }
    }
}