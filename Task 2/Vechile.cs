using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Vehicle
    {
        public int Speed { get; set; }
        public string Brand { get; set; }


        public void Start()
        {
            Console.WriteLine(Brand + " is Starting");
        }

        public void Stop()
        {
            Console.WriteLine(Brand + " is Stopping");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("Brand: " + Brand + ", Speed: " + Speed);
        }


    }
}
