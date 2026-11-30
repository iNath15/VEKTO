using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class Bicycle
    {

        public string Brand { get; private set; }
        public int BikeID { get; private set; }
        public string BicycleType { get; private set; }

        public Bicycle(string brand, int bikeID, string bicycleType)
        {
            Brand = brand;
            BikeID = bikeID;
            BicycleType = bicycleType;
        }
        
    }
}
