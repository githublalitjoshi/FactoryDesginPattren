using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattren
{
    class Bike : IVehicle
    {
        int numberOfWheels = 0;
        public Bike()
        {
            numberOfWheels = 2;
        }

        public int NumberOfWheels()
        {
            return this.numberOfWheels;
        }

        public string VehicleType()
        {
            return "bike";
        }
    }
}
