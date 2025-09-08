using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Console.WriteLine($"\nThe sum of the following number is: {TotalNumbersSum(InputNum())}"); // prints the logic of the two methods
            Console.WriteLine();
       
        }

        /// <summary>
        /// This non-void method takes no parameters, prompts the user to enter multiple integers, and returns a list of the entered numbers.
        /// </summary>
        /// <returns></returns>

        static List<int> InputNum() // This method will take user inputs and return a collection of numbers
        {

            List<int> numbers = new List<int>(); // Create a list to store the numbers

            bool keepAdding = true; // bool if user still wants to keep adding

          

            while (keepAdding) // While user wants to add
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nPlease Input a Number: ");
                string numInput = Console.ReadLine();

                if (int.TryParse(numInput, out int ValidInput)) // Try to parse the input
                {
                    numbers.Add(ValidInput); // Add the parsed number to the list
                }
                else
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("\nInvalid input. Please enter a valid number.");
                    Console.ResetColor();
                    continue;
                }

                Console.Write("\nDo you want to input another number (Press Y for Yes or any Key if No): ");
                string anotherInput = Console.ReadLine();

                if (anotherInput.ToUpper() != "Y") // Check if the user wants to stop
                {
                    keepAdding = false; // end the keep adding number
                }
            }
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;

            return numbers; // Return the list of numbers
         
        }

        /// <summary>
        ///  This non-void method takes a list of integers as a parameter and returns the sum of all the numbers in the list.
        /// </summary>
        /// <param name="numbers"></param>
        /// <returns></returns>

        static int TotalNumbersSum(List<int> numbers) // this method will take a collection of numbers and output a single number. the single number is the sum of all numbers in the collection.
        {
           int totalNumbers = 0;

            foreach (int number in numbers) // run all the numbers in the list
            {
                totalNumbers += number; // add it to totalnumbers
            }
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;

            return totalNumbers; // return the total numbers
        }
     

   

        

}
}