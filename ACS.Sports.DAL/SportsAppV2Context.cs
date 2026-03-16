using Castle.Components.DictionaryAdapter.Xml;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace ACS.Sports.DAL.DBContext
{
    public partial class SportsAppV2Context
    {
        public static SportsAppV2Context CreateNewContext()
        {
            //var contextOptions = new DbContextOptionsBuilder<SportsAppV2Context>().UseSqlServer("data source=acsserver.southindia.cloudapp.azure.com;initial catalog=SportsAppV3;persist security info=True;user id=ACSUser;password=ACS@123;timeout=600000;TrustServerCertificate=true").Options;
            //var contextOptions = new DbContextOptionsBuilder<SportsAppV2Context>().UseSqlServer("data source=ACSBOSRV\\DEV2022;initial catalog=SportsAppV2;persist security info=True;user id=sa;password=Acs123!@#;timeout=600000;TrustServerCertificate=true").Options;
            var contextOptions = new DbContextOptionsBuilder<SportsAppV2Context>().UseSqlServer("data source=BALASUNDARAM\\EX;initial catalog=SportsApp_V2_New;persist security info=True;user id=sa;password=bala123;timeout=600000;TrustServerCertificate=true").Options;
            var db = new SportsAppV2Context(contextOptions);
           // "data source=ACSBOSRV\\DEV2022;initial catalog=SportsAppV2;persist security info=True;user id=sa;password=Acs123!@#;timeout=600000;TrustServerCertificate=true"


             return db;
            

           
        }
    }
}
