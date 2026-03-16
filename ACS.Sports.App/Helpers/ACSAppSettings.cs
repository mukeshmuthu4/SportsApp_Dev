using ACS.Sports.DAL.DBContext;
using System.Runtime;

namespace ACS.Sports.App.Helpers;

public static class ACSAppSettings
{
    #region Setting Constants

    private const string ApplicationURLKey = "ApplicationURL";
    private static readonly string ApplicationURLDefault = "http://3.28.61.141";//http://13.71.105.174:8105";

    //private static readonly string ApplicationURLDefault = "http://192.168.137.1:8103";
    //private static readonly string ApplicationURLDefault = "http://10.1.0.56:8080";
    private static readonly string SettingsDefault = string.Empty;
    //private static readonly string ConnectionString = "data source=acsserver.southindia.cloudapp.azure.com;initial catalog=SportsAppV3;persist security info=True;user id=ACSUser;password=ACS@123;timeout=600000;TrustServerCertificate=true";
    //private static readonly string ConnectionString = "data source=ACSBOSRV\\DEV2022;initial catalog=SportsAppV2;persist security info=True;user id=sa;password=Acs123!@#;timeout=600000;TrustServerCertificate=true";
    private static readonly string ConnectionString = "data source=BALASUNDARAM\\EX;initial catalog=SportsApp_V2_New;persist security info=True;user id=sa;password=bala123;timeout=600000;TrustServerCertificate=true";
    #endregion
    public static string GetConnectionString()
    {
        return ConnectionString;
    }
     public static string ApplicationUrls = "http://ulm.devappes.com/";
    public static string ApplicationURL
    {
        get
        {
            var nm = DeviceInfo.Name;

            if ((DeviceInfo.Platform == DevicePlatform.WinUI) && (nm == "BALA_LAPTOP"))
            {
                return "https://localhost:44303";
            }

            return Preferences.Get(ApplicationURLKey, ApplicationURLDefault);
        }
        set
        {
            Preferences.Set(ApplicationURLKey, value);
        }
    }
    public static bool RememberMeEnabled
    {
        get
        {
            return Preferences.Get("__RememberMeEnabled__", false);
        }
        set
        {
            Preferences.Set("__RememberMeEnabled__", value);
        }
    }
    public static string Username
    {
        get
        {
            return Preferences.Get("__Username__", "");
        }
        set
        {
            Preferences.Set("__Username__", value);
        }
    }

    public static string Password
    {
        get
        {
            return Preferences.Get("__Password__", "");
        }
        set
        {
            Preferences.Set("__Password__", value);
        }
    }

    public static short FillingStationID
    {
        get
        {
            return (short)Preferences.Get("__FillingStationID__", -1);
        }
        set
        {
            Preferences.Set("__FillingStationID__", value);
        }
    }

    public static string GridHighlightColor1
    {
        get
        {
            return Preferences.Get("__GridHighlightColor1__", "#FFFF00");
        }
        set
        {
            Preferences.Set("__GridHighlightColor1__", value);
        }
    }

    public static string DeviceIMEI
    {
        get
        {
            //return "c6a19b6d18ddf0bf";
            return DeviceInfo.Current.Idiom.ToString();//.CrossDeviceInfo.Current.Id;
        }
    }
    public static bool InPhase1
    {
        get
        {
            //if ((settings == null) || (settings.Count == 0))
            //    LoadSettings();

            //if (settings.ContainsKey("InPhase1"))
            //    return bool.Parse(settings["InPhase1"]);

            return true;
        }
    }
    public static string AppVersion
    {
        get
        {
            return VersionTracking.CurrentVersion;
        }
    }

    public static string GetAppVersionString()
    {
        return "v" + VersionTracking.CurrentVersion;
    }

    public static bool IsDevSystem
    {
        get
        {
            return true;
        }
    }


    public static bool InDevMode
    {
        get
        {
            //if ((settings == null) || (settings.Count == 0))
            //    LoadSettings();

            //if (settings.ContainsKey("InDevMode"))
            //    return bool.Parse(settings["InDevMode"]);

            return true;
        }
    }
}