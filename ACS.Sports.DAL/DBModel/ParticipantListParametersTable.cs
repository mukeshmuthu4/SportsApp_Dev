using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.DBModel
{
    public class ParticipantListParametersTable
    {
        public int ID { get; set; }
        public DateTime ExecutionTime { get; set; } = DateTime.Now;
        public short? CompatitionID { get; set; }
        public short? GameID { get; set; }
        public short? AgeGroupID { get; set; }
        public string Gender { get; set; }
    }
}
