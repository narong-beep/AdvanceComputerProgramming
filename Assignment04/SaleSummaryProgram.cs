using System;
using System.Collections.Generic;
using System.Globalization;

namespace SaleSummaryProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine(" SALES SUMMARY PROGRAM");
            Console.WriteLine("====================================");
            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? "";

            // แยกข้อมูล ตรวจสอบ และเก็บเฉพาะค่าที่ถูกต้อง
            string[] items = input.Split(',');
            List<decimal> sales = new List<decimal>();
            int invalidCount = 0;

            foreach (string item in items)
            {
                string text = item.Trim();

                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
                    && amount > 0)
                {
                    sales.Add(amount);
                }
                else
                {
                    Console.WriteLine($"Invalid data: {(text == "" ? "(empty)" : text)}");
                    invalidCount++;
                }
            }

            if (sales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("====================================");
                return;
            }

            // คำนวณผลรวม ค่าสูงสุด ค่าต่ำสุด และค่าเฉลี่ย
            decimal total = 0;
            decimal max = sales[0];
            decimal min = sales[0];

            foreach (decimal amount in sales)
            {
                total += amount;
                if (amount > max) max = amount;
                if (amount < min) min = amount;
            }

            decimal average = total / sales.Count;

            // คัดลอกเป็น Array แล้วเรียง เพื่อไม่ให้ List ต้นฉบับเปลี่ยน
            decimal[] sortedSales = sales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine("------------ SALES SUMMARY ---------");
            Console.WriteLine($"Valid records : {sales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales : {FormatMoney(total)}");
            Console.WriteLine($"Average sales : {FormatMoney(average)}");
            Console.WriteLine($"Maximum sales : {FormatMoney(max)}");
            Console.WriteLine($"Minimum sales : {FormatMoney(min)}");

            Console.WriteLine("Original sales:");
            PrintSales(sales.ToArray());
            Console.WriteLine("Sorted sales (Descending):");
            PrintSales(sortedSales);

            // ค้นหาและนับรายการที่ตรงกัน
            Console.Write("Enter amount to search: ");
            string searchText = (Console.ReadLine() ?? "").Trim();

            if (decimal.TryParse(searchText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal target))
            {
                int found = 0;
                foreach (decimal amount in sales)
                {
                    if (amount == target) found++;
                }
                Console.WriteLine($"Found: {found} record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }

            Console.WriteLine("====================================");
        }

        static string FormatMoney(decimal amount)
        {
            return amount.ToString("F2", CultureInfo.InvariantCulture);
        }

        static void PrintSales(decimal[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0) Console.Write(", ");
                Console.Write(FormatMoney(values[i]));
            }
            Console.WriteLine();
        }
    }
}