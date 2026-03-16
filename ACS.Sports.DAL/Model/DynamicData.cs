namespace ACS.Sports.DAL.Models
{
    public class DynamicData : BaseResponse
    {
        public DynamicData() 
        {

        }

        public int ID { get; set; }

        public string DisplayText { get; set; }

        public string Value { get; set; }
        public override string ToString()
        {
            return $"{DisplayText} ";
        }



    }
}
