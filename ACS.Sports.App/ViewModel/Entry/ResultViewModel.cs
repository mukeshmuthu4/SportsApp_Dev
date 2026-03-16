using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.App.Pages.ReportView;
using ACS.Sports.App.ViewModel.ReportView;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Model;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Maui.Controls.DataGrid;
using Telerik.SvgIcons;
using static ACS.Sports.App.Controls.ACSDataGrid;
using File = System.IO.File;

namespace ACS.Sports.App.ViewModel.Entry
{
    public partial class ResultViewModel : BaseViewModel
    {
        public ResultViewModel()
        {
            EventDate = DateTime.Now;
            CommitEditCommand = new RelayCommand<DataGridCellInfo>(OnCommitEdit);
            PropertyChanged += OnPropertyChangedHandler;
        }

        #region Properties

        [ObservableProperty]
        private bool _isPositionEditable = true;

        [ObservableProperty]
        private CompetitionIDData _selectedCompetitionID;

        [ObservableProperty]
        private EntryGameIDData _selectedGameID;

        [ObservableProperty]
        private EntryAgeGroupIDData _selectedAgeGroupID;

        [ObservableProperty]
        private DynamicData _selectedGender;

        [ObservableProperty]
        private bool _showTime;

        [ObservableProperty]
        private bool _showPosition;

        [ObservableProperty]
        private bool _showData;

        [ObservableProperty]
        private bool _showBipNo;

        [ObservableProperty]
        private bool _showMsec;

        [ObservableProperty]
        private string _dataColumnTitle = "Data";

        [ObservableProperty]
        private bool _isDataColumnNarrow;

        [ObservableProperty]
        private DateTime? _eventDate;

        [ObservableProperty]
        private DateTime? selectedEventDate;

        [ObservableProperty]
        private string _mREntry;

        [ObservableProperty]
        private string _nREntry;

        [ObservableProperty]
        private string _eventNo;

        [ObservableProperty]
        private byte _position;

        [ObservableProperty]
        private string _data;

        [ObservableProperty]
        private decimal? _mSecond;

        [ObservableProperty]
        private string _wind;

        [ObservableProperty]
        private string _bipNo;

        [ObservableProperty]
        private string _previousRecord;

        [ObservableProperty]
        private string _certificateNo;

        [ObservableProperty]
        private EntryParticipantIDData _selectedParticipantID;

        [ObservableProperty]
        private int _resultID;

        [ObservableProperty]
        private string _selectedHeats;

        [ObservableProperty]
        public string distance;

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();
        public ObservableCollection<EntryParticipantIDData> ParticipantID { get; set; } = new ObservableCollection<EntryParticipantIDData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<ResultEntryGridView> FilteredResults { get; set; } = new ObservableCollection<ResultEntryGridView>();
        private List<ResultEntryGridView> allResults = new List<ResultEntryGridView>();
        public IRelayCommand CommitEditCommand { get; }
        #endregion

