using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ACS.Sports.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACS.Sports.DAL.Model;
using Microsoft.Identity.Client;
using System.Diagnostics;

namespace ACS.Sports.DAL.Master
{
    public class ResultHelper
    {
        //public static async Task<List<ResultEntryGridView>> GetAllResultsWithDisplayAsync()
        //{
        //    using var db = SportsAppV2Context.CreateNewContext();

        //    var results = await (
        //        from result in db.ResultsTable
        //        join participant in db.ParticipantTable
        //            on result.ParticipantID equals participant.ParticipantID into participantGroup
        //        from participant in participantGroup.DefaultIfEmpty() // Left join

        //        join competition in db.CompetitionTable
        //            on result.CompatitionID equals competition.CompetitionID into competitionGroup
        //        from competition in competitionGroup.DefaultIfEmpty() // Left join

        //        join game in db.GameTable
        //            on result.GameID equals game.GameID into gameGroup
        //        from game in gameGroup.DefaultIfEmpty() // Left join

        //        join ageGroup in db.AgeGroupTable
        //            on result.AgeGroupID equals ageGroup.AgeGroupID into ageGroupGroup
        //        from ageGroup in ageGroupGroup.DefaultIfEmpty() // Left join

        //        select new ResultEntryGridView
        //        {
        //            ResultID = result.ResultID,
        //            CompetitionID = (short)result.CompatitionID,
        //            CompetitionName = competition != null ? competition.CompetitionName : "Unknown Competition",
        //            GameID = (short)result.GameID,
        //            GameName = game != null ? game.GameName : "Unknown Game",
        //            AgeGroupID = (short)result.AgeGroupID,
        //            AgeGroupName = ageGroup != null ? ageGroup.AgeGroupName : "Unknown Age Group",
        //            Gender = result.Gender ?? "Unknown",
        //            ParticipantID = (int)result.ParticipantID, // Always take from ResultsTable
        //            ParticipantCode = participant != null ? participant.ParticipantCode : "N/A",
        //            ParticipantName = participant != null ? participant.ParticipantName : "N/A",
        //            FatherName = participant != null ? participant.FatherName : "N/A",
        //            Wind = result.Wind,
        //            Perfomance = result.Performance,
        //            Data = result.Data,
        //            Time = result.Time,
        //            MSecond = result.MSecond,
        //            BipNo = result.BipNo,
        //            HeatsNo = result.HeatsNo,
        //            Trials = result.Trials,
        //            PreviousRecord = result.PreviousRecord,
        //            CertificateNo = result.CertificateNo
        //        }).ToListAsync();

        //    // Log the number of results and ParticipantIDs retrieved
        //    Console.WriteLine($"GetAllResultsWithDisplayAsync: Retrieved {results.Count} results.");
        //    Console.WriteLine($"ParticipantIDs: {string.Join(", ", results.Select(r => r.ParticipantID))}");

        //    return results;
        //}
        //public static async Task<List<ResultEntryGridView>> GetAllResultsWithDisplayAsync()
        //{
        //    using var db = SportsAppV2Context.CreateNewContext();

        //    // 1. Participants WITH results
        //    var resultsQuery =
        //        from result in db.ResultsTable
        //        join participant in db.ParticipantTable
        //            on result.ParticipantID equals participant.ParticipantID
        //        join competition in db.CompetitionTable
        //            on result.CompatitionID equals competition.CompetitionID into competitionGroup
        //        from competition in competitionGroup.DefaultIfEmpty()
        //        join game in db.GameTable
        //            on result.GameID equals game.GameID into gameGroup
        //        from game in gameGroup.DefaultIfEmpty()
        //        join ageGroup in db.AgeGroupTable
        //            on result.AgeGroupID equals ageGroup.AgeGroupID into ageGroupGroup
        //        from ageGroup in ageGroupGroup.DefaultIfEmpty()
        //        select new ResultEntryGridView
        //        {
        //            ResultID = result.ResultID,
        //            CompetitionID = (short)result.CompatitionID,
        //            CompetitionName = competition != null ? competition.CompetitionName : "N/A",
        //            GameID = (short)result.GameID,
        //            GameName = game != null ? game.GameName : "N/A",
        //            AgeGroupID = (short)result.AgeGroupID,
        //            AgeGroupName = ageGroup != null ? ageGroup.AgeGroupName : "N/A",
        //            Gender = result.Gender,
        //            ParticipantID = (int)result.ParticipantID,
        //            ParticipantCode = participant.ParticipantCode,
        //            ParticipantName = participant.ParticipantName,
        //            FatherName = participant.FatherName,
        //            // extra result fields
        //            Wind = result.Wind,
        //            BipNo = result.BipNo,
        //            MSecond = (int?)result.MSecond,
        //            Position = result.Position,
        //            Distance = result.Distance,
        //            Data = result.Data,
        //            Time = result.Time ?? result.EventDate.TimeOfDay,
        //            Perfomance = result.Performance,
        //            PreviousRecord = result.PreviousRecord,
        //            CertificateNo = result.CertificateNo,
        //            HeatsNo = result.HeatsNo,
        //            Trials = result.Trials,
        //            //EventDate = result.EventDate
        //        };

