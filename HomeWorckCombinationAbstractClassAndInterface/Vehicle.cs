using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCombinationAbstractClassAndInterface
{
    public abstract class Vehicle
    {
        private string Make;
        private string Model;

        protected Vehicle(string make, string model)
        {
            Make = make;
            Model = model;
        }
    }
}
