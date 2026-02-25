using System;

namespace CSharpConcurrencyExamples;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== C# Concurrency Examples ===\n");

        while (true)
        {
            Console.WriteLine("\nChoose an example:");
            Console.WriteLine("1. Async/Await Basics");
            Console.WriteLine("2. Task Parallel Library (TPL)");
            Console.WriteLine("3. Parallel Programming");
            Console.WriteLine("4. Thread Synchronization");
            Console.WriteLine("5. Concurrent Collections");
            Console.WriteLine("6. Cancellation Tokens");
            Console.WriteLine("7. Common Pitfalls & Solutions");
            Console.WriteLine("8. Real-World Example: Web Scraper");
            Console.WriteLine("0. Exit");
            Console.Write("\nEnter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await AsyncAwaitExamples.RunExamples();
                        break;
                    case "2":
                        await TaskExamples.RunExamples();
                        break;
                    case "3":
                        ParallelExamples.RunExamples();
                        break;
                    case "4":
                        await SynchronizationExamples.RunExamples();
                        break;
                    case "5":
                        ConcurrentCollectionsExamples.RunExamples();
                        break;
                    case "6":
                        await CancellationExamples.RunExamples();
                        break;
                    case "7":
                        await PitfallsExamples.RunExamples();
                        break;
                    case "8":
                        await RealWorldExample.RunWebScraperExample();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