        //    // 2. Participants WITHOUT results
        //    var participantsQuery =
        //        from participant in db.ParticipantTable
        //        join competition in db.CompetitionTable
        //            on participant.CompetitionID equals competition.CompetitionID into competitionGroup
        //        from competition in competitionGroup.DefaultIfEmpty()
        //        join pgame in db.ParticipantGamesLineItemTable
        //            on participant.ParticipantID equals pgame.ParticipantID into pgameGroup
        //        from pgame in pgameGroup.DefaultIfEmpty()
        //        join game in db.GameTable
        //            on pgame.GameID equals game.GameID into gameGroup
        //        from game in gameGroup.DefaultIfEmpty()
        //        join ageGroup in db.AgeGroupTable
        //            on participant.GroupID equals ageGroup.AgeGroupID into ageGroupGroup
        //        from ageGroup in ageGroupGroup.DefaultIfEmpty()
        //        where !db.ResultsTable.Any(r => r.ParticipantID == participant.ParticipantID)
        //        select new ResultEntryGridView
        //        {
        //            ResultID = 0, // means not yet in ResultsTable
        //            CompetitionID = participant.CompetitionID ?? 0,
        //            CompetitionName = competition != null ? competition.CompetitionName : "N/A",
        //            GameID = pgame != null ? pgame.GameID : (short)0,
        //            GameName = game != null ? game.GameName : "N/A",
        //            AgeGroupID = participant.GroupID ?? 0,
        //            AgeGroupName = ageGroup != null ? ageGroup.AgeGroupName : "N/A",
        //            Gender = participant.Gender ?? "Unknown",
        //            ParticipantID = participant.ParticipantID,
        //            ParticipantCode = participant.ParticipantCode,
        //            ParticipantName = participant.ParticipantName,
        //            FatherName = participant.FatherName,
        //            //EventDate = string.IsNullOrEmpty(competition.EventDate)
        //            //? (DateTime?)null
        //            //: Convert.ToDateTime(competition.EventDate)
        //            Time = null
        //        };

        //    // 3. Merge results + participants
        //    var results = await resultsQuery.ToListAsync();
        //    var participants = await participantsQuery.ToListAsync();

        //    var combined = results
        //         .Concat(participants)
        //         .GroupBy(r => r.ParticipantID) 
        //         .Select(g => g.First())
        //         .OrderBy(r => r.ParticipantName)
        //         .ToList();

        //    Console.WriteLine($"GetAllResultsWithDisplayAsync: Found {results.Count} results + {participants.Count} pending participants = {combined.Count} total.");
        //    return combined;
        //}

