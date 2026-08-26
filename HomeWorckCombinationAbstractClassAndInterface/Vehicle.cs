using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorckCombinationAbstractClassAndInterface
{
    public abstract class Vehicle
    {
        private string _make;
        private string _model;

        protected Vehicle(string make, string model)
        {
            _make = make;
            _model = model;
        }

        public abstract string GetInfo();

        public string GetMake()
        {
            return _make;
        }

        public string GetModel()
        {
            return _model;
        }
    }
}
