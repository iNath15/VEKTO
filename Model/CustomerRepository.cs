namespace VEKTO.Model
{
    public class CustomerRepository
    {
        private List<Customer> Customers = [];

        public CustomerRepository()
        {
            Load();
        }

        // Garanteret fejl --> hvis gammel kunde slettes & ny kunde tilknyttes gammel kundes ID
        // En bicyclecase med gammelt ID --> tilknyttes den nye kunde (fejl)
        public Customer AddCustomer(string name, string phoneNumber)
        {
            int newID = 0;

            while (true)
            {
                bool taken = false;

                foreach (Customer customer in Customers)
                {
                    if (customer.CustomerID == newID)
                    {
                        taken = true;
                        break;
                    }
                }

                if (!taken)
                {
                    Customer c = new Customer(name, phoneNumber, newID);
                    Customers.Add(c);
                    Save();
                    return c;
                }

                newID++;
            }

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
