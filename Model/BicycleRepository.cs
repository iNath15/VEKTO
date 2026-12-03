using System.IO;

namespace VEKTO.Model
{
    public class BicycleRepository
    {
        private readonly CustomerRepository cusotmerRepo;
        private List<Bicycle> Bicycles = [];

        public BicycleRepository(CustomerRepository customerRepo)
        {
            this.cusotmerRepo = customerRepo;
            Load();
        }

        public Bicycle AddBicycle(string brand, Customer owner)
        {
            if (brand.Contains(';')) {
                throw new ArgumentException("Mærket må ikke indeholde ';'", nameof(brand));
            }

            int newID = 1;
            foreach (Bicycle existing in Bicycles) {
                if (existing.BikeID >= newID) {
                    newID = existing.BikeID + 1;
                }
            }

            Bicycle bicycle = new Bicycle(brand, newID, owner);
            Bicycles.Add(bicycle);
            Save();
            return bicycle;
        }

        public List<Bicycle> GetAll()
        {
            return Bicycles;
        }

        public Bicycle GetFromID(int bikeID) {
            foreach (Bicycle bicycle in Bicycles) {
                if (bicycle.BikeID == bikeID) {
                    return bicycle;
                }
            }
            return null;
        }

        public List<Bicycle> GetByOwner(Customer owner) {
            List<Bicycle> result = [];
            foreach (Bicycle bicycle in Bicycles) {
                if (bicycle.Owner == owner) {
                    result.Add(bicycle);
                }
            }
            return result;
        }

        private void Load()
        {
            int lineNumber = 0;
            foreach (string line in FileHandler.Read("./Data/Bicycles.csv"))
            {
                lineNumber++;
                string[] parts = line.Split(';');
                if (parts.Length != 3) {
                    throw new InvalidDataException(
                        $"Bicycles.csv, linje {lineNumber}: forventede 3 felter, fandt {parts.Length}.");
                }
                string brand = parts[0];
                int bikeID = int.Parse(parts[1]);
                int ownerID = int.Parse(parts[2]);
                Customer owner = cusotmerRepo.GetFromID(ownerID);
                Bicycles.Add(new Bicycle(brand, bikeID, owner));
            }
        }

        private void Save()
        {
            List<string> lines = [];
            foreach (Bicycle bicycle in Bicycles)
            {
                lines.Add($"{bicycle.Brand};{bicycle.BikeID};{bicycle.Owner.CustomerID}");
            }
            FileHandler.Write("./Data/Bicycles.csv", lines);
        }
    }
}   
