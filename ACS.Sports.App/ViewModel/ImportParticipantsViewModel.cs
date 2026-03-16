using ACS.Sports.App.Helpers;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Model;
using ACS.Sports.DAL.Models;
using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ACS.Sports.App.ViewModel
{
    public partial class ImportParticipantsViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _selectedFileName;

        [ObservableProperty]
        private bool _isFileImported;

        [ObservableProperty]
        private string _filePreview;

        [ObservableProperty]
        short participantID;

        [ObservableProperty]
        short competition;

        [ObservableProperty]
        string participantName;

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        short group;

        [ObservableProperty]
        string participantCode;

        [ObservableProperty]
        string area;

        [ObservableProperty]
        ParticipantMasterCityIDData selectedcityID;

        [ObservableProperty]
        ParticipantMasterStateIDData selectedstateID;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        private ZoneIDData selectedZoneID;

        [ObservableProperty]
        private SchoolIDData selectedSchoolID;

        //private ObservableCollection<ParticipantTable> _participants = new();
        //public ObservableCollection<ParticipantTable> Participants
        //{
        //    get => _participants;
        //    set => SetProperty(ref _participants, value); // or OnPropertyChanged(nameof(Participants));
        //}
        //private DataTable _participantsData;
        //public DataTable ParticipantsData
        //{
        //    get => _participantsData;
        //    set
        //    {
        //        _participantsData = value;
        //        OnPropertyChanged(); // Ensure INotifyPropertyChanged is triggered
        //    }
        //}
        public DataTable ParticipantsData { get; set; }
        public ObservableCollection<object> GridData { get; set; } = new();

        private ObservableCollection<ParticipantMasterListViewData> ImpParticipantsortedFileData = new ObservableCollection<ParticipantMasterListViewData>();  // Define this variable correctly


        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();

        public ObservableCollection<ParticipantMasterCityIDData> cityID { get; set; } = new ObservableCollection<ParticipantMasterCityIDData>();

        public ObservableCollection<ParticipantMasterStateIDData> stateID { get; set; } = new ObservableCollection<ParticipantMasterStateIDData>();
        public ObservableCollection<ParticipantMasterListViewData> NewItemList { get; set; } = new ObservableCollection<ParticipantMasterListViewData>();

        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();

        public ObservableCollection<ZoneIDData> ZoneIDList { get; set; } = new ObservableCollection<ZoneIDData>();
        public ObservableCollection<SchoolIDData> SchoolIDList { get; set; } = new ObservableCollection<SchoolIDData>();

        public ImportParticipantsViewModel()
        {
            LoadData();
        }
        protected override async void LoadData()
        {
            try
            {
                await LoadCompetitionID();
                await LoadGenderID();
                await LoadonCityID();

                await LoadonStateID();
                await LoadZoneID();
                await LoadSchoolID();
                base.LoadData();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadGenderID()
        {
            try
            {
                GenderList.Clear();

                var result = await ComboBoxHelper.GetAllGender();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(GenderList.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadCompetitionID()
        {
            try
            {
                competitionID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(competitionID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadonCityID()
        {
            try
            {
                cityID.Clear();

                var result = await ComboBoxHelper.GetAllCityID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(cityID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadonStateID()
        {
            try
            {
                stateID.Clear();

                var result = await ComboBoxHelper.GetAllStateID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(stateID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadZoneID()
        {
            try
            {
                ZoneIDList.Clear();
                var result = await ComboBoxHelper.GetAllZoneID(); // Implement this in ComboBoxHelper if not already
                result.ForEach(ZoneIDList.Add);
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadSchoolID()
        {
            try
            {
                SchoolIDList.Clear();
                var result = await ComboBoxHelper.GetAllSchoolID(); // Implement this in ComboBoxHelper if not already
                result.ForEach(SchoolIDList.Add);
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        [RelayCommand]
        async Task Validation()
        {
            try
            {
                //if (SelectedcompetitionID == null)
                //{
                //    await UIHelper.ShowErrorMessage("Select Competition");
                //    return;
                //}

                //if (SelectedstateID == null)
                //{
                //    await UIHelper.ShowErrorMessage("Select State");
                //    return;
                //}

                //if (SelectedcityID == null)
                //{
                //    await UIHelper.ShowErrorMessage("Select City");
                //    return;
                //}

                //if (SelectedGender == null)
                //{
                //    await UIHelper.ShowErrorMessage("Select Gender");
                //    return;
                //}
                if (await SaveAsync() == true)
                {
                    await UIHelper.ShowMessage("Saved Successfully");

                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private short GetGameID(SportsAppV2Context db, string gameName)
        {
            var game = db.GameTable.FirstOrDefault(g => g.GameName == gameName);
            return game != null ? game.GameID : (short)0;
        }

        private short GetAgeGroupID(SportsAppV2Context db, string ageGroup)
        {
            var group = db.AgeGroupTable.FirstOrDefault(g => g.AgeGroupName == ageGroup);
            return group != null ? group.AgeGroupID : (short)0;
        }
        private int GetStatusID(SportsAppV2Context db, string statusName)
        {
            var status = db.StatusTable.FirstOrDefault(s => s.Status == statusName);
            return status != null ? status.StatusID : 0; // Return int 0 if not found
        }

        //private async Task<bool> SaveAsync()
        //{
        //    try
        //    {
        //        if (ParticipantsData == null || ParticipantsData.Rows.Count == 0)
        //        {
        //            await UIHelper.ShowErrorMessage("No data to save.");
        //            return false;
        //        }

        //        using (var db = SportsAppV2Context.CreateNewContext())
        //        {
        //            Console.WriteLine($"Connected to database: {db.Database.GetDbConnection().Database}");
        //            Console.WriteLine($"Connection string: {db.Database.GetDbConnection().ConnectionString}");

        //            foreach (DataRow row in ParticipantsData.Rows)
        //            {
        //                //string participantCode = row["SNO"]?.ToString()?.Trim(); // SNO as ParticipantCode
        //                string participantName = row["Name"]?.ToString()?.Trim();
        //                string strDOB = row["DOB"]?.ToString()?.Trim();
        //                string ageGroupName = row["AgeGroup"]?.ToString()?.Trim();
        //                string fathersName = row["FathersName"]?.ToString()?.Trim();
        //                string uidNo = row["UIDNo"]?.ToString()?.Trim();
        //                string zoneName = row.Table.Columns.Contains("Zone") ? row["Zone"]?.ToString()?.Trim() : null;
        //                string schoolName = row.Table.Columns.Contains("School") ? row["School"]?.ToString()?.Trim() : null;


        //                //if (string.IsNullOrWhiteSpace(participantCode))
        //                //{
        //                participantCode = ComboBoxHelper.GetNextParticipantCode(db).ToString();
        //                //row["SNO"] = participantCode; // Reflect in UI
        //                //}

        //                //if (string.IsNullOrEmpty(participantCode))
        //                //    continue;
        //                //row["ParticipantCode"] = participantCode;
        //                int rowIndex = ParticipantsData.Rows.IndexOf(row);
        //                row["SNO"] = (rowIndex + 1).ToString(); 


        //                // Skip duplicates
        //                bool exists = db.ParticipantTable.Any(p => p.ParticipantCode == participantCode);
        //                if (exists)
        //                {
        //                    await UIHelper.ShowErrorMessage($"Duplicate ParticipantCode found: {participantCode}");
        //                    return false;
        //                }

        //                // Format DOB
        //                strDOB = strDOB.Replace("-", ".").Replace("/", ".");
        //                var dateFormats = new[] { "dd.MM.yyyy", "dd.MM.yyyy HH:mm:ss" };

        //                if (!DateTime.TryParseExact(strDOB, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob) || dob.Year < 1900)
        //                {
        //                    await UIHelper.ShowErrorMessage($"Invalid DOB for {participantCode} ({participantName})");
        //                    return false;
        //                }

        //                // Validate Age Group
        //                short groupID = GetAgeGroupID(db, ageGroupName);
        //                if (groupID <= 0)
        //                {
        //                    await UIHelper.ShowErrorMessage($"Invalid age group for {participantCode} ({participantName})");
        //                    return false;
        //                }

        //                // Validate Status
        //                var status = await db.StatusTable.FindAsync(5);
        //                if (status == null)
        //                {
        //                    await UIHelper.ShowErrorMessage("StatusID 5 does not exist in the StatusTable.");
        //                    return false;
        //                }
        //                int? emisNo = null;
        //                if (row.Table.Columns.Contains("EmisNo") && int.TryParse(row["EmisNo"]?.ToString()?.Trim(), out int tempEmis))
        //                    emisNo = tempEmis;

        //                string className = null;
        //                if (row.Table.Columns.Contains("Class"))
        //                    className = row["Class"]?.ToString()?.Trim();
        //                // Build Participant
        //                var participant = new ParticipantTable
        //                {
        //                    ParticipantCode = participantCode,
        //                    ParticipantName = participantName,
        //                    FatherName = fathersName,
        //                    UIDNo = uidNo,
        //                    DOB = dob,
        //                    GroupID = groupID,
        //                    Gender = SelectedGender.Value,
        //                    CompetitionID = (short)SelectedcompetitionID.CompetitionTypeID,
        //                    StateID = SelectedstateID.StateID,
        //                    CityID = SelectedcityID?.CityID,
        //                    ZoneID = SelectedZoneID?.ZoneID,
        //                    SchoolID = SelectedSchoolID?.SchoolID,
        //                    StatusID = status.StatusID,
        //                    CreatedBy = CurrentSessionViewModel.Current.UserID,
        //                    CreatedDateTime = DateTime.UtcNow,
        //                    LastModifiedBy = null,
        //                    LastModifiedDateTime = null,
        //                    EmisNo = emisNo,
        //                    Class = className,
        //                };

        //                db.ParticipantTable.Add(participant);

        //                // Add games, prevent duplicates
        //                HashSet<string> gameNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //                for (int i = 1; i <= 3; i++)
        //                {
        //                    string eventCol = $"Event{i}";
        //                    if (row.Table.Columns.Contains(eventCol))
        //                    {
        //                        string gameName = row[eventCol]?.ToString()?.Trim();

        //                        if (!string.IsNullOrEmpty(gameName))
        //                        {
        //                            // Check for duplicate game names
        //                            if (!gameNames.Add(gameName))
        //                            {
        //                                await UIHelper.ShowErrorMessage($"Duplicate game '{gameName}' found for {participantName} ({participantCode}) in multiple Event columns.");
        //                                return false;
        //                            }

        //                            short gameID = GetGameID(db, gameName);
        //                            if (gameID <= 0)
        //                            {
        //                                await UIHelper.ShowErrorMessage($"Invalid Game '{gameName}' for {participantName} ({participantCode})");
        //                                return false;
        //                            }

        //                            db.ParticipantGamesLineItemTable.Add(new ParticipantGamesLineItemTable
        //                            {
        //                                GameID = gameID,
        //                                Participant = participant,
        //                                StatusID = status.StatusID,
        //                                CreatedBy = CurrentSessionViewModel.Current.UserID,
        //                                CreatedDateTime = DateTime.UtcNow,
        //                                LastModifiedBy = null,
        //                                LastModifiedDateTime = null,
        //                            });
        //                        }
        //                    }
        //                }
        //            }

        //            // Save all changes once after processing all participants
        //            await db.SaveChangesAsync();
        //            // await UIHelper.ShowMessage("Participants saved successfully.");
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string message = ex.InnerException?.Message ?? ex.Message;
        //        await UIHelper.ShowErrorMessage($"Save failed: {message}");
        //        return false;
        //    }
        //}
        private async Task<bool> SaveAsync()
        {
            try
            {
                // 🧩 Step 1: Validate Excel data presence
                if (ParticipantsData == null || ParticipantsData.Rows.Count == 0)
                {
                    await UIHelper.ShowErrorMessage("No data to save.");
                    return false;
                }

                // 🧩 Step 2: Ensure 'School' column exists in Excel
                if (!ParticipantsData.Columns.Contains("School"))
                {
                    await UIHelper.ShowErrorMessage("The uploaded Excel file must contain a 'School' column.");
                    return false;
                }

                using (var db = SportsAppV2Context.CreateNewContext())
                {
                    Console.WriteLine($"Connected to database: {db.Database.GetDbConnection().Database}");
                    Console.WriteLine($"Connection string: {db.Database.GetDbConnection().ConnectionString}");

                    // 🧩 Step 3: Pre-fetch all schools under the selected zone for faster lookups
                    int selectedZoneId = SelectedZoneID?.ZoneID ?? 0;
                    var validSchools = await db.SchoolTable
                        .Where(s => s.ZoneID == selectedZoneId)
                        .ToListAsync();

                    foreach (DataRow row in ParticipantsData.Rows)
                    {
                        string participantName = row["Name"]?.ToString()?.Trim();
                        string strDOB = row["DOB"]?.ToString()?.Trim();
                        string ageGroupName = row["AgeGroup"]?.ToString()?.Trim();
                        string fathersName = row["FathersName"]?.ToString()?.Trim();
                        string uidNo = row["UIDNo"]?.ToString()?.Trim();
                        string schoolName = row["School"]?.ToString()?.Trim();

                        // 🧩 Generate new participant code
                        string participantCode = ComboBoxHelper.GetNextParticipantCode(db).ToString();

                        int rowIndex = ParticipantsData.Rows.IndexOf(row);
                        row["SNO"] = (rowIndex + 1).ToString();

                        // 🧩 Skip duplicates based on participant code
                        bool exists = db.ParticipantTable.Any(p => p.ParticipantCode == participantCode);
                        if (exists)
                        {
                            await UIHelper.ShowErrorMessage($"Duplicate ParticipantCode found: {participantCode}");
                            return false;
                        }

                        // 🧩 Validate DOB format
                        strDOB = strDOB?.Replace("-", ".").Replace("/", ".");
                        var dateFormats = new[] { "dd.MM.yyyy", "dd.MM.yyyy HH:mm:ss" };
                        if (!DateTime.TryParseExact(strDOB, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob) || dob.Year < 1900)
                        {
                            await UIHelper.ShowErrorMessage($"Invalid DOB for {participantCode} ({participantName})");
                            return false;
                        }

                        // 🧩 Validate Age Group
                        short groupID = GetAgeGroupID(db, ageGroupName);
                        if (groupID <= 0)
                        {
                            await UIHelper.ShowErrorMessage($"Invalid age group for {participantCode} ({participantName})");
                            return false;
                        }

                        // 🧩 Validate Status
                        var status = await db.StatusTable.FindAsync(5);
                        if (status == null)
                        {
                            await UIHelper.ShowErrorMessage("StatusID 5 does not exist in the StatusTable.");
                            return false;
                        }

                        int? emisNo = null;
                        if (row.Table.Columns.Contains("EmisNo") && int.TryParse(row["EmisNo"]?.ToString()?.Trim(), out int tempEmis))
                            emisNo = tempEmis;

                        string className = null;
                        if (row.Table.Columns.Contains("Class"))
                            className = row["Class"]?.ToString()?.Trim();

                        // 🧩 Step 4: Validate School if provided
                        int? schoolID = null;
                        if (!string.IsNullOrWhiteSpace(schoolName))
                        {
                            // Find school in the valid zone-based list (case-insensitive)
                            var matchedSchool = validSchools
                                .FirstOrDefault(s => s.SchoolName.Equals(schoolName, StringComparison.OrdinalIgnoreCase));

                            if (matchedSchool == null)
                            {
                                await UIHelper.ShowErrorMessage(
                                    $"Invalid School '{schoolName}' for Zone '{SelectedZoneID?.ZoneName}'. " +
                                    $"Each school must belong to the selected zone."
                                );
                                return false;
                            }

                            schoolID = matchedSchool.SchoolID;
                        }

                        // 🧩 Step 5: Build Participant
                        var participant = new ParticipantTable
                        {
                            ParticipantCode = participantCode,
                            ParticipantName = participantName,
                            FatherName = fathersName,
                            UIDNo = uidNo,
                            DOB = dob,
                            GroupID = groupID,
                            Gender = SelectedGender.Value,
                            CompetitionID = (short)SelectedcompetitionID.CompetitionTypeID,
                            StateID = SelectedstateID.StateID,
                            CityID = SelectedcityID?.CityID,
                            ZoneID = SelectedZoneID?.ZoneID,
                            SchoolID = schoolID,
                            StatusID = status.StatusID,
                            CreatedBy = CurrentSessionViewModel.Current.UserID,
                            CreatedDateTime = DateTime.UtcNow,
                            EmisNo = emisNo,
                            Class = className
                        };

                        db.ParticipantTable.Add(participant);

                        // 🧩 Step 6: Handle Event columns (Event1–3)
                        HashSet<string> gameNames = new(StringComparer.OrdinalIgnoreCase);

                        for (int i = 1; i <= 3; i++)
                        {
                            string eventCol = $"Event{i}";
                            if (row.Table.Columns.Contains(eventCol))
                            {
                                string gameName = row[eventCol]?.ToString()?.Trim();

                                if (!string.IsNullOrEmpty(gameName))
                                {
                                    if (!gameNames.Add(gameName))
                                    {
                                        await UIHelper.ShowErrorMessage(
                                            $"Duplicate game '{gameName}' found for {participantName} ({participantCode}) in multiple Event columns."
                                        );
                                        return false;
                                    }

                                    short gameID = GetGameID(db, gameName);
                                    if (gameID <= 0)
                                    {
                                        await UIHelper.ShowErrorMessage($"Invalid Game '{gameName}' for {participantName} ({participantCode})");
                                        return false;
                                    }

                                    db.ParticipantGamesLineItemTable.Add(new ParticipantGamesLineItemTable
                                    {
                                        GameID = gameID,
                                        Participant = participant,
                                        StatusID = status.StatusID,
                                        CreatedBy = CurrentSessionViewModel.Current.UserID,
                                        CreatedDateTime = DateTime.UtcNow
                                    });
                                }
                            }
                        }
                    }

                    // 🧩 Step 7: Save all participants and their games
                    await db.SaveChangesAsync();
                    //await UIHelper.ShowMessage("Participants saved successfully.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                string message = ex.InnerException?.Message ?? ex.Message;
                await UIHelper.ShowErrorMessage($"Save failed: {message}");
                return false;
            }
        }

        protected override void ClearCurrentModel()
        {
            IsEditMode = false;

            SelectedcompetitionID = null;
            ParticipantName = null;
            SelectedGender = null;
            Group = 0;
            ParticipantCode = null;
            Area = null;
            SelectedcityID = null;
            SelectedstateID = null;


            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            SelectedcompetitionID = null;
            ParticipantName = null;
            SelectedGender = null;
            Group = 0;
            ParticipantCode = null;
            Area = null;
            SelectedcityID = null;
            SelectedstateID = null;

            IsEditMode = false;
        }
        
        [RelayCommand]
        public async Task PickAndLoadExcelAsync()
        {
            var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        { DevicePlatform.WinUI, new[] { ".xlsx" } },
        { DevicePlatform.Android, new[] { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } },
        { DevicePlatform.iOS, new[] { "com.microsoft.excel.xlsx" } }
    });

            var pickOptions = new PickOptions
            {
                PickerTitle = "Select Excel File",
                FileTypes = customFileType
            };

            var fileResult = await FilePicker.Default.PickAsync(pickOptions);
            if (fileResult != null)
            {
                SelectedFileName = fileResult.FileName;
                var table = await ReadExcelToDataTableAsync(fileResult);

                if (table != null)
                {
                    ParticipantsData = table;
                    GridData = ConvertDataTableToDynamicList(table);
                    IsFileImported = true;
                    OnPropertyChanged(nameof(GridData));
                    OnPropertyChanged(nameof(IsFileImported));
                }
            }
        }
        private async Task<DataTable> ReadExcelToDataTableAsync(FileResult fileResult)
        {
            var table = new DataTable();
            try
            {
                using var stream = await fileResult.OpenReadAsync();
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                using var workbook = new XLWorkbook(memoryStream);
                var worksheet = workbook.Worksheets.FirstOrDefault();

                if (worksheet != null)
                {
                    bool firstRow = true;
                    foreach (var row in worksheet.RowsUsed())
                    {
                        if (firstRow)
                        {
                            foreach (var cell in row.Cells())
                                table.Columns.Add((cell.Value.ToString() ?? string.Empty).Trim());
                            firstRow = false;
                        }
                        else
                        {
                            var newRow = table.NewRow();
                            for (int i = 0; i < table.Columns.Count; i++)
                                newRow[i] = (row.Cell(i + 1).Value.ToString() ?? string.Empty).Trim();
                            table.Rows.Add(newRow);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Excel Error", ex.Message, "OK");
            }

            return table;
        }
        private ObservableCollection<object> ConvertDataTableToDynamicList(DataTable table)
        {
            var list = new ObservableCollection<object>();
            foreach (DataRow row in table.Rows)
            {
                var expando = new ExpandoObject() as IDictionary<string, object>;
                foreach (DataColumn col in table.Columns)
                {
                    expando[col.ColumnName] = row[col];
                }
                // Subscribe to PropertyChanged for each ExpandoObject
                if (expando is INotifyPropertyChanged notifyItem)
                {
                    notifyItem.PropertyChanged += (sender, args) =>
                    {
                        UpdateGridData(sender); // Call UpdateGridData when a property changes
                    };
                }
                list.Add(expando);
            }
            return list;
        }
        [RelayCommand]
        private void UpdateGridData(object editedItem)
        {
            if (editedItem is IDictionary<string, object> expando)
            {
                int index = GridData.IndexOf(editedItem);
                if (index >= 0 && index < ParticipantsData.Rows.Count)
                {
                    var row = ParticipantsData.Rows[index];
                    foreach (var kvp in expando)
                    {
                        if (row.Table.Columns.Contains(kvp.Key))
                        {
                            row[kvp.Key] = kvp.Value?.ToString()?.Trim() ?? string.Empty;
                        }
                    }
                    OnPropertyChanged(nameof(GridData));
                }
            }
        }

            
        [RelayCommand]
        private async Task CancelUpload()
        {
            if (GridData == null)
            {
                await UIHelper.ShowErrorMessage("No items to cancel.");
            }
            else
            {
                SelectedFileName = string.Empty;
                FilePreview = string.Empty;
                IsFileImported = false;
                GridData.Clear();
            }
        }

        [RelayCommand]
        private static void ValidateModel()
        {
            // Your save/validation logic here
            Console.WriteLine("Validating the model...");
        }
    }
}