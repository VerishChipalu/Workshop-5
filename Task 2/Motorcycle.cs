using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Motorcycle : Vehicle
    {
        public bool HasCarrier { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine("Motorcycle Information: ");
            base.DisplayInfo();
            Console.WriteLine("Has Carrier: " + (HasCarrier ? "Yes" : "No"));
        }
    }
}
