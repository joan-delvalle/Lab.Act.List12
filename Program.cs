using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List12
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<string> productNames = new List<string>();
                List<int> stockCounts = new List<int>();

                Console.WriteLine("Enter 10 product names and their stock counts:");

                for (int i = 0; i < 10; i++)
                {
                    Console.Write($"\nProduct {i + 1} name: ");
                    string name = Console.ReadLine();
                    productNames.Add(name);

                    int stock;
                    while (true)
                    {
                        Console.Write($"Stock count for {name}: ");
                        if (int.TryParse(Console.ReadLine(), out stock) && stock >= 0)
                            break;

                        Console.WriteLine("Invalid input. Please enter a non-negative whole number.");
                    }

                    if (stock < 10)
                    {
                        stock += 20;
                        Console.WriteLine($"Restocked {name} by +20 units.");
                    }

                    stockCounts.Add(stock);
                }

                Console.WriteLine("\n Final Inventory Report");
                for (int i = 0; i < productNames.Count; i++)
                {
                    string restockFlag = stockCounts[i] >= 30 ? " (Restocked)" : "";
                    Console.WriteLine($"{productNames[i]}: {stockCounts[i]} units{restockFlag}");
                }
            
        }

    }
}

