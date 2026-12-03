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
        private BicycleRepository bicycleRepo;
        private EmployeeRepository employeeRepo;
        private BicycleCaseRepository bicycleCaseRepo;

        public ObservableCollection<Customer> Customers { get; }
        public ObservableCollection<BicycleCase> BicycleCases { get; }

        public MainWindowViewModel()
        {
            customerRepo = new CustomerRepository();
            bicycleRepo = new BicycleRepository(customerRepo);
            employeeRepo = new EmployeeRepository();
            bicycleCaseRepo = new BicycleCaseRepository(bicycleRepo, employeeRepo);

            Customers = new ObservableCollection<Customer>(customerRepo.GetAll());
            BicycleCases = new ObservableCollection<BicycleCase>(bicycleCaseRepo.GetAll());
        }

        public CreateCustomerViewModel NewCustomerVM() {
            return new CreateCustomerViewModel(customerRepo, bicycleRepo, employeeRepo, bicycleCaseRepo);
        }

        public CreateBicycleCaseViewModel NewBicycleCaseVM()
        {
            return new CreateBicycleCaseViewModel(customerRepo, bicycleRepo, employeeRepo, bicycleCaseRepo);
        }

        public void AddCustomer(string name, string phoneNumber)
        {
            Customers.Add(customerRepo.AddCustomer(name, phoneNumber));
        }
    }
}
