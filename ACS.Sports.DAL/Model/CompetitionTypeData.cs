namespace ACS.Sports.DAL.Models
{
    public class CompetitionTypeData : BaseResponse
    {
        public CompetitionTypeData() 
        {

        }

        public byte CompetitionTypeID { get; set; }

        public string CompetitionName { get; set; }

        public override string ToString()
        {
            return $"{CompetitionName} ";
        }
    }
}
