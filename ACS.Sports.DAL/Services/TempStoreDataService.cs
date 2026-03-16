using ACS.Sports.DAL.DBContext;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ACS.Sports.DAL.Services
{
    public class TempStoreDataService
    {
        private readonly string _connectionString = "data source=acsserver.southindia.cloudapp.azure.com;initial catalog=SportsAppV2;persist security info=True;user id=sa;password=ACS@123;timeout=600000;TrustServerCertificate=true";
        public async Task CallGetParticipantListSP(short compatitionID, short gameID, short ageGroupID, string gender)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("GetParticipantList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompatitionID", compatitionID);
                cmd.Parameters.AddWithValue("@GameID", gameID);
                cmd.Parameters.AddWithValue("@AgeGroupID", ageGroupID);
                cmd.Parameters.AddWithValue("@Gender", gender);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
