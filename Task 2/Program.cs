class Program
{
    static void Main(string[] args)
    {
        
        Car car = new Car();
        car.Brand = "Mercedes-Benz";
        car.Speed = 100;
        car.Seats = 4;

        
        Motorcycle bike = new Motorcycle();
        bike.Brand = "BMW";
        bike.Speed = 80;
        bike.HasCarrier = true;

        
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}