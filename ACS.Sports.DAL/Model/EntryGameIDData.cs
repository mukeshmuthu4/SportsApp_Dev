namespace ACS.Sports.DAL.Models
{
    public class EntryGameIDData : BaseResponse
    {
        public EntryGameIDData() 
        {

        }

        public int GameID { get; set; }

        public string GameName { get; set; }

        public string ResultType { get; set; }

        public bool IsManualPosition { get; set; }
        public override string ToString()
        {
            return $"{GameName} ";
        }
    }
}
