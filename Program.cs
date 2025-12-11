using System;

namespace Exercise4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Vechicle vechicle = new Vechicle(){ Manufacturer = "Toyota", Color = "Red"};
            Car car = new Car() { Manufacturer = "BMW", Color = "Green" };
            eCar eCar = new eCar() { Manufacturer = "Tesla", Color = "Black" };
            Motorcycle motorcycle = new Motorcycle() { Manufacturer = "Harley Davidson", Color = "Blue" };
            vechicle.DisplayInfo();
            car.DisplayInfo();
            eCar.DisplayInfo();
            motorcycle.DisplayInfo();
            Console.WriteLine("------------------");
            car.OpenWindow();
            car.OpenRadio();
            car.Drive();
            Console.WriteLine("------------------");
            motorcycle.PutHelmetOn();
            Console.WriteLine("------------------");
            eCar.Drive();

        }
    }

    class Vechicle
    {
        public virtual string Type { get; } = "Vechicle";
        public string Manufacturer { get; set; }
        public string Color { get; set; }
        public int Gas = 5;
        public bool isDriving = false;
        public virtual string sound { get; } = "VROOOOOM!!";
        public void Drive()
        {
            if (isDriving == false) {
                isDriving = true;
            }
            while (isDriving) {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Gas in the {Type} level is: {Gas}");
                Console.Write("Do you want to keep driving? y/n ");
                string input = Console.ReadLine();
                if (input == "y" || input == "yes" ) {
                    if (Gas > 1) {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Gas--;
                        Console.WriteLine($"{Type} go {sound}");
                    } else {
                        Console.ForegroundColor = ConsoleColor.Red;
                        isDriving = false;
                        Console.WriteLine("Out of gas");
                    }
                } else {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    isDriving = false;
                    Console.WriteLine($"You have parked the {Type}");
                }
            }
        }
        public void DisplayInfo()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"This {Type} is a {Color} {Manufacturer} with {Gas}L of gas left in the tank");
        }
    }
    class Car : Vechicle
    {
        public override string Type { get; } = "Car";
        public void OpenWindow()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Opening car window");
        }
        public void OpenRadio()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Starting radio");
        }
    }
    class Motorcycle : Vechicle
    {
        public override string Type { get; } = "Motorcycle";
        public void PutHelmetOn()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Putting on helment!");
        }
    }
    class eCar : Car
    {
        public override string Type { get; } = "Electic Car";
        public override string sound { get; } = "........";
    }
}