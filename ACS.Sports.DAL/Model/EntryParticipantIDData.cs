namespace ACS.Sports.DAL.Models
{
    public class EntryParticipantIDData : BaseResponse
    {
        public EntryParticipantIDData() 
        {

        }

        public int ParticipantID { get; set; }

        public string ParticipantName { get; set; }

        public override string ToString()
        {
            return $"{ParticipantName} ";
        }
    }
}
