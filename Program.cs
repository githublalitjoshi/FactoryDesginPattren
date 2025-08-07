using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattren
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter vehicle type");
            string userInput = Console.ReadLine();

            IVehicle Type = VehicleFactory.GetVehicle(userInput);
            Console.WriteLine("Vehicle type =" + Type.VehicleType());
            Console.WriteLine("No. of wheels =" + Type.NumberOfWheels());
            Console.ReadLine();

        }
    }
}
