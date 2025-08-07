using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattren
{
    internal interface IVehicle    {
        string VehicleType();
        int NumberOfWheels();
    }
}
