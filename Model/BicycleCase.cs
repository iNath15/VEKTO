using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO
{
    internal class BicycleCase
    {
        public string BicDisc { get; set; }
        public int CaseId { get; }
        public int BicycleId { get; }

        public BicycleCase(int caseId, int bicycleId)
        {
            CaseId = caseId;
            BicycleId= bicycleId;
        }
    }
}
