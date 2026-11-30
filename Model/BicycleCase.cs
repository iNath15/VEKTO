using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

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
        public string RepairDescription { get; private set; }
        public Status CaseStatus { get; private set; }
        public Employee Responsible { get; private set; }
        public DateTime DateComplete { get; private set; }

        private DateTime dateCreated;
        public DateTime DateCreated
        {
            get { return dateCreated; }
            set { dateCreated = DateTime.Now; }
        }

        public BicycleCase(int caseNumber, string repDesc, Status caseStatus, DateTime dateComplete)
        {
            CaseNumber = caseNumber;
            RepairDescription = repDesc;
            CaseStatus = caseStatus;
            DateComplete = dateComplete;
        }

        public void Update(string repDesc, Status caseStatus, DateTime dateComplete)
        {
            RepairDescription = repDesc;
            CaseStatus = caseStatus;
            DateComplete = dateComplete;
        }

        public void SetEmployee(Employee employee)
        {
            Responsible = employee;
        }
    }
}
