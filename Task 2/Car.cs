using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Car : Vehicle
    {
        public int Seats { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine("Car Information: ");
            base.DisplayInfo();
            Console.WriteLine("Seats: " + Seats);
        }
    }
}
