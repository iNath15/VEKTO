using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class CustomerRepository
    {
        private List<Customer> Customers = [];

        public CustomerRepository() {
            Load();
        }

        private void Load() {
            foreach (string line in FileHandler.Read("./Data/Customers.csv")) {
                string[] parts = line.Split(';');
                Customers.Add(new Customer(parts[0], parts[1]));
            }
        }

        private void Save() {
            List<string> lines = [];
            foreach (Customer customer in Customers) {
                lines.Add($"{customer.Name};{customer.PhoneNumber}");
            }
            FileHandler.Write("./Data/Customers.csv", lines);
        }
    }
}
