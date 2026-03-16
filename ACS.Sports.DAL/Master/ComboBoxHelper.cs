using ACS.Sports.DAL.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Models;
using Microsoft.EntityFrameworkCore;
using ACS.Sports.DAL.Model;

namespace ACS.Sports.DAL.Master
{
    public class ComboBoxHelper
    {


        public static string ValidateUser(string userName, string password)
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var userDetails = (from b in db.User_LoginUserTable where b.UserName == userName select b).FirstOrDefault();


            if (userDetails == null)
            {
                return "Enter valid Username and Password";
            }
            if (userDetails.IsDisabled == true || userDetails.IsLockedOut == true)
            {
                return "Enter valid Username and Password";
            }
            string saltedPassword = EncryptPassword(password, userDetails.PasswordSalt);

            if (userDetails.Password != saltedPassword)
            {
                return "Enter valid Username and Password";
            }
            else
            {
                return "Success";
            }
        }
        private static string EncryptPassword(string password, string salt)
        {
            string saltPassword = password + salt;
            byte[] b = Encoding.Unicode.GetBytes(saltPassword);
            return Convert.ToBase64String(new System.Security.Cryptography.SHA1Managed().ComputeHash(b));
        }
        public static async Task<List<CompetitionTypeData>> GetAllCompetitionType()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var competitionType = (from b in CompetitionTypeTable.GetAllItems(db).ToList()
                                   select new CompetitionTypeData
                                   {
                                       CompetitionTypeID = b.CompetitionTypeID,
                                       CompetitionName = b.CompetitionName,
                                   }).ToList();
            return competitionType;
        }
        public static async Task<List<SportsSettingData>> GetAllSportsSetting()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var sportsSettings = (from s in SportsSettingsTable.GetAllItems(db).ToList()
                                  select new SportsSettingData
                                  {
                                      SettingName = s.SettingName,
                                      Value = s.Value
                                  }).ToList();

            return sportsSettings;
        }

        public static async Task<List<CompetitionIDData>> GetAllCompetitionID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var competitionID = (from b in CompetitionTable.GetAllItems(db).ToList()
                                 select new CompetitionIDData
                                 {
                                     CompetitionTypeID = (byte)b.CompetitionID,
                                     CompetitionName = b.CompetitionName,
                                 }).ToList();
            return competitionID;
        }

        public static async Task<List<ParticipantMasterCityIDData>> GetAllCityID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var cityID = (from b in CityTable.GetAllItems(db).ToList()
                          select new ParticipantMasterCityIDData
                          {
                              CityID = (byte)b.CityID,
                              CityName = b.CityName,
                          }).ToList();
            return cityID;
        }

        public static async Task<List<ParticipantMasterStateIDData>> GetAllStateID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var stateID = (from b in StateTable.GetAllItems(db).ToList()
                           select new ParticipantMasterStateIDData
                           {
                               StateID = (short)b.StateID,
                               StateName = b.StateName,
                           }).ToList();
            return stateID;
        }
        public static async Task<List<EntryGameIDData>> GetAllGameID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var gameID = (from b in GameTable.GetAllItems(db).ToList()
                          select new EntryGameIDData
                          {
                              GameID = b.GameID,
                              GameName = b.GameName,
                              ResultType = b.ResultType,
                              IsManualPosition = (bool)b.IsManualPosition
                          }).ToList();
            return gameID;
        }

        public static async Task<List<EntryAgeGroupIDData>> GetAllAgeGroupID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var ageGroupID = (from b in AgeGroupTable.GetAllItems(db).ToList()
                              select new EntryAgeGroupIDData
                              {
                                  AgeGroupID = b.AgeGroupID,
                                  AgeGroupName = b.AgeGroupName,
                              }).ToList();
            return ageGroupID;
        }
        public static async Task<List<ZoneIDData>> GetAllZoneID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var zoneID = (from b in ZoneTable.GetAllItems(db).ToList()
                              select new ZoneIDData
                              {
                                  ZoneID = (short)b.ZoneID,
                                  ZoneName = b.ZoneName,
                              }).ToList();
            return zoneID;
        }
        public static async Task<List<SchoolIDData>> GetAllSchoolID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var zoneID = (from b in SchoolTable.GetAllItems(db).ToList()
                          select new SchoolIDData
                          {
                              SchoolID = (short)b.SchoolID,
                              SchoolName = b.SchoolName,
                          }).ToList();
            return zoneID;
        }
        public static async Task<List<EntryParticipantIDData>> GetAllParticipantID()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var participantID = (from b in ParticipantTable.GetAllItems(db).ToList()
                                 select new EntryParticipantIDData
                                 {
                                     ParticipantID = b.ParticipantID,
                                     ParticipantName = b.ParticipantName,
                                 }).ToList();
            return participantID;
        }

        public static async Task<List<SportsSettingData>> GetAllSportsSettingName()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var settingID = (from b in SportsSettingsTable.GetAllItems(db).ToList()
                             select new SportsSettingData
                             {
                                 SportsSettingsID = b.SportsSettingsID,
                                 SettingName = b.SettingName,
                                 Value = b.Value,
                             }).ToList();
            return settingID;
        }

        public static async Task<List<DynamicData>> GetAllGroupBy()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var groupByID = (from b in DynamicTable.GetAllItems(db).ToList()
                             where b.ID == 7
                             select new DynamicData
                             {
                                 DisplayText = b.DisplayText,

                                 Value = b.Value,
                             }).ToList();
            return groupByID;
        }
        public static async Task<List<DynamicData>> GetAllGender()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var genderID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 1
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return genderID;
        }

        public static async Task<List<DynamicData>> GetAllResultType()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var resultTypeID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 404
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return resultTypeID;
        }
        public static async Task<List<DynamicData>> GetAllResultTypes()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var resultTypeID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 5
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return resultTypeID;
        }
        public static async Task<List<DynamicData>> GetAllReportType()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var resultTypeID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 402
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return resultTypeID;
        }
        public static async Task<List<DynamicData>> GetAllEventReportType()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var resultTypeID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 8
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return resultTypeID;
        }

        public static async Task<List<DynamicData>> GetAllSortBy()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var resultTypeID = (from b in DynamicTable.GetAllItems(db).ToList()
                                where b.ID == 6
                                select new DynamicData
                                {
                                    DisplayText = b.DisplayText,

                                    Value = b.Value,
                                }).ToList();
            return resultTypeID;
        }
        public static async Task<List<DynamicData>> GetAllReportFor()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
            var reportID = (from b in DynamicTable.GetAllItems(db).ToList()
                            where b.ID == 403
                            select new DynamicData
                            {
                                DisplayText = b.DisplayText,

                                Value = b.Value,
                            }).ToList();
            return reportID;
        }

        public static async Task<string> GetSettingValueAsync(int settingID)
        {
            using (var db = SportsAppV2Context.CreateNewContext())
            {
                var setting = await db.SportsSettingsTable
                                     .Where(s => s.SportsSettingsID == settingID)
                                     .Select(s => s.Value)
                                     .FirstOrDefaultAsync();

                return setting ?? "0"; // Return "0" if setting is not found
            }
        }




        #region City Master

        public static async Task<List<CityMasterListViewData>> GetAllCityList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var cityList = (from b in CityTable.GetAllItems(db).ToList()
                            orderby b.CityID, b.CityName
                            select new CityMasterListViewData
                            {
                                CityId = b.CityID,
                                CityNames = b.CityName,
                                CityShortNames = b.CityShortName
                            }).ToList();
            return cityList;
        }
        public static async Task<int> GetCityCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.CityTable.CountAsync();
        }
        #endregion

        #region Age Master
        public static async Task<List<AgeGroupListViewData>> GetAllAgeGroupList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var ageGroupList = (from b in AgeGroupTable.GetAllItems(db).ToList()
                                orderby b.AgeGroupID, b.AgeGroupName, b.StartAge, b.EndAge, b.CodePrefix, b.LastUsedNoM, b.LastUsedNoF, b.LastUsedNoB, b.LastUsedNoG
                                select new AgeGroupListViewData
                                {
                                    AgeGroupID = b.AgeGroupID,
                                    AgeGroupName = b.AgeGroupName,
                                    StartAge = b.StartAge,
                                    EndAge = b.EndAge,
                                    CodePrefix = b.CodePrefix,
                                    LastUsedNoM = b.LastUsedNoM,
                                    LastUsedNoF = b.LastUsedNoF,
                                    LastUsedNoB = b.LastUsedNoB,
                                    LastUsedNoG = b.LastUsedNoG,

                                }).ToList();
            return ageGroupList;
        }
        public static async Task<int> GetAgeCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.AgeGroupTable.CountAsync();
        }
        public static async Task<List<AgeGroupCount>> GetAgeGroupCountsAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var result = await (from p in db.ParticipantTable
                                join a in db.AgeGroupTable on p.GroupID equals a.AgeGroupID
                                group p by a.AgeGroupName into g
                                select new AgeGroupCount
                                {
                                    AgeGroupName = g.Key ?? "Unknown",
                                    Count = g.Count()
                                }).ToListAsync();

            return result;
        }

        public class AgeGroupCount
        {
            public string AgeGroupName { get; set; } = string.Empty;
            public int Count { get; set; }
        }

        #endregion
        #region Competition Master
        public static async Task<List<CompetitionMasterListViewData>> GetAllCompetitionList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var competitionList = (from b in CompetitionTable.GetAllItems(db).ToList()
                                   orderby b.CompetitionCode, b.CompetitionName, b.StartDate, b.EndDate, b.CompetitionTypeID,b.EventOrganizer,b.EventName,b.Venue,b.EventDate
                                   select new CompetitionMasterListViewData
                                   {
                                       CompetitionID = b.CompetitionID,
                                       CompetitionCode = b.CompetitionCode,
                                       CompetitionName = b.CompetitionName,
                                       StartDate = (DateTime)b.StartDate,
                                       EndDate = (DateTime)b.EndDate,
                                       CompetitionTypeID = (byte)b.CompetitionTypeID,
                                       EventOrganizer = b.EventOrganizer,
                                       EventName = b.EventName,
                                       Venue = b.Venue,
                                       EventDate = b.EventDate

                                   }).ToList();
            return competitionList;
        }
        public static async Task<int> GetCompetationCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.CompetitionTable.CountAsync();
        }
        public static async Task<List<CompetitionTypeCount>> GetCompetitionTypeCountsAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var result = await db.CompetitionTable
                .Where(c => c.CompetitionType != null)  // ensure type exists
                .GroupBy(c => c.CompetitionType.CompetitionName)
                .Select(g => new CompetitionTypeCount
                {
                    CompetitionTypeName = g.Key ?? "Unknown",
                    Count = g.Count()
                })
                .ToListAsync();

                    return result;
        }
        public class CompetitionTypeCount
        {
            public string CompetitionTypeName { get; set; } = string.Empty;
            public int Count { get; set; }
        }
        public static async Task<string> GetNextCompetitionCodeAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var codes = await db.CompetitionTable
                .Where(c => !string.IsNullOrEmpty(c.CompetitionCode))
                .Select(c => c.CompetitionCode)
                .ToListAsync();

            var numericCodes = codes
                .Select(code =>
                {
                    int value;
                    return int.TryParse(code, out value) ? value : 0;
                })
                .ToList();

            int maxCode = numericCodes.Any() ? numericCodes.Max() : 0;
            return (maxCode + 1).ToString(); // Return "113" if max is "112"
        }


        #endregion

        #region Game Master
        public static async Task<List<GamesMasterListViewData>> GetAllGameList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var competitionList = (from b in GameTable.GetAllItems(db).ToList()
                                   orderby b.GameCode, b.GameName, b.ResultsTable
                                   select new GamesMasterListViewData
                                   {
                                       GameID = b.GameID,
                                       GameCode = b.GameCode,
                                       GameName = b.GameName,
                                       ResultType = b.ResultType,

                                   }).ToList();
            return competitionList;
        }
        public static async Task<int> GetGameCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.GameTable.CountAsync();
        }
        public static async Task<string> GetNextGameCodeAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var codes = await db.GameTable
                .Where(g => !string.IsNullOrEmpty(g.GameCode))
                .Select(g => g.GameCode)
                .ToListAsync();

            // Convert codes to integers safely
            var numericCodes = codes
                .Select(code =>
                {
                    int result;
                    return int.TryParse(code, out result) ? result : 0;
                })
                .ToList();

            int maxCode = numericCodes.Any() ? numericCodes.Max() : 0;

            return (maxCode + 1).ToString();
        }

        #endregion

        #region ParticipantMaster MasterS
        public static async Task<List<ParticipantMasterListViewData>> GetAllParticipantList()
        {
            try
            {
                using var db = SportsAppV2Context.CreateNewContext();

                var participantList = (from b in ParticipantTable.GetAllItems(db)

                                       join comp in db.CompetitionTable on b.CompetitionID equals comp.CompetitionID into compJoin
                                       from comp in compJoin.DefaultIfEmpty()

                                       join st in db.StateTable on b.StateID equals st.StateID into stateJoin
                                       from st in stateJoin.DefaultIfEmpty()

                                       join ct in db.CityTable on b.CityID equals ct.CityID into cityJoin
                                       from ct in cityJoin.DefaultIfEmpty()

                                       orderby b.ParticipantID, b.ParticipantCode, b.ParticipantName
                                       select new ParticipantMasterListViewData
                                       {
                                           ParticipantID = (short)b.ParticipantID,
                                           ParticipantCode = b.ParticipantCode,
                                           ParticipantName = b.ParticipantName,
                                           FatherName = b.FatherName,
                                           GroupID = b.GroupID,
                                           DOB = b.DOB,  // keep nullable
                                           Gender = b.Gender,
                                           MobileNo = b.MobileNo,
                                           Address1 = b.Address1,
                                           Address2 = b.Address2,
                                           Area = b.Area,
                                           Country = b.Country,
                                           CompetitionID = b.CompetitionID.HasValue ? (short?)b.CompetitionID.Value : null,
                                           CompetitionName = comp != null ? comp.CompetitionName : null,
                                           CreatedDate = b.CreatedDate,
                                           School = b.School,
                                           StandardName = b.StandardName,
                                           AdmissionNo = b.AdmissionNo,
                                           PhotoNo = b.PhotoNo,
                                           CityID = b.CityID.HasValue ? (short?)b.CityID.Value : null,
                                           CityName = ct != null ? ct.CityName : null,
                                           StateID = b.StateID.HasValue ? (short?)b.StateID.Value : null,
                                           StateName = st != null ? st.StateName : null
                                       }).ToList();

                return participantList;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading participants: " + ex);
                throw; // or return new List<ParticipantMasterListViewData>();
            }

        }

        //public static async Task<List<ParticipantMasterListViewData>> GetAllParticipantList()
        //{
        //    SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            //    var participantList = (from b in ParticipantTable.GetAllItems(db).ToList()

            //                               // Join Competition table
            //                           join comp in db.CompetitionTable on b.CompetitionID equals comp.CompetitionID into compJoin
            //                           from comp in compJoin.DefaultIfEmpty()

            //                               // Join State table
            //                           join st in db.StateTable on b.StateID equals st.StateID into stateJoin
            //                           from st in stateJoin.DefaultIfEmpty()

            //                               // Join City table
            //                           join ct in db.CityTable on b.CityID equals ct.CityID into cityJoin
            //                           from ct in cityJoin.DefaultIfEmpty()

            //                           orderby b.ParticipantID, b.ParticipantCode, b.ParticipantName
            //                           select new ParticipantMasterListViewData
            //                           {
            //                               ParticipantID = (short)b.ParticipantID,
            //                               ParticipantCode = b.ParticipantCode,
            //                               ParticipantName = b.ParticipantName,
            //                               FatherName = b.FatherName,
            //                               GroupID = (short?)b.GroupID,
            //                               DOB = (DateTime)b.DOB,
            //                               Gender = b.Gender,
            //                               MobileNo = b.MobileNo,
            //                               Address1 = b.Address1,
            //                               Address2 = b.Address2,
            //                               Area = b.Area,
            //                               Country = b.Country,
            //                               CompetitionID = (short?)b.CompetitionID,
            //                               CompetitionName = comp?.CompetitionName,
            //                               CreatedDate = b.CreatedDate,
            //                               School = b.School,
            //                               StandardName = b.StandardName,
            //                               AdmissionNo = b.AdmissionNo,
            //                               PhotoNo = b.PhotoNo,
            //                               CityID = (short?)b.CityID,
            //                               CityName = ct?.CityName,
            //                               StateID = (short?)b.StateID,
            //                               StateName = st?.StateName
            //                           }).ToList();

            //    return participantList;
            //}

            //public static async Task<List<ParticipantMasterListViewData>> GetAllParticipantList()
            //{
            //    SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            //    var participantList = (from b in ParticipantTable.GetAllItems(db).ToList()
            //                           orderby b.ParticipantID, b.ParticipantCode, b.ParticipantName, b.FatherName, b.GroupID, b.DOB, b.Gender, b.MobileNo, b.Address1, b.Address2,
            //                           b.Area, b.Country, b.CompetitionID, b.CreatedDate, b.School, b.StandardName, b.AdmissionNo, b.PhotoNo, b.CityID, b.StateID

            //                           select new ParticipantMasterListViewData
            //                           {
            //                               ParticipantID = (short)b.ParticipantID,
            //                               ParticipantCode = b.ParticipantCode,
            //                               ParticipantName = b.ParticipantName,
            //                               FatherName = b.FatherName,
            //                               GroupID = (short?)b.GroupID,
            //                               DOB = b.DOB,
            //                               Gender = b.Gender,
            //                               MobileNo = b.MobileNo,
            //                               Address1 = b.Address1,
            //                               Address2 = b.Address2,
            //                               Area = b.Area,
            //                               Country = b.Country,
            //                               CompetitionID = (short?)b.CompetitionID,
            //                               CreatedDate = b.CreatedDate,
            //                               School = b.School,
            //                               StandardName = b.StandardName,
            //                               AdmissionNo = b.AdmissionNo,
            //                               PhotoNo = b.PhotoNo,
            //                               CityID = (short?)b.CityID,
            //                               StateID = (short?)b.StateID,
            //                           }).ToList();
            //    return participantList;
            //}
        public static async Task<int> GetParticipantCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.ParticipantTable.CountAsync(); 
        }
        public static async Task<List<GenderCount>> GetGenderCountsAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var result = await db.ParticipantTable
                .GroupBy(p => p.Gender)
                .Select(g => new GenderCount
                {
                    Category = g.Key,
                    Value = g.Count()
                })
                .ToListAsync();

            return result;
        }
        public class GenderCount
        {
            public string Category { get; set; }  
            public int Value { get; set; }   
        }


        #endregion

        #region State Master 
        public static async Task<List<StateMasterListViewData>> GetAllStateList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var competitionList = (from b in StateTable.GetAllItems(db).ToList()
                                   orderby b.StateName, b.StateShortName, b.MaxParticipants
                                   select new StateMasterListViewData
                                   {
                                       StateID = (short)b.StateID,
                                       StateName = b.StateName,
                                       StateShortName = b.StateShortName,
                                       MaxParticipants = b.MaxParticipants,

                                   }).ToList();
            return competitionList;
        }
        public static async Task<int> GetStateCountAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();
            return await db.StateTable.CountAsync();
        }
        #endregion
        #region Zone Master 
        public static async Task<List<ZoneMasterListViewData>> GetAllZoneList()
        {
            SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

            var competitionList = (from b in ZoneTable.GetAllItems(db).ToList()
                                   orderby b.ZoneName, b.ZoneShortName
                                   select new ZoneMasterListViewData
                                   {
                                       ZoneID = (short)b.ZoneID,
                                       ZoneName = b.ZoneName,
                                       ZoneShortName = b.ZoneShortName,
                                   }).ToList();
            return competitionList;
        }
        #endregion
        #region Zone Master 
        //public static async Task<List<SchoolMasterListViewData>> GetAllSchoolList()
        //{
        //    SportsAppV2Context db = SportsAppV2Context.CreateNewContext();

        //    var competitionList = (from b in SchoolTable.GetAllItems(db).ToList()
        //                           orderby b.SchoolName, b.SchoolShortName
        //                           select new SchoolMasterListViewData
        //                           {
        //                               SchoolID = (short)b.SchoolID,
        //                               SchoolName = b.SchoolName,
        //                               SchoolShortName = b.SchoolShortName,
        //                           }).ToList();
        //    return competitionList;
        //}
        public static async Task<List<SchoolMasterListViewData>> GetAllSchoolList()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var schoolList = await (from b in db.SchoolTable
                                    .Include(x => x.Zone)  
                                    orderby b.SchoolName, b.SchoolShortName
                                    select new SchoolMasterListViewData
                                    {
                                        SchoolID = (short)b.SchoolID,
                                        SchoolName = b.SchoolName,
                                        SchoolShortName = b.SchoolShortName,
                                        ZoneName = b.Zone != null ? b.Zone.ZoneName : string.Empty 
                                    }).ToListAsync();

            return schoolList;
        }

        #endregion
        #region ImportParticipant
        public static int GetNextParticipantCode(SportsAppV2Context db)
        {
            var numericCodes = db.ParticipantTable
                                 .Select(p => p.ParticipantCode)
                                 .ToList() 
                                 .Where(code => int.TryParse(code, out _))
                                 .Select(code => int.Parse(code));

            // Return next available ID
            return numericCodes.Any() ? numericCodes.Max() + 1 : 1;
        }

        #endregion

        #region Result Entry
        public static async Task<ResultEntry> GetLatestResultEntryAsync()
        {
            using (var db = SportsAppV2Context.CreateNewContext())
            {
                var result = await (from r in db.ResultsTable
                                    join c in db.CompetitionTable on r.CompatitionID equals c.CompetitionID
                                    join g in db.GameTable on r.GameID equals g.GameID
                                    join ag in db.AgeGroupTable on r.AgeGroupID equals ag.AgeGroupID
                                    orderby r.EventDate descending
                                    select new ResultEntry
                                    {
                                        CompetitionID = c.CompetitionID,
                                        CompetitionName = c.CompetitionName,
                                        GameID = g.GameID,
                                        GameName = g.GameName,
                                        AgeGroupID = ag.AgeGroupID,
                                        AgeGroupName = ag.AgeGroupName,
                                        Gender = r.Gender,
                                        EventDate = r.EventDate
                                    }).FirstOrDefaultAsync();

                return result;
            }
        }
        #endregion
    }
}