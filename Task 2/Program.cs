namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Brand = "Toyota";
            car.Speed = 180;
            car.Seats = 5;

            Motorcycle bike = new Motorcycle();
            bike.Brand = "Yamaha";
            bike.Speed = 120;
            bike.HasCarrier = true;

            Console.WriteLine(" Car ");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            Console.WriteLine(" Motorcycle ");
            bike.Start();
            bike.DisplayInfo();
            bike.Stop();

            Console.ReadLine();
        }
    }
}
