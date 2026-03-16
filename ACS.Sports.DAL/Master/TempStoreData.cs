using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL.Master
{
    public static class TempStoreData
    {
        public static async Task AddParticipantListParameterAsync(ParticipantListParametersTable param)
        {
            using (var db = SportsAppV2Context.CreateNewContext())
            {
                db.ParticipantListParameters.Add(param);
                await db.SaveChangesAsync();
            }
        }
    }
}
