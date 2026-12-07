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

        public CreateCustomerViewModel(CustomerRepository customerRepo, BicycleRepository bicycleRepo, EmployeeRepository employeeRepo, BicycleCaseRepository bicycleCaseRepo) 
        {
            this.customerRepo = customerRepo;
        }

        public string Create() 
        {
            if (string.IsNullOrWhiteSpace(Name) || Name.Contains(";")) 
            {
                return "Navnet er tomt eller indeholder ';'";
            }

            if (string.IsNullOrWhiteSpace(PhoneNumber)) 
            {
                return "Telefonnummeret må ikke været tomt";
            }
            else if (PhoneNumber.All(char.IsDigit) || PhoneNumber.StartsWith('+') && PhoneNumber.Substring(1).All(char.IsDigit)) 
            {
                customerRepo.AddCustomer(Name, PhoneNumber);
            }
            else 
            {
                return "Telefonnummeret må kun indeholde cifre og må starte med '+'";
            }

            return null;
        }
    }
}
