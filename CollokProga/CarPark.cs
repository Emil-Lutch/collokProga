using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollokProga
{
    public class CarPark
    {
        public List<Car> Cars { get; set; }
        public CarPark()
        {
            Cars = new List<Car>();
        }
        public void AddCar(Car car)
        {
            Cars.Add(car);
        }
        public void Sort()
        {
            Cars.Sort((a, b) => a.Brand.CompareTo(b.Brand));
        }
        public void Sort(Comparison<Car> comparison)
        {
            Cars.Sort(comparison);
        }
        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < Cars.Count; i++)
            {
                result += $"{i + 1}. {Cars[i]}\n";
            }
            return result;
        }
    }
}
