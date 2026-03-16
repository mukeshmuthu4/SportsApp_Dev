namespace ACS.Sports.App.Helpers;

public class AppUserSession : ContentPage
{
	public AppUserSession()
	{
        UserID = 1;
        Username = "Admin";

        LoginDateTime = DateTime.Now;
    }
    public static int UserID { get; set; }
    public static string Username { get; set; } = "Admin";
    public static DateTime LoginDateTime { get; set; }
    public static int WarehouseID { get; set; }
}