using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class Customer
    {
        public string Name { get; private set; }
        public string PhoneNumber { get; private set; }
        public int CustomerID { get; private set; }

        public Customer(string name, string phoneNumber, int customerID)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            CustomerID = customerID;
        }


    }
}
