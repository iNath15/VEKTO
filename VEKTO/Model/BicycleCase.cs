namespace VEKTO.Model
{
    public enum Status
    {
        Awaiting,
        InProgress,
        Completed,
        Closed,
    }

    public class BicycleCase
    {

        public int CaseNumber { get; private set; }
        public Bicycle Bicycle { get; private set; }
        public Customer Customer { get; private set; }
        public string RepairDescription { get; private set; }
        public Status CaseStatus { get; private set; }
        public Employee Responsible { get; private set; }
        public DateTime DateCreated { get; private set; }
        public DateTime? DateComplete { get; private set; }

        public BicycleCase(int caseNumber, Bicycle bicycle,
                            string repairDesc, Status caseStatus,
                            DateTime dateCreated, DateTime? dateComplete)
        {
            CaseNumber = caseNumber;
            Bicycle = bicycle;
            RepairDescription = repairDesc;
            CaseStatus = caseStatus;
            DateCreated = dateCreated;
            DateComplete = dateComplete;
            Customer = Bicycle.Owner;
        }

        public void Update(string repDesc, Status caseStatus, DateTime? dateComplete) {
            RepairDescription = repDesc;
            CaseStatus = caseStatus;
            DateComplete = dateComplete;
        }

        public void SetEmployee(Employee employee) {
            Responsible = employee;
        }

    }
}
