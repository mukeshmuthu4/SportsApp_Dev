namespace ACS.Sports.DAL.Models
{
    public class CompetitionMasterListViewData : BaseResponse
    {
        public CompetitionMasterListViewData() 
        {

        }

        public short CompetitionID { get; set; }

        public string CompetitionCode { get; set; }
        public string CompetitionName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public short CompetitionTypeID { get; set; }
        public string EventOrganizer { get; set; }
        public string EventName { get; set; }
        public string Venue { get; set; }
        public string EventDate { get; set; }


        public override string ToString()
        {
            return $"{CompetitionCode} ({CompetitionName}) ({StartDate})({EndDate})({CompetitionTypeID})({EventOrganizer})({EventName})({Venue})({EventDate})";
        }
    }
}
