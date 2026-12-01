using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class Bicycle
    {

        public string Brand { get; private set; }
        public int BikeID { get; private set; }
        public Customer Owner { get; private set; }

        public Bicycle(string brand, int bikeID, Customer owner)
        {
            Brand = brand;
            BikeID = bikeID;
            Owner = owner;
        }
        
    }
}
