namespace VEKTO.Model
{
    public class BicycleCaseRepository
    {
        private List<BicycleCase> BicycleCases = [];

        public BicycleCaseRepository() {
            Load();
        }

        public void Load() {
            foreach (string line in FileHandler.Read("./Data/BicycleCases.csv")) {
                string[] parts = line.Split(';');

                int caseNumber = int.Parse(parts[0]);
                string repDesc = parts[1];
                Status caseStatus = Enum.Parse<Status>(parts[2]);
                DateTime dateCreated = 

                BicycleCases.Add(new BicycleCase(caseNumber, repDesc, caseStatus, ));
            }
        }
    }
}
