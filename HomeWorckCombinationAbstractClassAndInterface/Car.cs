using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCombinationAbstractClassAndInterface
{
    public class Car : Vehicle, IRentable
    {
        public int _year { get; set; }

        public Car(string make, string model, int year) : base(make, model)
        {
            _year = year;
        }

        public override string GetInfo()
        {
            return $"Автомобиль: {GetMake()} {GetModel()}, {_year} года";
        }

        public double CalculateRentalCost(int days)
        {
            double baseRate = 1500.0;
            double ageSurcharge = (DateTime.Now.Year - _year) > 5 ? 200.0 : 0.0;
            return days * (baseRate + ageSurcharge);
        }
    }
}
