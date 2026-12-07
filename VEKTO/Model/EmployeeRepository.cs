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

        public Employee GetFromName(string name) {
            foreach (Employee employee in Employees) {
                if (employee.Name == name) {
                    return employee;
                }
            }
            return null;
        }

        public List<Employee> GetAll() {
            return Employees;
        }
    }
}
