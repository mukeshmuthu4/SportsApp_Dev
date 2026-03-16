using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.DAL
{
    public interface IACSDBObject
    {
        IQueryable<BaseEntityObject> GetAllItems(SportsAppV2Context _db, bool includeInactiveItems = true);

        IQueryable<BaseEntityObject> GetAllUserItems(SportsAppV2Context _db, int userID, bool includeInactiveItems = true);

        BaseEntityObject GetItemByID(SportsAppV2Context _db, long itemID);

        bool DeleteObject();
    }
}
