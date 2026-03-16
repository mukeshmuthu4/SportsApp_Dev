using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class ResultEntry
    {
        public int CompetitionID { get; set; }
        public string CompetitionName { get; set; }
        public int GameID { get; set; }
        public string GameName { get; set; }
        public int AgeGroupID { get; set; }
        public string AgeGroupName { get; set; }
        public string Gender { get; set; }
        public DateTime? EventDate { get; set; }
    }

}
