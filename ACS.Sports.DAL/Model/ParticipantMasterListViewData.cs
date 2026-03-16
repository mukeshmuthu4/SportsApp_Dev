namespace ACS.Sports.DAL.Models
{
    public class ParticipantMasterListViewData : BaseResponse
    {
        public ParticipantMasterListViewData() 
        {

        }

        public short ParticipantID { get; set; }

        public string ParticipantCode { get; set; }
        public string ParticipantName { get; set; }
        public string FatherName { get; set; }
        public short? GroupID { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public string MobileNo { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Area { get; set; }
        public string Country { get; set; }
        public short? CompetitionID { get; set; }
        public string? CompetitionName{ get; set; }
        public DateTime CreatedDate { get; set; }
        public string School { get; set; }
        public string StandardName { get; set; }
        public string AdmissionNo { get; set; }
        public string PhotoNo { get; set; }
        public short? CityID { get; set; }
        public int? StateID { get; set; }
        public string? CityName{ get; set; }
        public string? StateName { get; set; }


        public override string ToString()
        {
            return $"{ParticipantCode} ({ParticipantName}) ({FatherName})({GroupID})({DOB})({Gender})({MobileNo}) ({Address1})({Address2})({Area})" +
                $"({Country})" + $"({CompetitionName})({CreatedDate})({School}) ({StandardName})({AdmissionNo})({PhotoNo})({CityName})({StateName})";

        }
    }
}
