using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO {
    internal class Customer {
        private string Name { get; }
        private string Phone { get; }

        public Customer(string name, string phone) {
            Name = name;
            Phone = phone;
        }
    }
}
