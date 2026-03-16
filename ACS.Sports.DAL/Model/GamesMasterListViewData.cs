namespace ACS.Sports.DAL.Models
{
    public class GamesMasterListViewData : BaseResponse
    {
        public GamesMasterListViewData() 
        {

        }

        public short GameID { get; set; }

        public string GameCode { get; set; }
        public string GameName { get; set; }
        public string ResultType { get; set; }

        public override string ToString()
        {
            return $"{GameCode} ({GameName})  ({ResultType}) ";
        }
    }
}