        #region Commands
        [RelayCommand]
        public async Task NewAsync()
        {
            try
            {
                await LoadDataAsync();
                var latest = await ComboBoxHelper.GetLatestResultEntryAsync();
                if (latest != null)
                {
                    SelectedCompetitionID = competitionID.FirstOrDefault(x => x.CompetitionTypeID == latest.CompetitionID);
                    SelectedGameID = GameID.FirstOrDefault(x => x.GameID == latest.GameID);
                    SelectedAgeGroupID = AgeGroupID.FirstOrDefault(x => x.AgeGroupID == latest.AgeGroupID);
                    SelectedGender = GenderList.FirstOrDefault(x => x.Value == latest.Gender);
                    EventDate = latest.EventDate ?? DateTime.Now;
                }
                else
                {
                    ClearFields();
                    if (competitionID.Any()) SelectedCompetitionID = competitionID.First();
                    if (GameID.Any()) SelectedGameID = GameID.First();
                    if (AgeGroupID.Any()) SelectedAgeGroupID = AgeGroupID.First();
                    if (GenderList.Any()) SelectedGender = GenderList.First();
                }
                //await LoadParticipantsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"NewAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        [RelayCommand]
        public async Task ValidationAsync()
        {
            try
            {
                var result = await SaveAsync();
                if (result)
                {
                    //if (SelectedCompetitionID != null && SelectedGameID != null && SelectedAgeGroupID != null && SelectedGender != null)
                    //{
                        var reportPageViewModel = new ReportPageViewModel
                        {
                            SelectedCompetitionTypeID = (short?)SelectedCompetitionID?.CompetitionTypeID ?? -1,
                            SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                            SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                            Gender = SelectedGender?.Value ?? "A",
                            ResultType = "2",
                            ReportName = "Certificate",
                        };

                        var reportPage = new ReportPage(reportPageViewModel);
                        reportPage.BindingContext = reportPageViewModel;
                        await Shell.Current.Navigation.PushAsync(reportPage);
                   
                    await UIHelper.ShowMessage("Saved Successfully");
                    await LoadResultsAsync();
                    ClearFields();
                }
                else
            {
                await UIHelper.ShowErrorMessage("Failed to save the result");
            }
        }
            catch (Exception ex)
            {
                Console.WriteLine($"ValidationAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        [RelayCommand]
        public async Task PrintResultsAsync()
        {
            try
            {
                var results = await ResultHelper.GetAllResultsWithDisplayAsync();
                var filePathCsv = Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "ResultsList.csv");
                var sb = new StringBuilder();
                sb.AppendLine("ParticipantID,ParticipantCode,ParticipantName,FatherName,Wind,Data,Time,MSecond,BipNo,PreviousRecord,CertificateNo");

                foreach (var result in results)
                {
                    sb.AppendLine($"{result.ParticipantID},{result.ParticipantCode},{result.ParticipantName},{result.FatherName},{result.Wind},{result.Data},{result.Time},{result.MSecond},{result.BipNo},{result.PreviousRecord},{result.CertificateNo}");
                }

                await File.WriteAllTextAsync(filePathCsv, sb.ToString());
                await Launcher.Default.OpenAsync(new OpenFileRequest("Results List (CSV)", new FileResult(filePathCsv)));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PrintResultsAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        [RelayCommand]
        public void ClearResultModel()
        {
           // ClearFields();
            SelectedCompetitionID = null;
            SelectedGameID= null;
            SelectedAgeGroupID = null;
            SelectedGender= null;
            MREntry = null;
            NREntry= null;
            EventDate = DateTime.Now;
            //ApplyFilters();
        }
        #endregion

        #region Data Loading
        public async Task LoadDataAsync()
        {
            try
            {
                await Task.WhenAll(
                    LoadCompetitionID(),
                    LoadGameID(),
                    LoadAgeGroupID(),
                    LoadGenderID(),
                    //LoadParticipantID(),
                    LoadResultsAsync()
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadDataAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadCompetitionID()
        {
            try
            {
                competitionID.Clear();
                var result = await ComboBoxHelper.GetAllCompetitionID();
                Console.WriteLine($"Loaded {result.Count} competitions.");
                foreach (var item in result)
                    competitionID.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadCompetitionID error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadGameID()
        {
            try
            {
                GameID.Clear();
                var result = await ComboBoxHelper.GetAllGameID();
                Console.WriteLine($"Loaded {result.Count} games.");
                foreach (var item in result)
                {
                    GameID.Add(new EntryGameIDData
                    {
                        GameID = item.GameID,
                        GameName = item.GameName,
                        ResultType = item.ResultType,
                        IsManualPosition = item.IsManualPosition // Ensure this is populated
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadGameID error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadAgeGroupID()
        {
            try
            {
                AgeGroupID.Clear();
                var result = await ComboBoxHelper.GetAllAgeGroupID();
                Console.WriteLine($"Loaded {result.Count} age groups.");
                foreach (var item in result)
                    AgeGroupID.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadAgeGroupID error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadGenderID()
        {
            try
            {
                GenderList.Clear();
                var result = await ComboBoxHelper.GetAllGender();
                Console.WriteLine($"Loaded {result.Count} genders.");
                foreach (var item in result)
                    GenderList.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadGenderID error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadParticipantID()
        {
            try
            {
                ParticipantID.Clear();
                var result = await ComboBoxHelper.GetAllParticipantID();
                Console.WriteLine($"Loaded {result.Count} participants.");
                foreach (var item in result)
                    ParticipantID.Add(item);
                if (result.Any() && SelectedParticipantID == null)
                {
                    SelectedParticipantID = result.First();
                    Console.WriteLine($"Set default participant: {SelectedParticipantID.ParticipantID}");
                }
                else
                {
                    Console.WriteLine("No participants loaded, SelectedParticipantID remains null.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadParticipantID error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        public async Task LoadResultsAsync()
        {
            try
            {
                allResults = await ResultHelper.GetAllResultsWithDisplayAsync() ?? new List<ResultEntryGridView>();
                Console.WriteLine($"Loaded {allResults.Count} results.");
                ApplyFilters();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadResultsAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }


        //public async Task LoadParticipantsAsync()
        //{
        //    try
        //    {
        //        ParticipantID.Clear();

        //        // Start with all participants
        //        var query = _db.ParticipantTable.AsQueryable();

        //        // Apply optional filters
        //        if (SelectedCompetitionID != null)
        //            query = query.Where(p => p.CompetitionID == SelectedCompetitionID.CompetitionTypeID);

        //        if (SelectedGender != null)
        //            query = query.Where(p => p.Gender == SelectedGender.Value);

        //        if (SelectedAgeGroupID != null)
        //            query = query.Where(p => p.GroupID == SelectedAgeGroupID.AgeGroupID);

        //        var participants = await query
        //            .OrderBy(p => p.ParticipantName)
        //            .ToListAsync();

        //        foreach (var participant in participants)
        //        {
        //            ParticipantID.Add(new EntryParticipantIDData
        //            {
        //                ParticipantID = participant.ParticipantID,
        //                ParticipantName = participant.ParticipantName
        //            });
        //        }

        //        Console.WriteLine($"Loaded {ParticipantID.Count} participants matching filters.");

        //        if (ParticipantID.Any() && SelectedParticipantID == null)
        //        {
        //            SelectedParticipantID = ParticipantID.First();
        //            Console.WriteLine($"Set default participant: {SelectedParticipantID.ParticipantID}");
        //        }

        //        ApplyFilters();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"LoadParticipantsAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //    }
        //}
        public async Task LoadParticipantsAsync()
        {
            try
            {
                ParticipantID.Clear();

                var query =
                    from p in _db.ParticipantTable
                    join pg in _db.ParticipantGamesLineItemTable
                        on p.ParticipantID equals pg.ParticipantID
                    where true
                    select new { p, pg };

                // Competition filter
                if (SelectedCompetitionID != null)
                    query = query.Where(x => x.p.CompetitionID == SelectedCompetitionID.CompetitionTypeID);

                // Gender filter
                if (SelectedGender != null)
                    query = query.Where(x => x.p.Gender == SelectedGender.Value);

                // AgeGroup filter
                if (SelectedAgeGroupID != null)
                    query = query.Where(x => x.p.GroupID == SelectedAgeGroupID.AgeGroupID);

                // ✅ IMPORTANT FIX — Game filter
                if (SelectedGameID != null)
                    query = query.Where(x => x.pg.GameID == SelectedGameID.GameID);

                var participants = await query
                    .Select(x => x.p)
                    .Distinct()
                    .OrderBy(p => p.ParticipantName)
                    .ToListAsync();

                foreach (var participant in participants)
                {
                    ParticipantID.Add(new EntryParticipantIDData
                    {
                        ParticipantID = participant.ParticipantID,
                        ParticipantName = participant.ParticipantName
                    });
                }

                Console.WriteLine($"Loaded {ParticipantID.Count} participants.");

                if (ParticipantID.Any())
                    SelectedParticipantID = ParticipantID.First();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadParticipantsAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }


        #endregion

        #region Filtering
        public void ApplyFilters()
        {
            try
            {
                // Start with all results (or empty if null)
                IEnumerable<ResultEntryGridView> filtered = allResults ?? Enumerable.Empty<ResultEntryGridView>();

                // Apply Competition filter
                if (SelectedCompetitionID?.CompetitionTypeID > 0)
                {
                    var compId = (short)SelectedCompetitionID.CompetitionTypeID;
                    filtered = filtered.Where(r => r != null && r.CompetitionID == compId);
                }

                // Apply Game filter
                if (SelectedGameID?.GameID > 0)
                {
                    var gameId = (short)SelectedGameID.GameID;
                    filtered = filtered.Where(r => r != null && r.GameID == gameId);
                }

                // Apply AgeGroup filter
                if (SelectedAgeGroupID?.AgeGroupID > 0)
                {
                    var ageId = (short)SelectedAgeGroupID.AgeGroupID;
                    filtered = filtered.Where(r => r != null && r.AgeGroupID == ageId);
                }

                // Apply Gender filter (case-insensitive + null-safe)
                if (!string.IsNullOrWhiteSpace(SelectedGender?.Value) &&
                    !SelectedGender.Value.Equals("all", StringComparison.OrdinalIgnoreCase))
                {
                    var gender = SelectedGender.Value;
                    filtered = filtered.Where(r => r != null &&
                                                   !string.IsNullOrWhiteSpace(r.Gender) &&
                                                   r.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase));
                }

                //if (SelectedEventDate != null && SelectedEventDate != DateTime.MinValue)
                //{
                //    var eventDate = SelectedEventDate.Value.Date;
                //    filtered = filtered.Where(r =>
                //        r != null &&
                //        r.EventDate.HasValue &&                 // check for null
                //        r.EventDate.Value.Date == eventDate);   // safe compare
                //}

                // Update UI grid safely on the main thread
                Device.BeginInvokeOnMainThread(() =>
                {
                    FilteredResults.Clear();
                    foreach (var item in filtered)
                        FilteredResults.Add(item);
                });

                Console.WriteLine($"ApplyFilters: {FilteredResults.Count} rows displayed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ApplyFilters Error: {ex.Message}");
            }
        }


        #endregion

        //#region Data Operations
        //private async Task<bool> SaveAsync()
        //{
        //    try
        //    {
        //        SelectedParticipantID = null;
        //        bool anyUpdates = false;
        //        bool anyNewInsert = false;

        //        // Snapshot of current database results for comparison
        //        var originalResults = await ResultHelper.GetAllResultsWithDisplayAsync() ?? new List<ResultEntryGridView>();

        //        foreach (var row in FilteredResults.Where(r => r != null))
        //        {
        //            if (row.ResultID > 0) // Existing record
        //            {
        //                var original = originalResults.FirstOrDefault(x => x.ResultID == row.ResultID);
        //                if (original != null)
        //                {
        //                    bool isEdited =
        //                        original.Position != row.Position ||
        //                       !string.Equals(original.Distance, row.Distance, StringComparison.OrdinalIgnoreCase) ||
        //                        original.MSecond != row.MSecond ||
        //                        original.Data != row.Data ||
        //                        original.Time != row.Time ||
        //                        original.BipNo != row.BipNo ||
        //                        original.Wind != row.Wind ||
        //                        original.Perfomance != row.Perfomance ||
        //                        original.PreviousRecord != row.PreviousRecord ||
        //                        original.CertificateNo != row.CertificateNo ||
        //                        original.HeatsNo != row.HeatsNo ||
        //                        original.Trials != row.Trials;

        //                    if (isEdited)
        //                    {
        //                        if (!ValidateResultRow(row))
        //                        {
        //                            await UIHelper.ShowErrorMessage("Invalid data in edited row. Please check your inputs.");
        //                            return false;
        //                        }

        //                        await UpdateExistingResultAsync(row);
        //                        anyUpdates = true;
        //                        Console.WriteLine($"Updated existing result with ResultID: {row.ResultID}");
        //                    }
        //                }
        //            }
        //            else // New record (ResultID = 0, comes from ParticipantTable)
        //            {
        //                if (!ValidateResultRow(row))
        //                {
        //                    await UIHelper.ShowErrorMessage("Invalid data in new row. Please check your inputs.");
        //                    return false;
        //                }

        //                var insertedResult = await InsertNewResultAsync(row.ParticipantID);
        //                if (insertedResult != null)
        //                {
        //                    anyNewInsert = true;

        //                    // Update row with new ResultID so grid is in sync
        //                    row.ResultID = insertedResult.ResultID;

        //                    Console.WriteLine($"Inserted new result for ParticipantID: {row.ParticipantID}");
        //                }
        //            }
        //        }

        //        if (anyUpdates || anyNewInsert)
        //        {
        //            await _db.SaveChangesAsync();
        //        }

        //        // Auto-position calculation if not manual
        //        if (SelectedCompetitionID != null &&
        //            SelectedGameID != null &&
        //            SelectedAgeGroupID != null &&
        //            SelectedGender != null &&
        //            !SelectedGameID.IsManualPosition)
        //        {
        //            await ResultHelper.CalculatePositionsAsync(
        //                SelectedCompetitionID.CompetitionTypeID,
        //                SelectedGameID.GameID,
        //                SelectedAgeGroupID.AgeGroupID,
        //                SelectedGender.Value
        //            );
        //        }

        //        await LoadResultsAsync();
        //        return anyUpdates || anyNewInsert;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"SaveAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return false;
        //    }
        //}

        //// Helper method to get eligible participants IDs
        //private async Task<List<int>> GetEligibleParticipantIDsAsync()
        //{
        //    if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
        //        return new List<int>();

        //    var eligibleParticipants = await _db.ParticipantTable
        //        .Where(p =>
        //            p.CompetitionID == SelectedCompetitionID.CompetitionTypeID &&
        //            p.GroupID == SelectedAgeGroupID.AgeGroupID &&
        //            p.Gender == SelectedGender.Value
        //        )
        //        .ToListAsync();

        //    var eligibleNotInResults = new List<int>();
        //    foreach (var p in eligibleParticipants)
        //    {
        //        var existsInResults = await _db.ResultsTable.AnyAsync(r =>
        //            r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
        //            r.GameID == SelectedGameID.GameID &&
        //            r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
        //            r.Gender == SelectedGender.Value &&
        //            r.ParticipantID == p.ParticipantID
        //        );

        //        if (!existsInResults)
        //            eligibleNotInResults.Add(p.ParticipantID);
        //    }

        //    return eligibleNotInResults;
        //}

        //// Modified InsertNewResultAsync to accept a participantID
        ////private async Task<ResultsTable> InsertNewResultAsync(int participantID)
        ////{
        ////    try
        ////    {
        ////        var participant = await _db.ParticipantTable.FirstOrDefaultAsync(p => p.ParticipantID == participantID);
        ////        if (participant == null)
        ////        {
        ////            Console.WriteLine($"InsertNewResultAsync failed: ParticipantID {participantID} not found.");
        ////            return null;
        ////        }
        ////        var participantGame = await _db.ParticipantGamesLineItemTable
        ////    .FirstOrDefaultAsync(pg => pg.ParticipantID == participantID);

        ////        if (participantGame == null)
        ////        {
        ////            Console.WriteLine($"InsertNewResultAsync failed: No game found for ParticipantID {participantID}.");
        ////            return null;
        ////        }
        ////        //if (!ValidateNewResult())
        ////        //{
        ////        //    await UIHelper.ShowErrorMessage("Invalid input data for new result. Please check your inputs.");
        ////        //    return null;
        ////        //}

        ////        var result = new ResultsTable
        ////        {
        ////            CompatitionID = (short)participant.CompetitionID,
        ////            GameID = (short)participantGame.GameID,
        ////            AgeGroupID = (short)participant.GroupID,
        ////            Gender = participant.Gender,
        ////            ParticipantID = participantID,
        ////            Position = this.Position,
        ////            Data = Data ?? string.Empty,
        ////            MSecond = MSecond ?? 0,
        ////            Distance = Distance?? "",
        ////            MR = MREntry ?? "",
        ////            NR = NREntry ?? "",
        ////            EventNo = EventNo ?? "",
        ////            BipNo = BipNo ?? "",
        ////            Wind = Wind ?? string.Empty,
        ////            EventDate = EventDate ?? DateTime.Today,
        ////            PreviousRecord = PreviousRecord ?? "",
        ////            CertificateNo = CertificateNo ?? "",
        ////            StatusID = 5,
        ////            CreatedBy = 1,
        ////            HeatsNo = SelectedHeats ?? string.Empty,
        ////            Trials = string.Empty
        ////        };


        ////        _db.ResultsTable.Add(result);
        ////        return result;
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        Console.WriteLine($"InsertNewResultAsync error: {ex.Message}");
        ////        await UIHelper.HandleException(ex);
        ////        return null;
        ////    }
        ////}
        //private async Task<ResultsTable?> InsertNewResultAsync(int participantID)
        //{
        //    try
        //    {
        //        // Fetch only the columns we need to avoid SqlNullValueException
        //        var participant = await _db.ParticipantTable
        //            .AsNoTracking()
        //            .Where(p => p.ParticipantID == participantID)
        //            .Select(p => new
        //            {
        //                p.ParticipantID,
        //                CompetitionID = p.CompetitionID ?? 0,
        //                GroupID = p.GroupID ?? 0,
        //                Gender = p.Gender ?? string.Empty
        //            })
        //            .FirstOrDefaultAsync();

        //        if (participant == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: ParticipantID {participantID} not found.");
        //            return null;
        //        }

        //        // Fetch only the columns we need from ParticipantGamesLineItemTable
        //        var participantGame = await _db.ParticipantGamesLineItemTable
        //            .AsNoTracking()
        //            .Where(pg => pg.ParticipantID == participantID)
        //            .Select(pg => new
        //            {
        //                pg.GameID
        //            })
        //            .FirstOrDefaultAsync();

        //        if (participantGame == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: No game found for ParticipantID {participantID}.");
        //            return null;
        //        }

        //        // Create new ResultsTable object
        //        var result = new ResultsTable
        //        {
        //            CompatitionID = (short)participant.CompetitionID,
        //            GameID = participantGame.GameID,
        //            AgeGroupID = (short)participant.GroupID,
        //            Gender = participant.Gender,
        //            Position = this.Position,
        //            ParticipantID = participant.ParticipantID,
        //            Data = Data ?? string.Empty,
        //            MSecond = MSecond ?? 0,
        //            Distance = Distance ?? string.Empty,
        //            MR = MREntry ?? string.Empty,
        //            NR = NREntry ?? string.Empty,
        //            EventNo = EventNo ?? string.Empty,
        //            BipNo = BipNo ?? string.Empty,
        //            Wind = Wind ?? string.Empty,
        //            EventDate = EventDate ?? DateTime.Today,
        //            PreviousRecord = PreviousRecord ?? string.Empty,
        //            CertificateNo = CertificateNo ?? string.Empty,
        //            StatusID = 5,
        //            CreatedBy = 1,
        //            HeatsNo = SelectedHeats ?? string.Empty,
        //            Trials = string.Empty
        //        };

        //        // Add to DbContext
        //        _db.ResultsTable.Add(result);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"InsertNewResultAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return null;
        //    }
        //}



        //private bool ValidateNewResult()
        //{
        //    if (MSecond < 0)
        //    {
        //        Console.WriteLine("Validation failed: MSecond cannot be negative.");
        //        return false;
        //    }
        //    if (SelectedGameID?.ResultType == "T" && string.IsNullOrEmpty(Data))
        //    {
        //        Console.WriteLine("Validation failed: Data (Hour) is required for time-based results.");
        //        return false;
        //    }
        //    if (Position < 0)
        //    {
        //        Console.WriteLine("Validation failed: Position cannot be negative.");
        //        return false;
        //    }
        //    return true;
        //}

        //private bool ValidateResultRow(ResultEntryGridView row)
        //{
        //    if (row == null)
        //    {
        //        Console.WriteLine("Validation failed: Row is null.");
        //        return false;
        //    }
        //    if (row.MSecond < 0)
        //    {
        //        Console.WriteLine("Validation failed: MSecond cannot be negative.");
        //        return false;
        //    }
        //    //if (SelectedGameID?.ResultType == "T" && string.IsNullOrEmpty(row.Data))
        //    //{
        //    //    Console.WriteLine("Validation failed: Data (Hour) is required for time-based results.");
        //    //    return false;
        //    //}
        //    return true;
        //}

        //public async Task UpdateExistingResultAsync(ResultEntryGridView row)
        //{
        //    try
        //    {
        //        if (row == null)
        //        {
        //            await UIHelper.ShowErrorMessage("Invalid row data.");
        //            Console.WriteLine("UpdateExistingResultAsync failed: Row is null.");
        //            return;
        //        }

        //        if (!ValidateResultRow(row))
        //        {
        //            await UIHelper.ShowErrorMessage("Invalid data in edited row. Please check your inputs.");
        //            return;
        //        }

        //        var mp = await _db.ResultsTable.FirstOrDefaultAsync(x => x.ResultID == row.ResultID);
        //        if (mp == null)
        //        {
        //            await UIHelper.ShowErrorMessage($"Result with ID {row.ResultID} not found.");
        //            Console.WriteLine($"UpdateExistingResultAsync failed: ResultID {row.ResultID} not found in ResultsTable.");
        //            return;
        //        }

        //        mp.MSecond = row.MSecond;
        //        mp.Position = row.Position;
        //        mp.Distance = row.Distance;
        //        mp.Data = row.Data ?? string.Empty;
        //        mp.Time = row.Time;
        //        mp.BipNo = row.BipNo;
        //        mp.Wind = row.Wind ?? string.Empty;
        //        mp.PreviousRecord = row.PreviousRecord;
        //        mp.HeatsNo = row.HeatsNo ?? string.Empty;
        //        mp.Trials = row.Trials ?? string.Empty;
        //        mp.CertificateNo = row.CertificateNo;
        //        mp.Performance = row.Perfomance;
        //        mp.StatusID = 5;
        //        mp.CreatedBy = 1;
        //        await _db.SaveChangesAsync();
        //        Console.WriteLine($"Updated result with ResultID: {row.ResultID}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"UpdateExistingResultAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //    }
        //}
        //private async Task CalculatePositionsAsync()
        //{
        //    try
        //    {
        //        if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
        //            return;

        //        var compatitionId = (short)SelectedCompetitionID.CompetitionTypeID;
        //        var gameId = (short)SelectedGameID.GameID;
        //        var ageGroupId = (short)SelectedAgeGroupID.AgeGroupID;
        //        var gender = SelectedGender.Value;

        //        await _db.Database.ExecuteSqlRawAsync(
        //            "EXEC [dbo].[CalculatePosition] @CompatitionID = {0}, @GameID = {1}, @AgeGroupID = {2}, @Gender = {3}",
        //            compatitionId, gameId, ageGroupId, gender);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"CalculatePositionsAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //    }
        //}
        //private async void OnCommitEdit(DataGridCellInfo cellInfo)
        //{
        //    if (cellInfo?.Item is ResultEntryGridView row)
        //    {
        //        try
        //        {
        //            await UpdateExistingResultAsync(row);
        //            await UIHelper.ShowMessage("Cell updated successfully.");
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"OnCommitEdit error: {ex.Message}");
        //            await UIHelper.HandleException(ex);
        //        }
        //    }
        //}
        //#endregion

        //#region Data Operations1

        //private async Task<bool> SaveAsync()
        //{
        //    try
        //    {
        //        SelectedParticipantID = null;
        //        bool anyUpdates = false;
        //        bool anyNewInsert = false;

        //        // Snapshot of current database results
        //        var originalResults = await ResultHelper.GetAllResultsWithDisplayAsync() ?? new List<ResultEntryGridView>();

        //        // Track unique ParticipantIDs to avoid duplicates in memory
        //        var processedParticipantIDs = new HashSet<int>();

        //        foreach (var row in FilteredResults.Where(r => r != null))
        //        {
        //            // Skip if duplicate participant already processed
        //            if (!processedParticipantIDs.Add(row.ParticipantID))
        //            {
        //                Console.WriteLine($"Skipping duplicate ParticipantID: {row.ParticipantID}");
        //                continue;
        //            }

        //            if (row.ResultID > 0) // Existing record
        //            {
        //                var original = originalResults.FirstOrDefault(x => x.ResultID == row.ResultID);
        //                if (original != null)
        //                {
        //                    bool isEdited =
        //                        original.Position != row.Position ||
        //                        !string.Equals(original.Distance, row.Distance, StringComparison.OrdinalIgnoreCase) ||
        //                        original.MSecond != row.MSecond ||
        //                        original.Data != row.Data ||
        //                        original.Time != row.Time ||
        //                        original.BipNo != row.BipNo ||
        //                        original.Wind != row.Wind ||
        //                        original.Perfomance != row.Perfomance ||
        //                        original.PreviousRecord != row.PreviousRecord ||
        //                        original.CertificateNo != row.CertificateNo ||
        //                        original.HeatsNo != row.HeatsNo ||
        //                        original.Trials != row.Trials;

        //                    if (isEdited)
        //                    {
        //                        if (!ValidateResultRow(row))
        //                        {
        //                            await UIHelper.ShowErrorMessage("Invalid data in edited row. Please check your inputs.");
        //                            return false;
        //                        }

        //                        await UpdateExistingResultAsync(row);
        //                        anyUpdates = true;
        //                        Console.WriteLine($"✅ Updated existing result (ResultID: {row.ResultID})");
        //                    }
        //                }
        //            }
        //            else // New record (ResultID = 0)
        //            {
        //                if (!ValidateResultRow(row))
        //                {
        //                    await UIHelper.ShowErrorMessage("Invalid data in new row. Please check your inputs.");
        //                    return false;
        //                }

        //                // Prevent inserting duplicate ParticipantID
        //                bool exists = await _db.ResultsTable.AnyAsync(r => r.ParticipantID == row.ParticipantID);
        //                if (exists)
        //                {
        //                    Console.WriteLine($"⚠️ Duplicate prevented: ParticipantID {row.ParticipantID} already exists in ResultsTable.");
        //                    continue;
        //                }

        //                var insertedResult = await InsertNewResultAsync(row.ParticipantID);
        //                if (insertedResult != null)
        //                {
        //                    anyNewInsert = true;
        //                    row.ResultID = insertedResult.ResultID;
        //                    Console.WriteLine($"✅ Inserted new result for ParticipantID: {row.ParticipantID}");
        //                }
        //            }
        //        }

        //        if (anyUpdates || anyNewInsert)
        //        {
        //            await _db.SaveChangesAsync();
        //        }

        //        // Auto-position calculation if not manual
        //        if (SelectedCompetitionID != null &&
        //            SelectedGameID != null &&
        //            SelectedAgeGroupID != null &&
        //            SelectedGender != null &&
        //            !SelectedGameID.IsManualPosition)
        //        {
        //            await ResultHelper.CalculatePositionsAsync(
        //                SelectedCompetitionID.CompetitionTypeID,
        //                SelectedGameID.GameID,
        //                SelectedAgeGroupID.AgeGroupID,
        //                SelectedGender.Value
        //            );
        //        }

        //        await LoadResultsAsync();
        //        return anyUpdates || anyNewInsert;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"❌ SaveAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return false;
        //    }
        //}

        //// ✅ Get Eligible Participants
        //private async Task<List<int>> GetEligibleParticipantIDsAsync()
        //{
        //    if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
        //        return new List<int>();

        //    var eligibleParticipants = await _db.ParticipantTable
        //        .Where(p =>
        //            p.CompetitionID == SelectedCompetitionID.CompetitionTypeID &&
        //            p.GroupID == SelectedAgeGroupID.AgeGroupID &&
        //            p.Gender == SelectedGender.Value
        //        )
        //        .ToListAsync();

        //    var eligibleNotInResults = new List<int>();
        //    foreach (var p in eligibleParticipants)
        //    {
        //        bool existsInResults = await _db.ResultsTable.AnyAsync(r =>
        //            r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
        //            r.GameID == SelectedGameID.GameID &&
        //            r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
        //            r.Gender == SelectedGender.Value &&
        //            r.ParticipantID == p.ParticipantID
        //        );

        //        if (!existsInResults)
        //            eligibleNotInResults.Add(p.ParticipantID);
        //    }

        //    return eligibleNotInResults;
        //}

        //// ✅ Insert New Result
        //private async Task<ResultsTable?> InsertNewResultAsync(int participantID)
        //{
        //    try
        //    {
        //        // Fetch minimal participant data
        //        var participant = await _db.ParticipantTable
        //            .AsNoTracking()
        //            .Where(p => p.ParticipantID == participantID)
        //            .Select(p => new
        //            {
        //                p.ParticipantID,
        //                CompetitionID = p.CompetitionID ?? 0,
        //                GroupID = p.GroupID ?? 0,
        //                Gender = p.Gender ?? string.Empty
        //            })
        //            .FirstOrDefaultAsync();

        //        if (participant == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: ParticipantID {participantID} not found.");
        //            return null;
        //        }

        //        // Fetch related game
        //        var participantGame = await _db.ParticipantGamesLineItemTable
        //            .AsNoTracking()
        //            .Where(pg => pg.ParticipantID == participantID)
        //            .Select(pg => new { pg.GameID })
        //            .FirstOrDefaultAsync();

        //        if (participantGame == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: No game found for ParticipantID {participantID}.");
        //            return null;
        //        }

        //        var result = new ResultsTable
        //        {
        //            CompatitionID = (short)participant.CompetitionID,
        //            GameID = (short)participantGame.GameID,
        //            AgeGroupID = (short)participant.GroupID,
        //            Gender = participant.Gender,
        //            ParticipantID = participant.ParticipantID,
        //            Position = this.Position,
        //            Data = Data ?? string.Empty,
        //            MSecond = MSecond ?? 0,
        //            Distance = Distance ?? string.Empty,
        //            MR = MREntry ?? string.Empty,
        //            NR = NREntry ?? string.Empty,
        //            EventNo = EventNo ?? string.Empty,
        //            BipNo = BipNo ?? string.Empty,
        //            Wind = Wind ?? string.Empty,
        //            EventDate = EventDate ?? DateTime.Today,
        //            PreviousRecord = PreviousRecord ?? string.Empty,
        //            CertificateNo = CertificateNo ?? string.Empty,
        //            StatusID = 5,
        //            CreatedBy = 1,
        //            HeatsNo = SelectedHeats ?? string.Empty,
        //            Trials = string.Empty
        //        };

        //        _db.ResultsTable.Add(result);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"InsertNewResultAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return null;
        //    }
        //}

        //// ✅ Validation Helpers
        //private bool ValidateNewResult()
        //{
        //    if (MSecond < 0)
        //    {
        //        Console.WriteLine("Validation failed: MSecond cannot be negative.");
        //        return false;
        //    }
        //    if (SelectedGameID?.ResultType == "T" && string.IsNullOrEmpty(Data))
        //    {
        //        Console.WriteLine("Validation failed: Data (Hour) is required for time-based results.");
        //        return false;
        //    }
        //    if (Position < 0)
        //    {
        //        Console.WriteLine("Validation failed: Position cannot be negative.");
        //        return false;
        //    }
        //    return true;
        //}

        //private bool ValidateResultRow(ResultEntryGridView row)
        //{
        //    if (row == null)
        //    {
        //        Console.WriteLine("Validation failed: Row is null.");
        //        return false;
        //    }
        //    if (row.MSecond < 0)
        //    {
        //        Console.WriteLine("Validation failed: MSecond cannot be negative.");
        //        return false;
        //    }
        //    return true;
        //}

        //// ✅ Update Existing Result
        //public async Task UpdateExistingResultAsync(ResultEntryGridView row)
        //{
        //    try
        //    {
        //        if (row == null)
        //        {
        //            await UIHelper.ShowErrorMessage("Invalid row data.");
        //            Console.WriteLine("UpdateExistingResultAsync failed: Row is null.");
        //            return;
        //        }

        //        if (!ValidateResultRow(row))
        //        {
        //            await UIHelper.ShowErrorMessage("Invalid data in edited row. Please check your inputs.");
        //            return;
        //        }

        //        var mp = await _db.ResultsTable.FirstOrDefaultAsync(x => x.ResultID == row.ResultID);
        //        if (mp == null)
        //        {
        //            await UIHelper.ShowErrorMessage($"Result with ID {row.ResultID} not found.");
        //            Console.WriteLine($"UpdateExistingResultAsync failed: ResultID {row.ResultID} not found.");
        //            return;
        //        }

        //        mp.MSecond = row.MSecond;
        //        mp.Position = row.Position;
        //        mp.Distance = row.Distance;
        //        mp.Data = row.Data ?? string.Empty;
        //        mp.Time = row.Time;
        //        mp.BipNo = row.BipNo;
        //        mp.Wind = row.Wind ?? string.Empty;
        //        mp.PreviousRecord = row.PreviousRecord;
        //        mp.HeatsNo = row.HeatsNo ?? string.Empty;
        //        mp.Trials = row.Trials ?? string.Empty;
        //        mp.CertificateNo = row.CertificateNo;
        //        mp.Performance = row.Perfomance;
        //        mp.StatusID = 5;
        //        mp.CreatedBy = 1;

        //        await _db.SaveChangesAsync();
        //        Console.WriteLine($"✅ Updated result (ResultID: {row.ResultID})");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"UpdateExistingResultAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //    }
        //}

        //// ✅ Recalculate Positions
        //private async Task CalculatePositionsAsync()
        //{
        //    try
        //    {
        //        if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
        //            return;

        //        var compatitionId = (short)SelectedCompetitionID.CompetitionTypeID;
        //        var gameId = (short)SelectedGameID.GameID;
        //        var ageGroupId = (short)SelectedAgeGroupID.AgeGroupID;
        //        var gender = SelectedGender.Value;

        //        await _db.Database.ExecuteSqlRawAsync(
        //            "EXEC [dbo].[CalculatePosition] @CompatitionID = {0}, @GameID = {1}, @AgeGroupID = {2}, @Gender = {3}",
        //            compatitionId, gameId, ageGroupId, gender);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"CalculatePositionsAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //    }
        //}

        //// ✅ Commit Edit from Grid
        //private async void OnCommitEdit(DataGridCellInfo cellInfo)
        //{
        //    if (cellInfo?.Item is ResultEntryGridView row)
        //    {
        //        try
        //        {
        //            await UpdateExistingResultAsync(row);
        //            await UIHelper.ShowMessage("Cell updated successfully.");
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"OnCommitEdit error: {ex.Message}");
        //            await UIHelper.HandleException(ex);
        //        }
        //    }
        //}

        //#endregion

        #region Data Operations
        //private async Task<bool> SaveAsync()
        //{
        //    try
        //    {
        //        if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
        //        {
        //            await UIHelper.ShowErrorMessage("Please select Competition, Game, Age Group, and Gender.");
        //            return false;
        //        }

        //        SelectedParticipantID = null;

        //        bool anyChanges = false;

        //        foreach (var gridRow in FilteredResults)
        //        {
        //            if (gridRow.ParticipantID == null) continue;

        //            // Check if this exact combination already exists in DB
        //            var existingResult = await _db.ResultsTable.FirstOrDefaultAsync(r =>
        //                r.ParticipantID == gridRow.ParticipantID &&
        //                r.GameID == SelectedGameID.GameID &&
        //                r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
        //                r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
        //                r.Gender == SelectedGender.Value
        //            );

        //            if (existingResult != null)
        //            {
        //                // Update existing if grid row changed
        //                if (IsRowEdited(gridRow, existingResult))
        //                {
        //                    await UpdateExistingResultAsync(gridRow, existingResult);
        //                    anyChanges = true;
        //                }

        //                // Skip insertion since this combination exists
        //                continue;
        //            }

        //            // Insert new result only if combination doesn't exist
        //            var insertedResult = await InsertNewResultAsync(gridRow.ParticipantID);
        //            if (insertedResult != null)
        //            {
        //                insertedResult.Position = gridRow.Position;
        //                insertedResult.Distance = gridRow.Distance ?? string.Empty;
        //                insertedResult.MSecond = gridRow.MSecond ?? 0;
        //                insertedResult.Data = gridRow.Data ?? string.Empty;
        //                insertedResult.Time = gridRow.Time;
        //                insertedResult.BipNo = gridRow.BipNo ?? string.Empty;
        //                insertedResult.Wind = gridRow.Wind ?? string.Empty;
        //                insertedResult.PreviousRecord = gridRow.PreviousRecord ?? string.Empty;
        //                insertedResult.CertificateNo = gridRow.CertificateNo ?? string.Empty;
        //                insertedResult.HeatsNo = gridRow.HeatsNo ?? string.Empty;
        //                insertedResult.Trials = gridRow.Trials ?? string.Empty;
        //                insertedResult.Performance = gridRow.Perfomance ?? string.Empty;

        //                gridRow.ResultID = insertedResult.ResultID;
        //                anyChanges = true;
        //            }
        //        }

        //        if (anyChanges)
        //            await _db.SaveChangesAsync();

        //        if (!SelectedGameID.IsManualPosition)
        //            await CalculatePositionsAsync();

        //        await LoadResultsAsync(); // refresh grid

        //        return anyChanges;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"SaveAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return false;
        //    }
        //}

        private async Task<bool> SaveAsync()
        {
            try
            {
                if (SelectedCompetitionID == null || SelectedGameID == null ||
                    SelectedAgeGroupID == null || SelectedGender == null)
                {
                    await UIHelper.ShowErrorMessage("Please select Competition, Game, Age Group, and Gender.");
                    return false;
                }

                bool anyChanges = false;

                // ✅ FIX 1: iterate copy
                foreach (var gridRow in FilteredResults.ToList())
                {
                    if (gridRow.ParticipantID == null)
                        continue;

                    // ✅ FIX 2: check local + DB
                    var existingResult = _db.ResultsTable.Local.FirstOrDefault(r =>
                            r.ParticipantID == gridRow.ParticipantID &&
                            r.GameID == SelectedGameID.GameID &&
                            r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
                            r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
                            r.Gender == SelectedGender.Value)
                        ?? await _db.ResultsTable.FirstOrDefaultAsync(r =>
                            r.ParticipantID == gridRow.ParticipantID &&
                            r.GameID == SelectedGameID.GameID &&
                            r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
                            r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
                            r.Gender == SelectedGender.Value);

                    if (existingResult != null)
                    {
                        if (IsRowEdited(gridRow, existingResult))
                        {
                            await UpdateExistingResultAsync(gridRow, existingResult);
                            anyChanges = true;
                        }
                        continue;
                    }

                    var insertedResult = await InsertNewResultAsync(gridRow.ParticipantID);
                    if (insertedResult != null)
                    {
                        insertedResult.Position = gridRow.Position;
                        insertedResult.Distance = gridRow.Distance ?? "";
                        insertedResult.MSecond = gridRow.MSecond ?? 0;
                        insertedResult.Data = gridRow.Data ?? "";
                        insertedResult.Time = gridRow.Time;
                        insertedResult.BipNo = gridRow.BipNo ?? "";
                        insertedResult.Wind = gridRow.Wind ?? "";
                        insertedResult.PreviousRecord = gridRow.PreviousRecord ?? "";
                        insertedResult.CertificateNo = gridRow.CertificateNo ?? "";
                        insertedResult.HeatsNo = gridRow.HeatsNo ?? "";
                        insertedResult.Trials = gridRow.Trials ?? "";
                        insertedResult.Performance = gridRow.Perfomance ?? "";

                        anyChanges = true;
                    }
                }

                if (anyChanges)
                    await _db.SaveChangesAsync();

                if (!SelectedGameID.IsManualPosition)
                    await CalculatePositionsAsync();

                // refresh AFTER loop finishes
                await LoadResultsAsync();

                return anyChanges;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
                return false;
            }
        }



        private async Task<List<int>> GetEligibleParticipantIDsAsync()
        {
            if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
                return new List<int>();

            var eligibleParticipants = await _db.ParticipantTable
                .Where(p =>
                    p.CompetitionID == SelectedCompetitionID.CompetitionTypeID &&
                    p.GroupID == SelectedAgeGroupID.AgeGroupID &&
                    p.Gender == SelectedGender.Value
                )
                .ToListAsync();

            var eligibleNotInResults = new List<int>();
            foreach (var p in eligibleParticipants)
            {
                var existsInResults = await _db.ResultsTable.AnyAsync(r =>
                    r.CompatitionID == SelectedCompetitionID.CompetitionTypeID &&
                    r.GameID == SelectedGameID.GameID &&
                    r.AgeGroupID == SelectedAgeGroupID.AgeGroupID &&
                    r.Gender == SelectedGender.Value &&
                    r.ParticipantID == p.ParticipantID
                );

                if (!existsInResults)
                    eligibleNotInResults.Add(p.ParticipantID);
            }

            return eligibleNotInResults;
        }
        private async Task<ResultsTable?> InsertNewResultAsync(int participantID)
        {
            try
            {
                if (SelectedCompetitionID == null ||
                    SelectedGameID == null ||
                    SelectedAgeGroupID == null ||
                    SelectedGender == null)
                {
                    Console.WriteLine("Insert failed: selections missing.");
                    return null;
                }

                var result = new ResultsTable
                {
                    // ✅ USE SELECTED VALUES
                    CompatitionID = (short)SelectedCompetitionID.CompetitionTypeID,
                    GameID = (short)SelectedGameID.GameID,
                    AgeGroupID = (short)SelectedAgeGroupID.AgeGroupID,
                    Gender = SelectedGender.Value,

                    ParticipantID = participantID,

                    Position = 0,
                    Data = string.Empty,
                    MSecond = 0,
                    Distance = string.Empty,
                    MR = string.Empty,
                    NR = string.Empty,
                    EventNo = string.Empty,
                    BipNo = string.Empty,
                    Wind = string.Empty,
                    EventDate = DateTime.Today,
                    PreviousRecord = string.Empty,
                    CertificateNo = string.Empty,
                    StatusID = 5,
                    CreatedBy = 1,
                    HeatsNo = string.Empty,
                    Trials = string.Empty
                };

                _db.ResultsTable.Add(result);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"InsertNewResultAsync error: {ex.Message}");
                return null;
            }
        }


        //private async Task<ResultsTable?> InsertNewResultAsync(int participantID)
        //{
        //    try
        //    {
        //        var participant = await _db.ParticipantTable
        //            .AsNoTracking()
        //            .Where(p => p.ParticipantID == participantID)
        //            .Select(p => new
        //            {
        //                p.ParticipantID,
        //                CompetitionID = p.CompetitionID ?? 0,
        //                GroupID = p.GroupID ?? 0,
        //                Gender = p.Gender ?? string.Empty
        //            })
        //            .FirstOrDefaultAsync();

        //        if (participant == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: ParticipantID {participantID} not found.");
        //            return null;
        //        }

        //        var participantGame = await _db.ParticipantGamesLineItemTable
        //            .AsNoTracking()
        //            .Where(pg => pg.ParticipantID == participantID)
        //            .Select(pg => new { pg.GameID })
        //            .FirstOrDefaultAsync();

        //        if (participantGame == null)
        //        {
        //            Console.WriteLine($"InsertNewResultAsync failed: No game found for ParticipantID {participantID}.");
        //            return null;
        //        }

        //        var result = new ResultsTable
        //        {
        //            CompatitionID = (short)participant.CompetitionID,
        //            GameID = participantGame.GameID,
        //            AgeGroupID = (short)participant.GroupID,
        //            Gender = participant.Gender,
        //            Position = this.Position,
        //            ParticipantID = participant.ParticipantID,
        //            Data = string.Empty,
        //            MSecond = 0,
        //            Distance = string.Empty,
        //            MR = string.Empty,
        //            NR = string.Empty,
        //            EventNo = string.Empty,
        //            BipNo = string.Empty,
        //            Wind = string.Empty,
        //            EventDate = DateTime.Today,
        //            PreviousRecord = string.Empty,
        //            CertificateNo = string.Empty,
        //            StatusID = 5,
        //            CreatedBy = 1,
        //            HeatsNo = string.Empty,
        //            Trials = string.Empty
        //        };

        //        _db.ResultsTable.Add(result);
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"InsertNewResultAsync error: {ex.Message}");
        //        await UIHelper.HandleException(ex);
        //        return null;
        //    }
        //}

        private bool ValidateNewResult()
        {
            if (MSecond < 0)
            {
                Console.WriteLine("Validation failed: MSecond cannot be negative.");
                return false;
            }
            if (SelectedGameID?.ResultType == "T" && string.IsNullOrEmpty(Data))
            {
                Console.WriteLine("Validation failed: Data (Hour) is required for time-based results.");
                return false;
            }
            if (Position < 0)
            {
                Console.WriteLine("Validation failed: Position cannot be negative.");
                return false;
            }
            return true;
        }

        private bool ValidateResultRow(ResultEntryGridView row)
        {
            if (row == null)
            {
                Console.WriteLine("Validation failed: Row is null.");
                return false;
            }
            if (row.MSecond < 0)
            {
                Console.WriteLine("Validation failed: MSecond cannot be negative.");
                return false;
            }
            return true;
        }

        // Checks if a grid row has changes compared to DB row
        private bool IsRowEdited(ResultEntryGridView gridRow, ResultsTable dbResult)
        {
            return dbResult.Position != gridRow.Position ||
                   dbResult.MSecond != gridRow.MSecond ||
                   !string.Equals(dbResult.Data, gridRow.Data, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.Distance, gridRow.Distance, StringComparison.OrdinalIgnoreCase) ||
                   dbResult.Time != gridRow.Time ||
                   !string.Equals(dbResult.BipNo, gridRow.BipNo, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.Wind, gridRow.Wind, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.PreviousRecord, gridRow.PreviousRecord, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.CertificateNo, gridRow.CertificateNo, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.HeatsNo, gridRow.HeatsNo, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.Trials, gridRow.Trials, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(dbResult.Performance, gridRow.Perfomance, StringComparison.OrdinalIgnoreCase);
        }

        // Updated UpdateExistingResultAsync to use existing DB row
        public async Task UpdateExistingResultAsync(ResultEntryGridView row, ResultsTable dbResult)
        {
            if (row == null || dbResult == null) return;

            if (!ValidateResultRow(row)) return;

            dbResult.MSecond = row.MSecond;
            dbResult.Position = row.Position;
            dbResult.Distance = row.Distance ?? string.Empty;
            dbResult.Data = row.Data ?? string.Empty;
            dbResult.Time = row.Time;
            dbResult.BipNo = row.BipNo ?? string.Empty;
            dbResult.Wind = row.Wind ?? string.Empty;
            dbResult.PreviousRecord = row.PreviousRecord ?? string.Empty;
            dbResult.HeatsNo = row.HeatsNo ?? string.Empty;
            dbResult.Trials = row.Trials ?? string.Empty;
            dbResult.CertificateNo = row.CertificateNo;
            dbResult.Performance = row.Perfomance ?? string.Empty;
            dbResult.StatusID = 5;
            dbResult.CreatedBy = 1;
        }

        private async Task CalculatePositionsAsync()
        {
            try
            {
                if (SelectedCompetitionID == null || SelectedGameID == null || SelectedAgeGroupID == null || SelectedGender == null)
                    return;

                var compatitionId = (short)SelectedCompetitionID.CompetitionTypeID;
                var gameId = (short)SelectedGameID.GameID;
                var ageGroupId = (short)SelectedAgeGroupID.AgeGroupID;
                var gender = SelectedGender.Value;

                await _db.Database.ExecuteSqlRawAsync(
                    "EXEC [dbo].[CalculatePosition] @CompatitionID = {0}, @GameID = {1}, @AgeGroupID = {2}, @Gender = {3}",
                    compatitionId, gameId, ageGroupId, gender);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CalculatePositionsAsync error: {ex.Message}");
                await UIHelper.HandleException(ex);
            }
        }

        private async void OnCommitEdit(DataGridCellInfo cellInfo)
        {
            if (cellInfo?.Item is ResultEntryGridView row)
            {
                try
                {
                    var dbResult = await _db.ResultsTable.FirstOrDefaultAsync(r => r.ResultID == row.ResultID);
                    if (dbResult != null)
                    {
                        await UpdateExistingResultAsync(row, dbResult);
                        //await _db.SaveChangesAsync();
                    }
                    await UIHelper.ShowMessage("Cell updated successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"OnCommitEdit error: {ex.Message}");
                    await UIHelper.HandleException(ex);
                }
            }
        }

        #endregion






        #region Column Visibility
        public void UpdateColumnLayout(string resultType)
        {
            try
            {
                if (string.IsNullOrEmpty(resultType))
                {
                    Console.WriteLine("UpdateColumnLayout: ResultType is null or empty, using default layout.");
                    resultType = "";
                }

                switch (resultType)
                {
                    case "D": // Distance
                        ShowTime = false;
                        ShowPosition = true; // Visible and editable in grid
                        IsPositionEditable = true;
                        ShowData = true;
                        //DataColumnTitle = "Distance";
                        ShowBipNo = false;
                        ShowMsec = false;
                        break;

                    case "T": // Time
                        ShowTime = true;
                        ShowPosition = false; // Hidden
                        IsPositionEditable = false;
                        ShowData = true;
                        //DataColumnTitle = "Hour";
                        ShowBipNo = true;
                        ShowMsec = true;
                        break;

                    case "P": // Points
                        ShowTime = false;
                        ShowPosition = false; // Hidden
                        ShowData = true;
                        DataColumnTitle = "Points";
                        ShowBipNo = true;
                        ShowMsec = false;
                        break;

                    default:
                        ShowTime = false;
                        ShowPosition = false; // Hidden
                        ShowData = true;
                        DataColumnTitle = "Data";
                        ShowBipNo = true;
                        ShowMsec = false;
                        break;
                }

                // Force grid refresh to update column visibility
                Device.BeginInvokeOnMainThread(() =>
                {
                    var temp = new ObservableCollection<ResultEntryGridView>(FilteredResults);
                    FilteredResults.Clear();
                    foreach (var item in temp)
                        FilteredResults.Add(item);
                });
                OnPropertyChanged(nameof(ShowData));
                OnPropertyChanged(nameof(ShowPosition));
                OnPropertyChanged(nameof(ShowTime));
                OnPropertyChanged(nameof(ShowMsec));
                OnPropertyChanged(nameof(ShowBipNo));
                OnPropertyChanged(nameof(DataColumnTitle));
                Console.WriteLine($"UpdateColumnLayout: Updated columns for ResultType={resultType}");
                ApplyFilters();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateColumnLayout error: {ex.Message}");
                UIHelper.ShowErrorMessage("An error occurred while updating column layout.");
            }
        }
        #endregion

        #region Helpers
        private void ClearFields()
        {
            SelectedCompetitionID = null;
            SelectedGameID = null;
            SelectedAgeGroupID = null;
            SelectedGender = null;
            EventDate = DateTime.Today;
            MREntry = null;
            NREntry = null;
            EventNo = null;
            SelectedParticipantID = null;
            Data = null;
            MSecond = 0;
            Wind = null;
            BipNo = null;
            PreviousRecord = null;
            CertificateNo = null;
            SelectedHeats = null;
            Position = 0;
        }

        private async void OnPropertyChangedHandler(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            try
            {
                if (e.PropertyName == nameof(SelectedGameID) && SelectedGameID != null)
                {
                    UpdateColumnLayout(SelectedGameID.ResultType);
                    await LoadParticipantsAsync();
                }
                else if (e.PropertyName == nameof(SelectedGameID))
                {
                    Console.WriteLine("SelectedGameID is null, skipping UpdateColumnLayout.");
                    UpdateColumnLayout("");
                }

                if (e.PropertyName == nameof(SelectedCompetitionID) ||
                    e.PropertyName == nameof(SelectedGameID) ||
                    e.PropertyName == nameof(SelectedAgeGroupID) ||
                    e.PropertyName == nameof(SelectedGender) ||
                    e.PropertyName == nameof(SelectedParticipantID))
                {
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OnPropertyChangedHandler error: {ex.Message}");
            }
        }
        #endregion
    }
}