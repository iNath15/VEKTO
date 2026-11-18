using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO
{
    internal class CustomerRepository
    {
        private List<Customer> Customers { get; } = new List<Customer>();

        public Customer GetCustomer(string search)
        {
            // Temporary customer variabel
            Customer selectedCustomer = null;

            foreach (Customer cst in Customers)
            {
                // HUSK!!! Tilføj check for om de eksisterer senere!!!
                if (cst.Name == search || cst.Phone == search)
                {
                    selectedCustomer = cst;
                }
            }
            return selectedCustomer;
        }

        public void AddCustomer(string name, string phone)
        {
            Customer cst = new Customer(name, phone);
            Customers.Add(cst);
        }

        // HUSK!!! Tilføj persistens!!!
    }
}
