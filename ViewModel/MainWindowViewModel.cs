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

        public MainWindowViewModel()
        {
            customerRepo = new CustomerRepository();
            Customers = new ObservableCollection<Customer>(customerRepo.GetAll());
        }

        public CreateCustomerViewModel NewCustomerVM() 
        {
            return new CreateCustomerViewModel(customerRepo);
        }

        public void AddCustomer(string name, string phoneNumber)
        {
            Customers.Add(customerRepo.AddCustomer(name, phoneNumber));
        }
    }
}
