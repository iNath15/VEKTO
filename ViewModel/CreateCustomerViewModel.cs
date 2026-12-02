using System;
using System.Collections.Generic;
using System.Text;
using VEKTO.Model;

namespace VEKTO.ViewModel
{
    public class CreateCustomerViewModel
    {
        private readonly CustomerRepository customerRepo;
        public string Name { get; set; } = "";
        public string PhoneNumber { get; set; } = "";

        public CreateCustomerViewModel(CustomerRepository customerRepo) 
        {
            this.customerRepo = customerRepo;
        }

        public string Create() 
        {
            if (string.IsNullOrWhiteSpace(Name) || Name.Contains(";")) 
            {
                return "Name is empty or contains ';'";
            }

            if (string.IsNullOrWhiteSpace(PhoneNumber)) 
            {
                return "Phone number cannot be empty";
            }
            else if (PhoneNumber.All(char.IsDigit) || PhoneNumber.StartsWith('+') && PhoneNumber.Substring(1).All(char.IsDigit)) 
            {
                customerRepo.AddCustomer(Name, PhoneNumber);
            }
            else 
            {
                return "Phone number may only contain numbers or start with '+'";
            }

            return null;
        }
    }
}
