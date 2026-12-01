using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using VEKTO.Model;

namespace VEKTO.ViewModel
{
    public class MainWindowViewModel
    {
        private CustomerRepository customerRepo;
        //private BicycleRepository bicycleRepo;
        //private EmployeeRepository employeeRepo;
        //private BicycleCaseRepository bicycleCaseRepo;

        public ObservableCollection<Customer> Customers { get; }

        public MainWindowViewModel(CustomerRepository customerRepo)
        {
            this.customerRepo = customerRepo;
            Customers = new ObservableCollection<Customer>(customerRepo.GetAll());
        }

        public void AddCustomer(string name, string phoneNumber)
        {
            Customers.Add(customerRepo.AddCustomer(name, phoneNumber));
        }
    }
}
