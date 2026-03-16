namespace ACS.Sports.DAL.Models
{
    public class AgeGroupListViewData : BaseResponse
    {
        public AgeGroupListViewData() 
        {

        }

        public int AgeGroupID { get; set; }

        public string AgeGroupName { get; set; }
        public short StartAge { get; set; }
        public short EndAge { get; set; }
        public string CodePrefix { get; set; }
        public short LastUsedNoM { get; set; }
        public short LastUsedNoF { get; set; }
        //public short LastUsedNoC { get; set; }
        public short LastUsedNoB { get; set; }
        public short LastUsedNoG { get; set; }

        public override string ToString()
        {
            return $"{AgeGroupName} ({StartAge}) ({EndAge})({CodePrefix})({LastUsedNoM})({LastUsedNoF})({LastUsedNoB}) ({LastUsedNoG})";
        }
    }
}
