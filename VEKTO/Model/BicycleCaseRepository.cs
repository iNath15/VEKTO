using System.Globalization;
using System.IO;
using System.Numerics;
using System.Windows.Media;

namespace VEKTO.Model
{
    public class BicycleCaseRepository
    {
        private const string FilePath = "./Data/BicycleCases.csv";
        private const string DateFormat = "yyyy-MM-dd";

        private readonly BicycleRepository bicycleRepo;
        private readonly EmployeeRepository employeeRepo;
        private List<BicycleCase> BicycleCases = [];

        public BicycleCaseRepository(BicycleRepository bicycleRepo, EmployeeRepository employeeRepo) {
            this.bicycleRepo = bicycleRepo;
            this.employeeRepo = employeeRepo;
            Load();
        }

        public BicycleCase AddBicycleCase(Bicycle bicycle, string repairDesc, Status status, Employee employee = null) {
            int newNumber = 1;

            foreach (BicycleCase existing in BicycleCases) {
                if (existing.CaseNumber >= newNumber) {
                    newNumber = existing.CaseNumber + 1;
                }
            }

            BicycleCase bicycleCase = new BicycleCase(newNumber, bicycle, repairDesc, status, DateTime.Today, null);
            bicycleCase.SetEmployee(employee);

            BicycleCases.Add(bicycleCase);
            Save();
            return bicycleCase;
        }

        public List<BicycleCase> GetAll() {
            return BicycleCases;
        }

        public BicycleCase GetByCaseNumber(int caseNumber) {
            foreach (BicycleCase bicycleCase in BicycleCases) {
                if (bicycleCase.CaseNumber == caseNumber) {
                    return bicycleCase;
                }
            }
            return null;
        }

        public List<BicycleCase> GetByCustomer(Customer customer) {
            List<BicycleCase> result = [];
            foreach (BicycleCase bicycleCase in BicycleCases) {
                if (bicycleCase.Customer == customer) {
                    result.Add(bicycleCase);
                }
            }
            return result;
        }

        public void Update(BicycleCase bicycleCase) {
            if (!BicycleCases.Contains(bicycleCase)) {
                throw new ArgumentException("Cykelsagen findes ikke", nameof(bicycleCase));
            }
            Save();
        }

        // Indlæser gemte cykelsager fra CSV-fil og genskaber dem som objekter
        public void Load() 
        {
            // Gennemgår filen linjevis og opdeler data i individuelle værdier
            foreach (string line in FileHandler.Read(FilePath)) 
            {
                string[] parts = line.Split(';');

                // Indlæser sagsnummer og genskaber relationen til Bicycle
                int caseNumber = int.Parse(parts[0]);
                Bicycle bicycle = bicycleRepo.GetFromID(int.Parse(parts[1]));
                // Genskaber relationen til Employee hvis en medarbejder er knyttet
                Employee employee = null;
                if (parts[2] != "") 
                {
                    employee = employeeRepo.GetFromName(parts[2]);
                }
                // Konverterer gemte værdier til de relevante datatyper
                Status status = Enum.Parse<Status>(parts[3]);
                DateTime dateCreated = DateTime.ParseExact(parts[4], DateFormat, CultureInfo.InvariantCulture);
                DateTime? dateComplete = null;
                // Håndterer den valgfrie afslutningsdato for cykelsagen
                if (parts[5] != "") 
                {
                    dateComplete = DateTime.ParseExact(parts[5], DateFormat, CultureInfo.InvariantCulture);
                }
                string repairDesc = parts[6];

                // Genskaber BicycleCase objektet og tilknytter eventuel medarbejder
                BicycleCase bicycleCase = new BicycleCase(caseNumber, bicycle, repairDesc, status, dateCreated, dateComplete);
                bicycleCase.SetEmployee(employee);
                // Tilføjer objektet til repositoriets samling
                BicycleCases.Add(bicycleCase);
            }
        }

        public void Save() {
            List<string> lines = [];
            foreach (BicycleCase c in BicycleCases) {

                string employee = "";
                if (c.Responsible != null) {
                    employee = c.Responsible.Name;
                }
                string created = c.DateCreated.ToString(DateFormat, CultureInfo.InvariantCulture);
                string complete = "";
                if (c.DateComplete.HasValue) {
                    complete = c.DateComplete.Value.ToString(DateFormat, CultureInfo.InvariantCulture);
                }

                // Formatering 
                lines.Add($"" +
                    $"{c.CaseNumber};" +
                    $"{c.Bicycle.BikeID};" +
                    $"{employee};" +
                    $"{c.CaseStatus};" +
                    $"{created};" +
                    $"{complete};" +
                    $"{c.RepairDescription}");
            }
            FileHandler.Write(FilePath, lines);
        }

        // escape or unescape methods for repairDesc?
    }
}
