
using System;
using System.Threading;

namespace MultiThreadDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started");

            // Create thread for printing numbers
            Thread thread1 = new Thread(PrintNumbers);
            // Create thread for printing alphabets
            Thread thread2 = new Thread(PrintAlphabets);

            // Start both threads
            thread1.Start();
            thread2.Start();

            // Wait for both threads to finish before continuing the main thread
            thread1.Join();
            thread2.Join();

            Console.WriteLine("Main Thread Completed");
        }

        static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"[Thread 1] Number: {i}");
                Thread.Sleep(500); // Sleep for 0.5 seconds
            }
        }

        static void PrintAlphabets()
        {
            for (char c = 'A'; c <= 'E'; c++)
            {
                Console.WriteLine($"[Thread 2] Alphabet: {c}");
                Thread.Sleep(500); // Sleep for 0.5 seconds
            }
        }
    }
}
