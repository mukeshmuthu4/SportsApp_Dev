

namespace ACS.Sports.DAL.Models
{
    public class SportsSettingData : BaseResponse
    {
        public SportsSettingData() 
        {

        }

        public int SportsSettingsID { get; set; }

        public string SettingName { get; set; }

        public string Value { get; set; }
        public override string ToString()
        {
            return $"{SettingName} ({Value}) "; 
        }
    }
}
