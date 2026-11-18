using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO
{
    internal class EmployeeRepository
    {
        private List<Employee> Employees { get; } = new List<Employee>();
        
        public void EmployeeListLoader()
        {
            // Temporary employee array (instead of persistence)
            string[] employeeNames = { 
                "Peter Obling", 
                "Anette", 
                "Kasper", 
                "Mikkel", 
                "Jonas", 
                "Sara"};
            
            foreach (string name in employeeNames)
            {
                Employee em = new Employee(name);
                Employees.Add(em);
            }
        }

        public Employee GetEmployee(string employee)
        {
            // Temporary employee variabel
            Employee selectedEmployee = null;

            foreach (Employee emp in Employees)
            {
                if (emp.Name == employee)
                {
                    selectedEmployee = emp;
                }
            }
            return selectedEmployee;
        }
    }
}
