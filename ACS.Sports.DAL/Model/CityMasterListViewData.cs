namespace ACS.Sports.DAL.Models
{
    public class CityMasterListViewData : BaseResponse
    {
        public CityMasterListViewData() 
        {

        }

        public int CityId { get; set; }

        public string CityNames { get; set; }

        public string CityShortNames { get; set; }

        public override string ToString()
        {
            return $"{CityId} ({CityNames}) ({CityShortNames})  ";
        }
    }
}
