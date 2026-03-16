namespace ACS.Sports.DAL.Models
{
    public class EntryAgeGroupIDData : BaseResponse
    {
        public EntryAgeGroupIDData() 
        {

        }

        public int AgeGroupID { get; set; }

        public string AgeGroupName { get; set; }

        public override string ToString()
        {
            return $"{AgeGroupName} ";
        }
    }
}
