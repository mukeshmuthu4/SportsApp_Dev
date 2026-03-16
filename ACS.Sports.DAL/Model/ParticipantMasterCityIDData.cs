namespace ACS.Sports.DAL.Models
{
    public class ParticipantMasterCityIDData : BaseResponse
    {
        public ParticipantMasterCityIDData() 
        {

        }

        public byte CityID { get; set; }

        public string CityName { get; set; }

        public override string ToString()
        {
            return $"{CityName} ";
        }
    }
}
