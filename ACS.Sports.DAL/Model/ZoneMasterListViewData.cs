using ACS.Sports.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class ZoneMasterListViewData : BaseResponse
    {
        public ZoneMasterListViewData()
        {

        }

        public short ZoneID { get; set; }

        public string ZoneName { get; set; }
        public string ZoneShortName { get; set; }

        public override string ToString()
        {
            return $"{ZoneName} ({ZoneShortName})";
        }
    }
}
