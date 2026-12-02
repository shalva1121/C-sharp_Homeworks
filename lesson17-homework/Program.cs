namespace lesson17_homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "C:\\Users\\Mylaptop\\Desktop\\C# Homework\\lesson17-homework\\Data\\CarsData.txt";
            Cars.PintCars(path);
            Cars.AddCar(path);
            Cars.PintCars(path);
            Cars.Search(path);

        }
    }
}

