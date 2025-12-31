using System.ComponentModel.Design;

namespace CodeTask2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number");
            float number = float.Parse(Console.ReadLine());

            if (number % 2 == 0) 
            {
                Console.WriteLine("even number");

            }

            else
            {
                Console.WriteLine("odd number");


            }
                  
        }
    }
}
