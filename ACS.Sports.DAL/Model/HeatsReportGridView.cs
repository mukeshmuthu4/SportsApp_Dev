using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class HeatsReportGridView
    {
        public int ResultID { get; set; }
        public int? GameID { get; set; }
        public string ParticipantCode { get; set; }
        public string ParticipantName { get; set; }
        public string FatherName { get; set; }
        public string Wind { get; set; }
        public int? MSecond { get; set; }
        public string BipNo { get; set; }
        public string CertificateNo { get; set; }
        public string Trials { get; set; }  // New field
        public string HeatsNo { get; set; } // New field
    }
}
