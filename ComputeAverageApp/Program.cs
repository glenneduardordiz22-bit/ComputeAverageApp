using System;

namespace ComputerAverageApp
{
    class ComputeAverageProgram
    {
        static void Main(string[] args)
        {
            double sum = 0;
            Console.WriteLine("Enter 5 grades separated by new line:");

            for (int i = 0; i < 5; i++)
            {
                double grade = Convert.ToDouble(Console.ReadLine());
                sum += grade;
            }

            double average = sum / 5.0;
            double rounded = Math.Round(average);

            Console.WriteLine($"The average is {average} and round off to {rounded}");
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }
    }
}
