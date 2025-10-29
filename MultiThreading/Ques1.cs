// Q1. Create two threads:
// Thread A: prints 1–10 with 200ms delay
// Thread B: prints A–J with 300ms delay
// Start both and wait in Main() (Join).

using System;
using System.Threading;

namespace Assignment_6
{
    internal class Ques1
    {
        static void PrintNumbers()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.Write(i + " ");
                Thread.Sleep(200);
            }
            Console.WriteLine();
        }

        static void PrintLetters()
        {
            for (char c = 'A'; c <= 'J'; c++)
            {
                Console.Write(c + " ");
                Thread.Sleep(300);
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Thread tA = new Thread(PrintNumbers);
            Thread tB = new Thread(PrintLetters);

            tA.Start();
            tB.Start();

            tA.Join();
            tB.Join();

            Console.WriteLine("Both threads finished.");
            Console.WriteLine("Developed By Aditi Roll-01");
        }
    }
}
