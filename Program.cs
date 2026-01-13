internal class Program
{
    private static void Main(string[] args)
    {
        RollCounter Roll = new RollCounter(); // creates an instance/object

        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate?"); // whatever the user inputs is going to be a string datatype, must convert to int.parse
       int totalrolls = int.Parse(Console.ReadLine());

        int[] results = Roll.RollDice(totalrolls); // whatever the RollDice method returns is going to be stored in an array called 'results', an array must be returned by method.

        Console.WriteLine(); // leaves a space
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {totalrolls}.");
        Console.WriteLine();

        int diceValue = 2; // start at 2, this is simply for visual then increment 1 each time.
        foreach (int count in results) // this will loop 12 times, starting at index 0 which represents rolling a 2
        {
            int percentage = (int)((double)count / totalrolls * 100);
            Console.WriteLine($"{diceValue}: {new string('*', percentage)}");
            diceValue++;
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}

public class RollCounter
{
    public int[] RollDice(int numberOfRolls)
    {
        // Index 0 represents dice sum 2, index 10 represents dice sum 12
        int[] rollResults = new int[11];// doesnt include 11 - makes array of values all 0 // FIXED SIZE ARRAY. This array will always have 11 possible 'spots'
      
        Random rand = new Random();

        for (int i = 0; i < numberOfRolls; i++) // start at 0, then roll the 'i' number of times- what the user input
        {
            int die1 = rand.Next(1, 7); // counts 2, 3, 4, 5, 6, 7 (not 1)
            int die2 = rand.Next(1, 7);
            int sum = die1 + die2;

            rollResults[sum - 2]++; // accessing that index
        }

        return rollResults;
    }
}


