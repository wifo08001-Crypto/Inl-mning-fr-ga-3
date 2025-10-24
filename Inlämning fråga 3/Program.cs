using System;
namespace fråga_3
{
    class program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            for(int i  = 0; i < 5;  i++)
            {
                Console.WriteLine("Skriv in ett heltal");
                int num = int.Parse(Console.ReadLine());
                sum += num;
            }
            Console.WriteLine(sum);
        }
    }
}