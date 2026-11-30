using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class Bicycle
    {

        public string Brand { get; private set; }
        public string Model { get; private set; }
        public string BicycleType { get; private set; }

        public Bicycle(string brand, string model, string bicycleType)
        {
            Brand = brand;
            Model = model;
            BicycleType = bicycleType;
        }
        
    }
}
