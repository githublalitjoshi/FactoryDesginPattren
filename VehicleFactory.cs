using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattren
{
    class VehicleFactory
    {
        public static IVehicle GetVehicle(string ojbType) {

            IVehicle ojbType1 = null;
            if (ojbType.Equals("bike")) {
                 ojbType1 = new Bike();
            }
            if (ojbType.Equals("car"))
            {
                ojbType1 = new car();
            }
            return ojbType1;
        }
    }
}
