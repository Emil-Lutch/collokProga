using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollokProga
{
    public class Car
    {
        public string Brand { get; set; }
        public int MaxSpeed { get; set; }
        public int EnginePower { get; set; }
        public BodyType BodyType { get; set; }
        public Car(string brand, int maxSpeed, int enginePower, BodyType bodyType)
        {
            Brand = brand;
            MaxSpeed = maxSpeed;
            EnginePower = enginePower;
            BodyType = bodyType;
        }
        public override string ToString()
        {
            return $"Марка: {Brand}, Кузов: {BodyType}, Макс. скорость: {MaxSpeed} км/ч, Мощность: {EnginePower} л.с.";
        }
    }
}
