using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Models.Mobile
{
    public partial class BaseRequestData
    {
        partial void InitParameters()
        {
            WarehouseID = CurrentSessionViewModel.Current.LocationID;
            UserID = CurrentSessionViewModel.Current.UserID;

            DeviceSerialNo = ACSAppSettings.DeviceIMEI;
        }
    }
}