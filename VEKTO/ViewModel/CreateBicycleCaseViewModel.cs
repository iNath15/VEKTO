using System;
using System.Collections.Generic;
using System.Text;
using VEKTO.Model;

namespace VEKTO.ViewModel
{
    public class CreateBicycleCaseViewModel
    {
        private readonly BicycleRepository bicycleRepo;
        private readonly BicycleCaseRepository bicycleCaseRepo;

        public List<Customer> Customers { get; }
        public List<Employee> Employees { get; }
        public Status[] StatusOptions { get; } = Enum.GetValues<Status>();

        public Customer SelectedCustomer { get; set; }
        public Employee SelectedEmployee { get; set; }
        public Status SelectedStatus { get; set; } = Status.Awaiting;
        public string BikeBrand { get; set; } = "";
        public string RepairDescription { get; set; } = "";
        public DateTime DateCreated => DateTime.Today;

        public BicycleCase CreatedCase { get; private set; }

        public CreateBicycleCaseViewModel(CustomerRepository customerRepo, BicycleRepository bicycleRepo, EmployeeRepository employeeRepo, BicycleCaseRepository bicycleCaseRepo) {
            this.bicycleRepo = bicycleRepo;
            this.bicycleCaseRepo = bicycleCaseRepo;
            Customers = customerRepo.GetAll();
            Employees = employeeRepo.GetAll();
        }

        public string Create() {
            if (SelectedCustomer == null) {
                return "vælg en kunde";
            }

            if (string.IsNullOrWhiteSpace(RepairDescription) || BikeBrand.Contains(';')) {
                return "Beskrivelsen af reparation må ikke være tom";
            }

            Bicycle bicycle = bicycleRepo.AddBicycle(BikeBrand, SelectedCustomer);
            CreatedCase = bicycleCaseRepo.AddBicycleCase(bicycle, RepairDescription, SelectedStatus, SelectedEmployee);

            return null;
        }
    }
}
