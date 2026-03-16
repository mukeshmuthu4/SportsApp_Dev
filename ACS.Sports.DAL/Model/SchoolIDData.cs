using ACS.Sports.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Model
{
    public class SchoolIDData : BaseResponse
    {
        public SchoolIDData()
        {

        }

        public int SchoolID { get; set; }

        public string SchoolName { get; set; }
        public override string ToString()
        {
            return $"{SchoolName} ";
        }
    }
}
