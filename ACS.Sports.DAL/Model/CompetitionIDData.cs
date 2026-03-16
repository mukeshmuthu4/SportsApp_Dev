namespace ACS.Sports.DAL.Models
{
    public class CompetitionIDData : BaseResponse
    {
        public CompetitionIDData() 
        {

        }

        public int CompetitionTypeID { get; set; }

        public string CompetitionName { get; set; }
        public override string ToString()
        {
            return $"{CompetitionName} ";
        }
    }
}
