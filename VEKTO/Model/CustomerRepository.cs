namespace VEKTO.Model
{
    public class CustomerRepository
    {
        private List<Customer> Customers = [];

        public CustomerRepository()
        {
            Load();
        }

        public Customer AddCustomer(string name, string phoneNumber)
        {
            int newID = 1;
            foreach (Customer existing in Customers) {
                if (existing.CustomerID >= newID) {
                    newID = existing.CustomerID + 1;
                }

            }

            Customer customer = new Customer(name, phoneNumber, newID);
            Customers.Add(customer);
            Save();
            return customer;

        }

        public List<Customer> GetAll()
        {
            return Customers;
        }

        public Customer GetFromID(int customerID)
        {
            foreach (Customer customer in Customers)
            {
                if (customer.CustomerID == customerID)
                {
                    return customer;
                }
            }
            return null;
        }

        private void Load() 
        {
            foreach (string line in FileHandler.Read("./Data/Customers.csv")) 
            {
                string[] parts = line.Split(';');
                Customers.Add(new Customer(parts[0], parts[1], int.Parse(parts[2])));
            }
        }

        private void Save() 
        {
            List<string> lines = [];
            foreach (Customer customer in Customers) 
            {
                lines.Add($"{customer.Name};{customer.PhoneNumber};{customer.CustomerID}");
            }

            FileHandler.Write("./Data/Customers.csv", lines);
        }
    }
}