        public static async Task<List<ResultEntryGridView>> GetAllResultsWithDisplayAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            // 1️⃣ Participants WITH results (take the latest or first result per participant)
            var resultsQuery =
                from result in db.ResultsTable
                join participant in db.ParticipantTable
                    on result.ParticipantID equals participant.ParticipantID
                join competition in db.CompetitionTable
                    on result.CompatitionID equals competition.CompetitionID into competitionGroup
                from competition in competitionGroup.DefaultIfEmpty()
                join game in db.GameTable
                    on result.GameID equals game.GameID into gameGroup
                from game in gameGroup.DefaultIfEmpty()
                join ageGroup in db.AgeGroupTable
                    on result.AgeGroupID equals ageGroup.AgeGroupID into ageGroupGroup
                from ageGroup in ageGroupGroup.DefaultIfEmpty()
                    //group new { result, participant, competition, game, ageGroup } by result.ParticipantID into g
                group new { result, participant, competition, game, ageGroup } by new { result.ParticipantID, result.GameID } into g
                select new ResultEntryGridView
                {
                    ResultID = g.First().result.ResultID,
                    CompetitionID = (short)g.First().result.CompatitionID,
                    CompetitionName = g.First().competition != null ? g.First().competition.CompetitionName : "N/A",
                    GameID = (short)g.First().result.GameID,
                    GameName = g.First().game != null ? g.First().game.GameName : "N/A",
                    AgeGroupID = (short)g.First().result.AgeGroupID,
                    AgeGroupName = g.First().ageGroup != null ? g.First().ageGroup.AgeGroupName : "N/A",
                    Gender = g.First().result.Gender,
                    ParticipantID = (int)g.First().result.ParticipantID,
                    ParticipantCode = g.First().participant.ParticipantCode,
                    ParticipantName = g.First().participant.ParticipantName,
                    FatherName = g.First().participant.FatherName,
                    Wind = g.First().result.Wind,
                    BipNo = g.First().result.BipNo,
                    MSecond = (int?)g.First().result.MSecond,
                    Position = g.First().result.Position,
                    Distance = g.First().result.Distance,
                    Data = g.First().result.Data,
                    Time = g.First().result.Time ?? g.First().result.EventDate.TimeOfDay,
                    Perfomance = g.First().result.Performance,
                    PreviousRecord = g.First().result.PreviousRecord,
                    CertificateNo = g.First().result.CertificateNo,
                    HeatsNo = g.First().result.HeatsNo,
                    Trials = g.First().result.Trials,
                };
            var results = await resultsQuery.ToListAsync();
            // 2️⃣ Participants WITHOUT results
            var participantsQuery =
                from participant in db.ParticipantTable
                join competition in db.CompetitionTable
                    on participant.CompetitionID equals competition.CompetitionID into competitionGroup
                from competition in competitionGroup.DefaultIfEmpty()
                join pgame in db.ParticipantGamesLineItemTable
                    on participant.ParticipantID equals pgame.ParticipantID into pgameGroup
                from pgame in pgameGroup.DefaultIfEmpty()
                join game in db.GameTable
                    on pgame.GameID equals game.GameID into gameGroup
                from game in gameGroup.DefaultIfEmpty()
                join ageGroup in db.AgeGroupTable
                    on participant.GroupID equals ageGroup.AgeGroupID into ageGroupGroup
                from ageGroup in ageGroupGroup.DefaultIfEmpty()
                where !db.ResultsTable.Any(r =>
                       r.ParticipantID == participant.ParticipantID &&
                       r.GameID == pgame.GameID)
                group new { participant, pgame, game, competition, ageGroup } by new { participant.ParticipantID, pgame.GameID } into g
                //group new { participant, competition, pgame, game, ageGroup } by participant.ParticipantID into g
                select new ResultEntryGridView
                {
                    ResultID = 0,
                    CompetitionID = g.First().participant.CompetitionID ?? 0,
                    CompetitionName = g.First().competition != null ? g.First().competition.CompetitionName : "N/A",
                    GameID = g.First().pgame != null ? g.First().pgame.GameID : (short)0,
                    GameName = g.First().game != null ? g.First().game.GameName : "N/A",
                    AgeGroupID = g.First().participant.GroupID ?? 0,
                    AgeGroupName = g.First().ageGroup != null ? g.First().ageGroup.AgeGroupName : "N/A",
                    Gender = g.First().participant.Gender ?? "Unknown",
                    ParticipantID = g.First().participant.ParticipantID,
                    ParticipantCode = g.First().participant.ParticipantCode,
                    ParticipantName = g.First().participant.ParticipantName,
                    FatherName = g.First().participant.FatherName,
                    Time = null
                };

            // 3️⃣ Combine and ensure unique ParticipantID
            //var results = await resultsQuery.ToListAsync();
            var participants = await participantsQuery.ToListAsync();

            //var combined = results
            //    .Concat(participants)
            //    .GroupBy(r => r.ParticipantID)
            //    .Select(g => g.First())
            //    .OrderBy(r => r.ParticipantName)
            //    .ToList();
            var combined = results
           .Concat(participants)
           .OrderBy(x => x.ParticipantName)
           .ThenBy(x => x.GameName)
           .ToList();

            Console.WriteLine($"✅ GetAllResultsWithDisplayAsync: {results.Count} results + {participants.Count} participants → {combined.Count} unique total.");

            return combined;
        }


