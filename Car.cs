using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattren
{
    class car : IVehicle
    {
        int numberOfWheels = 0;
        public car()
        {
            numberOfWheels = 4;
        }

        public int NumberOfWheels()
        {
            return this.numberOfWheels;
        }

        public string VehicleType()
        {
            return "car";
        }
    }
}
