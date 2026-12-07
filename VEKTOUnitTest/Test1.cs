using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.NetworkInformation;
using VEKTO.Model;

namespace VEKTOUnitTest {
    [TestClass]
    public class RepositoryTests {
        private string originalDir = "";
        private string testDir = "";

        [TestInitialize]
        public void Setup() {
            originalDir = Environment.CurrentDirectory;
            testDir = Path.Combine(Path.GetTempPath(), "VEKTO-test-" + Guid.NewGuid());

            Directory.CreateDirectory(Path.Combine(testDir, "Data"));

            File.WriteAllText(Path.Combine(testDir, "Data", "Customers.csv"), "");
            File.WriteAllText(Path.Combine(testDir, "Data", "Bicycles.csv"), "");
            File.WriteAllText(Path.Combine(testDir, "Data", "BicycleCases.csv"), "");
            File.WriteAllText(Path.Combine(testDir, "Data", "Employees.csv"), "Annette");

            Environment.CurrentDirectory = testDir;
        }

        [TestCleanup]
        public void Cleanup() {
            Environment.CurrentDirectory = originalDir;
            Directory.Delete(testDir, true);
        }

        // Opretter repositories i samme rækkefølge som i programmet.
        private class App {
            public CustomerRepository Customers { get; }
            public BicycleRepository Bicycles { get; }
            public BicycleCaseRepository Cases { get; }

            public App() {
                Customers = new CustomerRepository();
                Bicycles = new BicycleRepository(Customers);

                EmployeeRepository employees = new EmployeeRepository();
                Cases = new BicycleCaseRepository(Bicycles, employees);
            }
        }

        [TestMethod]
        public void Bicycle_AfterRestart_KeepsOwner() {
            // Arrange
            App app = new App();

            Customer customer = app.Customers.AddCustomer("Anna Nielsen", "11223344");
            Bicycle bicycle = app.Bicycles.AddBicycle("Trek", customer);

            // Act
            App restarted = new App();
            Bicycle? loaded = restarted.Bicycles.GetFromID(bicycle.BikeID);

            // Assert
            Assert.IsNotNull(loaded);
            Assert.AreEqual("Trek", loaded.Brand);
            Assert.AreEqual(customer.CustomerID, loaded.Owner.CustomerID);
        }

        [TestMethod]
        public void BicycleCase_AfterRestart_KeepsCustomer() {
            // Arrange
            App app = new App();

            Customer customer = app.Customers.AddCustomer("Anna Nielsen", "11223344");
            Bicycle bicycle = app.Bicycles.AddBicycle("Trek", customer);
            BicycleCase bicycleCase = app.Cases.AddBicycleCase(
                bicycle, "Skift kæde", Status.Awaiting);

            // Act
            App restarted = new App();
            BicycleCase? loaded = restarted.Cases.GetByCaseNumber(bicycleCase.CaseNumber);

            // Assert
            Assert.IsNotNull(loaded);
            Assert.AreEqual("Anna Nielsen", loaded.Customer.Name);
            Assert.AreEqual(
                loaded.Bicycle.Owner.CustomerID,
                loaded.Customer.CustomerID);
        }

        [TestMethod]
        public void GetByCustomer_ReturnsCorrectCases() {
            // Arrange
            App app = new App();

            Customer anna = app.Customers.AddCustomer("Anna Nielsen", "11223344");
            Customer bo = app.Customers.AddCustomer("Bo Hansen", "55667788");

            Bicycle annasBike = app.Bicycles.AddBicycle("Trek", anna);
            Bicycle bosBike = app.Bicycles.AddBicycle("Gazelle", bo);

            app.Cases.AddBicycleCase(annasBike, "Bremser", Status.Awaiting);
            app.Cases.AddBicycleCase(annasBike, "Dæk", Status.Awaiting);
            app.Cases.AddBicycleCase(bosBike, "Lys", Status.Awaiting);

            // Act
            var annasCases = app.Cases.GetByCustomer(anna);
            var bosCases = app.Cases.GetByCustomer(bo);

            // Assert
            Assert.AreEqual(2, annasCases.Count);
            Assert.AreEqual(1, bosCases.Count);
        }
    }
}