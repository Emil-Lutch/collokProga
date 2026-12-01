using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollokProga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CarPark park = new CarPark();
            park.AddCar(new Car("B", 180, 120, BodyType.Sedan));
            park.AddCar(new Car("Toyota", 200, 150, BodyType.SUV));
            park.AddCar(new Car("BMW", 240, 180, BodyType.Sedan));
            park.AddCar(new Car("A", 180, 120, BodyType.Sedan));
            park.AddCar(new Car("Audi", 220, 170, BodyType.Hatchback));
            Console.WriteLine(park);
            park.Sort();
            Console.WriteLine("По марке");
            Console.WriteLine(park);
            park.Sort((a, b) =>
            {
                if (a.BodyType != b.BodyType)
                    return a.BodyType.CompareTo(b.BodyType);
                return a.EnginePower.CompareTo(b.EnginePower);
            });
            Console.WriteLine("По кузову, затем по мощности");
            Console.WriteLine(park);
            park.Sort((a, b) => b.MaxSpeed.CompareTo(a.MaxSpeed));
            Console.WriteLine("По скорости (убывание)");
            Console.WriteLine(park);
            park.Sort((a, b) =>
            {
                if (a.BodyType != b.BodyType)
                    return a.BodyType.CompareTo(b.BodyType);
                return a.Brand.CompareTo(b.Brand);
            });
            Console.WriteLine("По кузову и марке");
            Console.WriteLine(park);
        }
    }
}

