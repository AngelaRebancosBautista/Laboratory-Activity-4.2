using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_2
{

    namespace InventoryManagement
    {
        public class Item
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public double UnitPrice { get; set; }
            public int CurrentStock { get; set; }
            public int MinStock { get; set; }
            public int[] SalesLast7Days { get; set; }
            public int LeadTimeDays { get; set; }

            public Item(string code, string name, double unitPrice, int currentStock,
                      int minStock, int[] salesLast7Days, int leadTimeDays)
            {
                Code = code;
                Name = name;
                UnitPrice = unitPrice;
                CurrentStock = currentStock;
                MinStock = minStock;
                SalesLast7Days = salesLast7Days;
                LeadTimeDays = leadTimeDays;
            }

            public double AverageDailySales()
            {
                return SalesLast7Days.Average();
            }

            public bool NeedsReorder()
            {
                return (AverageDailySales() * LeadTimeDays) >= CurrentStock;
            }

            public double UrgencyScore()
            {
                return (AverageDailySales() * LeadTimeDays) - CurrentStock;
            }
        }

        class Program
        {
            static double GetValidDouble(string prompt)
            {
                double value;
                while (true)
                {
                    Console.Write(prompt);
                    if (double.TryParse(Console.ReadLine(), out value) && value >= 0)
                        return value;
                    Console.WriteLine("Invalid input. Please enter a positive number.");
                }
            }

            static int GetValidInt(string prompt)
            {
                int value;
                while (true)
                {
                    Console.Write(prompt);
                    if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                        return value;
                    Console.WriteLine("Invalid input. Please enter a positive integer.");
                }
            }

            static void Main(string[] args)
            {
                Console.Write("Enter number of items: ");
                int itemCount = GetValidInt("");

                List<Item> items = new List<Item>();

                for (int i = 0; i < itemCount; i++)
                {
                    Console.WriteLine($"Item {i + 1}");

                    Console.Write("Enter code: ");
                    string code = Console.ReadLine();

                    Console.Write("Enter name: ");
                    string name = Console.ReadLine();

                    double price = GetValidDouble("Enter unit price: ");
                    int stock = GetValidInt("Enter current stock: ");
                    int minStock = GetValidInt("Enter minimum stock: ");
                    int leadTime = GetValidInt("Enter lead time (days): ");

                    int[] sales = new int[7];
                    for (int d = 0; d < 7; d++)
                    {
                        sales[d] = GetValidInt($"Sales on day {d + 1}: ");
                    }

                    items.Add(new Item(code, name, price, stock, minStock, sales, leadTime));
                }

                var reorderList = items
                    .Where(item => item.NeedsReorder())
                    .OrderByDescending(item => item.UrgencyScore())
                    .ToList();

                Console.WriteLine("REORDER LIST");
                if (reorderList.Count == 0)
                {
                    Console.WriteLine("No items need reordering.");
                }
                else
                {
                    Console.WriteLine($"{"Code",-10} {"Name",-15} {"Stock",-7} {"AvgSales",-10} {"LeadTime",-10} {"Urgency",-8}");
                    foreach (var item in reorderList)
                    {
                        Console.WriteLine($"{item.Code,-10} {item.Name,-15} {item.CurrentStock,-7} {item.AverageDailySales():F2,-10} {item.LeadTimeDays,-10} {item.UrgencyScore():F2,-8}");
                    }
                }
            }
        }
    }
}













        