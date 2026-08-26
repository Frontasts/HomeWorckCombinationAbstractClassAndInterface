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
    }
}
