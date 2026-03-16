namespace ACS.Sports.DAL.Models
{
    public class ValidateUserResponse : BaseResponse
    {
        public ValidateUserResponse()
        {

        }

        public int UserID { get; set; }

        public string Fullname { get; set; }

        public List<string> AllowedRights { get; set; }

      
    }
}
