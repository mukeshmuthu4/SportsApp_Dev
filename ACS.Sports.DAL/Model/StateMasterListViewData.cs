namespace ACS.Sports.DAL.Models
{
    public class StateMasterListViewData : BaseResponse
    {
        public StateMasterListViewData() 
        {

        }

        public short StateID { get; set; }

        public string StateName { get; set; }
        public string StateShortName { get; set; }
        public short MaxParticipants { get; set; }

        public override string ToString()
        {
            return $"{StateName} ({StateShortName}) ({MaxParticipants})";
        }
    }
}
