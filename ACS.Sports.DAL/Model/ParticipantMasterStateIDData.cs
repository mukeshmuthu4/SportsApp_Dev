namespace ACS.Sports.DAL.Models
{
    public class ParticipantMasterStateIDData : BaseResponse
    {
        public ParticipantMasterStateIDData() 
        {

        }

        public short StateID { get; set; }

        public string StateName { get; set; }

        public override string ToString()
        {
            return $"{StateName} ";
        }
    }
}
