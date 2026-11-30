using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class BicycleCase
    {
        public int CaseNumber { get; private set; }
        public string RepairDescription { get; private set; }
        public enum Status
        {
            Awaiting,
            InProgress,
            Completed,
            Closed,
        }
        private DateTime dateCreated;

        public DateTime DateCreated
        {
            get { return dateCreated; }
            set { dateCreated = DateTime.Now; }
        }

        public DateTime DateCompleted { get; private set; }
    }
}
