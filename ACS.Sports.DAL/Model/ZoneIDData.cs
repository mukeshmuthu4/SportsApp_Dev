using ACS.Sports.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class ZoneIDData : BaseResponse
    {
        public ZoneIDData()
        {

        }

        public int ZoneID { get; set; }

        public string ZoneName { get; set; }
        public override string ToString()
        {
            return $"{ZoneName} ";
        }
    }
}