        public static async Task<List<GameTable>> GetAllGamesWithDisplayAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var games = await (
                from game in db.GameTable
                join status in db.StatusTable
                    on game.StatusID equals status.StatusID into statusJoin
                from status in statusJoin.DefaultIfEmpty()

                select new GameTable
                {
                    GameID = game.GameID,
                    GameCode = game.GameCode,
                    GameName = game.GameName,
                    ResultType = game.ResultType,
                    GameResultCardType = game.GameResultCardType,
                    IsRelay = game.IsRelay,
                    IsManualPosition = game.IsManualPosition,
                    Status = status, // assumes StatusTable has StatusName
                    CreatedDateTime = game.CreatedDateTime
                }).ToListAsync();

            return games;
        }

        public static async Task<List<HeatsReportGridView>> GetHeatsReportAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var filteredResults = await (
                from result in db.ResultsTable
                join participant in db.ParticipantTable
                    on result.ParticipantID equals participant.ParticipantID
                join competition in db.CompetitionTable
                    on result.CompatitionID equals competition.CompetitionID
                join game in db.GameTable
                    on result.GameID equals game.GameID
                join ageGroup in db.AgeGroupTable
                    on result.AgeGroupID equals ageGroup.AgeGroupID
                //where (result.EventDate >= eventDate)  
                //    && (string.IsNullOrEmpty(competitionCode) || competition.CompetitionCode.Contains(competitionCode))  
                //    && (string.IsNullOrEmpty(participantName) || participant.ParticipantName.Contains(participantName))
                select new HeatsReportGridView
                {
                    ResultID = result.ResultID,
                    ParticipantCode = participant.ParticipantCode,
                    ParticipantName = participant.ParticipantName,
                    FatherName = participant.FatherName,
                    Wind = result.Wind,
                    MSecond = (int?)result.MSecond,
                    BipNo = result.BipNo,
                    CertificateNo = result.CertificateNo,
                    Trials = result.Trials,
                    HeatsNo = result.HeatsNo
                }).ToListAsync();

            return filteredResults;
        }
        public static async Task<List<SportsSettingsTable>> GetAllSportsSettingsWithDisplayAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var sportsSettings = await (
                from setting in db.SportsSettingsTable

                join status in db.StatusTable
                    on setting.StatusID equals status.StatusID into statusJoin
                from status in statusJoin.DefaultIfEmpty()

                select new SportsSettingsTable
                {
                    SportsSettingsID = setting.SportsSettingsID,
                    SettingName = setting.SettingName,
                    Value = setting.Value,
                    StatusID = setting.StatusID,
                    CreatedBy = setting.CreatedBy,
                    CreatedDateTime = setting.CreatedDateTime,
                    LastModifiedBy = setting.LastModifiedBy,
                    LastModifiedDateTime = setting.LastModifiedDateTime
                }).ToListAsync();

            return sportsSettings;
        }
        public static async Task<List<CityTable>> GetAllCitiesWithDisplayAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var cities = await (
                from city in db.CityTable

                join status in db.StatusTable
                    on city.StatusID equals status.StatusID into statusJoin
                from status in statusJoin.DefaultIfEmpty()

                select new CityTable
                {
                    CityID = city.CityID,
                    CityName = city.CityName,
                    CityShortName = city.CityShortName,
                    StatusID = city.StatusID,
                    CreatedBy = city.CreatedBy,
                    CreatedDateTime = city.CreatedDateTime,
                    LastModifiedBy = city.LastModifiedBy,
                    LastModifiedDateTime = city.LastModifiedDateTime,
                    Status = status
                }).ToListAsync();

            return cities;
        }
        public static async Task<List<StateTable>> GetAllStatesWithDisplayAsync()
        {
            using var db = SportsAppV2Context.CreateNewContext();

            var states = await (
                from state in db.StateTable

                join status in db.StatusTable
                    on state.StatusID equals status.StatusID into statusJoin
                from status in statusJoin.DefaultIfEmpty()

                select new StateTable
                {
                    StateID = state.StateID,
                    StateName = state.StateName,
                    StateShortName = state.StateShortName,
                    MaxParticipants = state.MaxParticipants,
                    StatusID = state.StatusID,
                    CreatedBy = state.CreatedBy,
                    CreatedDateTime = state.CreatedDateTime,
                    LastModifiedBy = state.LastModifiedBy,
                    LastModifiedDateTime = state.LastModifiedDateTime,
                    Status = status
                }).ToListAsync();

            return states;
        }
        public static async Task<int> RegerateBIPNo(short? optionType, short? compatitionID)
        {
            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("GetRegenerateBIPNo", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@OptionType", optionType ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CompatitionID", compatitionID ?? (object)DBNull.Value);

                var result = await command.ExecuteNonQueryAsync();
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"BIP No regeneration failed: {ex}");
                throw new Exception("Error while regenerating BIP No", ex);
            }
        }


        //public static async Task<int> RegerateBIPNo(short? optionType, short? compatitionID)
        //{
        //    using var db = SportsAppV2Context.CreateNewContext();

        //    var optionTypeParam = new SqlParameter("@OptionType", optionType ?? (object)DBNull.Value);
        //    var compatitionIDParam = new SqlParameter("@CompatitionID", compatitionID ?? (object)DBNull.Value);

        //    int result = await db.Database.ExecuteSqlRawAsync(
        //        "EXEC GetRegenerateBIPNo @OptionType, @CompatitionID",
        //        optionTypeParam, compatitionIDParam);

        //    return result;
        //}

        public static async Task<bool> ValidateParticipantCountAsync(
short competitionId,
IEnumerable<int> gameIds,
int ageGroupId,
string gender,
int cityId,
int stateId,
int maxCount,
int? participantId = null)
        {
            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                // Get game names for error reporting
                var gameNames = await db.GameTable
                    .Where(g => gameIds.Contains(g.GameID))
                    .ToDictionaryAsync(g => g.GameID, g => g.GameName);

                foreach (var gameId in gameIds)
                {
                    using var command = new SqlCommand("GetValidateParticipantCount", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CompatitionID", competitionId);
                    command.Parameters.AddWithValue("@GameID", gameId);
                    command.Parameters.AddWithValue("@AgeGroupID", ageGroupId);
                    command.Parameters.AddWithValue("@Gender", gender);
                    command.Parameters.AddWithValue("@CityID", cityId); // Assuming City is now ID-based
                    command.Parameters.AddWithValue("@StateID", stateId); // Assuming State is now ID-based
                    command.Parameters.AddWithValue("@MaxCount", maxCount);

                    if (participantId.HasValue)
                        command.Parameters.AddWithValue("@ParticipantID", participantId.Value);

                    var result = await command.ExecuteScalarAsync();
                    if (result?.ToString() == "0")
                    {
                        string gameName = gameNames.TryGetValue((short)gameId, out var name) ? name : $"Game ID {gameId}";
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Validation error: {ex}");
                throw new Exception("Error validating participant count", ex);
            }
        }

        public static async Task<DataTable> GetGroupDetailsAsync(DateTime dob)
        {
            // smalldatetime valid range constants
            var minDate = new DateTime(1900, 1, 1);
            var maxDate = new DateTime(2079, 6, 6);

            if (dob < minDate || dob > maxDate)
                throw new ArgumentOutOfRangeException(nameof(dob), $"Date must be between {minDate:d} and {maxDate:d} to fit SQL smalldatetime.");

            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("GetGroupDetails", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@DOB", dob.Date);

                DataTable resultTable = new DataTable();
                using (var dataAdapter = new SqlDataAdapter(command))
                {
                    await Task.Run(() => dataAdapter.Fill(resultTable));
                }

                return resultTable;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching group details", ex);
            }
        }
        public static async Task SaveLNoAsync(int ln, int groupID, string genderColumn)
        {
            if (ln <= 0)
            {
                throw new ArgumentException("Last used number must be greater than zero.", nameof(ln));
            }

            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                string columnName = genderColumn switch
                {
                    "LastUsedNoM" => "LastUsedNoM",
                    "LastUsedNoF" => "LastUsedNoF",
                    "LastUsedNoC" => "LastUsedNoC",
                    _ => throw new ArgumentException("Invalid gender column specified.", nameof(genderColumn))
                };

                using var command = new SqlCommand(
                    $"UPDATE AgeGroupTable SET {columnName} = @LastUsedNo WHERE AgeGroupID = @AgeGroupID",
                    connection)
                {
                    CommandType = CommandType.Text
                };

                command.Parameters.AddWithValue("@LastUsedNo", ln);
                command.Parameters.AddWithValue("@AgeGroupID", groupID);

                int rowsAffected = await command.ExecuteNonQueryAsync();
                if (rowsAffected == 0)
                {
                    throw new Exception($"No age group found with AgeGroupID {groupID}.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating last used number for column {genderColumn}: {ex.Message}", ex);
            }
        }
        //public static async Task SaveLNoAsync(int ln, int groupID, string gender,string genderColumn)
        //{
        //    if (ln > 0)
        //    {
        //        try
        //        {
        //            using var db = SportsAppV2Context.CreateNewContext();
        //            var connection = (SqlConnection)db.Database.GetDbConnection();
        //            await connection.OpenAsync();

        //            using var command = new SqlCommand($"UPDATE AgeGroupTable SET {genderColumn} = @LastUsedNo WHERE AgeGroupID = @AgeGroupID", connection)
        //            {
        //                CommandType = CommandType.Text
        //            };

        //            command.Parameters.AddWithValue("@LastUsedNo", ln);
        //            command.Parameters.AddWithValue("@AgeGroupID", groupID);

        //            await command.ExecuteNonQueryAsync();
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception("Error updating last used number", ex);
        //        }
        //    }
        //}
        public static async Task<DataTable> CalculatePositionsAsync(
     int competitionTypeId, int gameId, int ageGroupId, string gender)

        {
            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("CalculatePosition", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@CompatitionID", competitionTypeId);
                command.Parameters.AddWithValue("@GameID", gameId);
                command.Parameters.AddWithValue("@AgeGroupID", ageGroupId);
                command.Parameters.AddWithValue("@Gender", gender);

                DataTable resultTable = new DataTable();
                using (var adapter = new SqlDataAdapter(command))
                {
                    await Task.Run(() => adapter.Fill(resultTable));
                }

                return resultTable;
            }
            catch (Exception ex)
            {
                throw new Exception("Error calculating positions", ex);
            }
        }
        public static async Task<DataTable> GetParticipantsByFiltersAsync(int competitionID, int gameID, int ageGroupID, string gender)
        {
            using var db = SportsAppV2Context.CreateNewContext();
            var connection = (SqlConnection)db.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand("GetParticipantList", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@CompatitionID", competitionID);
            command.Parameters.AddWithValue("@GameID", gameID);
            command.Parameters.AddWithValue("@AgeGroupID", ageGroupID);
            command.Parameters.AddWithValue("@Gender", gender);

            DataTable table = new DataTable();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            table.Load(reader);
            await connection.CloseAsync();
            return table;
        }
        //public static async Task<bool> IsStateLevelEventAsync(short competitionTypeId)
        //{
        //    using var db = SportsAppV2Context.CreateNewContext();

        //    var result = await db.Database.ExecuteSqlInterpolatedAsync(
        //        $"SELECT dbo.fnIsStateLevelEvent({competitionTypeId})");

        //    return result == 1;
        //}
        public static async Task<bool> IsStateLevelEventAsync(short competitionId)
        {
            try
            {
                using var db = SportsAppV2Context.CreateNewContext();
                var connection = (SqlConnection)db.Database.GetDbConnection();
                await connection.OpenAsync();

                using var command = new SqlCommand("SELECT dbo.fnIsStateLevelEvent(@CompetitionID)", connection);
                command.Parameters.AddWithValue("@CompetitionID", competitionId);

                var result = await command.ExecuteScalarAsync();
                return result != null && Convert.ToBoolean(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking if competition is state-level: {ex}");
                throw new Exception("Failed to check state-level competition", ex);
            }
        }
        public static async Task<string> GetParticipantEventNamesAsync(int participantId)
        {
            using var db = SportsAppV2Context.CreateNewContext();
            var connection = (SqlConnection)db.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand("SELECT dbo.fnGetParticipantEvents(@ParticipantID)", connection);
            command.Parameters.AddWithValue("@ParticipantID", participantId);

            var result = await command.ExecuteScalarAsync();
            return result?.ToString() ?? "-";
        }
        public static async Task<string> GetParticipantPositionAsync(int participantId, int competitionId, int gameId, int ageGroupId, string gender)
        {
            var resultTable = await CalculatePositionsAsync(competitionId, gameId, ageGroupId, gender);
            if (resultTable.Rows.Count > 0)
            {
                var row = resultTable.AsEnumerable()
                    .FirstOrDefault(r => Convert.ToInt32(r["ParticipantID"]) == participantId);

                if (row != null)
                    return row["Position"]?.ToString() ?? "-";
            }
            return "-";
        }


    }

}

