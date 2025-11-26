using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class ElectronicsStore
    {
    }
}
ausing System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            devices.Remove(device);
        }

        public void ShowAllDeviceDetails()
        {
            foreach (var device in devices)
            {
                device.ShowInfo();

                if (device is Laptop)
                {
                    Laptop l = (Laptop)device;
                    l.TurnOnBattery();
                }
                else if (device is Smartphone)
                {
                    Smartphone s = (Smartphone)device;
                    s.EnableCamera();
                }

                Console.WriteLine();
            }
        }
    }
}