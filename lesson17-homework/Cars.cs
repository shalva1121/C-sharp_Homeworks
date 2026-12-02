using System;
using System.Collections.Generic;
using System.Text;

namespace lesson17_homework
{
    internal class Cars
    {
        public Cars(string brand, string model, int year, decimal price, string color)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
            Color = color;
        }
        public Cars()
        {

        }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; }


        string path = "C:\\Users\\Mylaptop\\Desktop\\C# Homework\\lesson17-homework\\Data\\CarsData.txt";



        public static void PintCars(string path)
            
        {
            Console.WriteLine();
            string[] lines = File.ReadAllLines(path);

            List<Cars> cars = new List<Cars>();


            foreach (var item in lines)
            {
                string[] parts = item.Split(",");

                parts.ToList();
                Cars car = new Cars(parts[0], parts[1], int.Parse(parts[2]), decimal.Parse(parts[3]), parts[4]);
                    cars.Add(car);
                
            }
            foreach (var item in cars)
            {
                Console.WriteLine(item);
            }
        }


        public static void AddCar(string path)
        {
            Console.WriteLine();
            Cars newcar = new Cars();
            Console.WriteLine("Enter cars Brand:");
            newcar.Brand = Console.ReadLine();

            Console.WriteLine("Enter cars Model:");
            newcar.Model = Console.ReadLine();

            Console.WriteLine("Enter cars Year:");
            newcar.Year = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter cars Price:");
            newcar.Price = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter cars Color:");
            newcar.Color = Console.ReadLine();

            File.AppendAllLines(path, [newcar.ToString()]);

        }

        public static void Search(string path)
        {
            Console.WriteLine();
            string[] lines = File.ReadAllLines(path);

            List<Cars> cars = new List<Cars>();


            foreach (var item in lines)
            {
                string[] parts = item.Split(",");
                parts.ToList();
                
                    Cars car = new Cars(parts[0], parts[1], int.Parse(parts[2]), decimal.Parse(parts[3]), parts[4]);
                    cars.Add(car);
                

            }
            Console.WriteLine("Search by Barnd name");
            string keyword = Console.ReadLine();
            int count = 0;
            foreach (var item in cars)
            {
                string brand = item.Brand;
                if (brand.ToLower() == keyword.ToLower())
                {
                    Console.WriteLine(item);
                    
                }
                else if (brand.ToLower().Contains(keyword.ToLower()))
                {
                    Console.WriteLine(item);
                    return;
                }
                else
                {
                    count++;


                }
            }
            if (count==cars.Count)
            {
                Console.WriteLine("NO Search Results Found");
            }
        }
        public override string? ToString()
        {
            return $"{Brand},{Model},{Year},{Price},{Color}";
        }
    }
}
