using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class EmployeeRepository
    {
        private List<Employee> Employees = [];

        public EmployeeRepository()
        {
            Load();
        }

        private void Load()
        {
            foreach (string line in FileHandler.Read("./Data/Employees.csv"))
            {
                Employees.Add(new Employee(line)); 
            }
        }
    }
}
