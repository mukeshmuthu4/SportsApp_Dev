using ACS.Sports.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class SchoolMasterListViewData : BaseResponse
    {
        public SchoolMasterListViewData()
        {

        }

        public short SchoolID { get; set; }

        public string ZoneName { get; set; }
        public string SchoolName { get; set; }
        public string SchoolShortName { get; set; }

        public override string ToString()
        {
            return $"{ZoneName} {SchoolName} ({SchoolShortName}) ({SchoolID})";
        }
    }
}
