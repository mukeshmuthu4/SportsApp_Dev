namespace ACS.Sports.App.Models.Mobile
{
    public partial class BaseRequestData
    {
        public BaseRequestData()
        {
            InitParameters();
        }

        partial void InitParameters();

        public string DeviceSerialNo { get; set; }

        public int UserID { get; set; }

        public int WarehouseID { get; set; }
    }
}
