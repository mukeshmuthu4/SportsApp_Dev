using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Telerik.Windows.Documents.Fixed.Model.Data;
using Telerik.Windows.Documents.Fixed.Text;
using System.Globalization;

namespace ACS.Sports.App.ViewModel
{
    public partial class SportsSettingsViewModel : BaseViewModel
    {
        private readonly IPrintService _printService;

        [ObservableProperty]
        DateTime cutofDate;

        [ObservableProperty]
        string noOfGames;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        //[ObservableProperty]
        //CompetitionTypeData selectedcompetitionTypeID;
        [ObservableProperty]
        string activeCompetition;

        [ObservableProperty]
        string maxPartiPerGamePerDist;

        [ObservableProperty]
        bool isMaxParticipantsEnabled;


        [ObservableProperty]
        string position1;

        [ObservableProperty]
        string position2;

        [ObservableProperty]
        string position3;

        [ObservableProperty]
        string position4;

        [ObservableProperty]
        string position5;

        [ObservableProperty]
        string position6;

        [ObservableProperty]
        string settingName;

        [ObservableProperty]
        string value;

        public ObservableCollection<SportsSettingData> SportsSettingID { get; set; } = new ObservableCollection<SportsSettingData>();
        public List<string> NoOfGameList { get; set; } = new List<String>() { "1", "2", "3", "4", "5" };
        public List<string> MaxParticipant { get; set; } = new List<String>() { "1", "2", "3", "4", "5" };

        //public ObservableCollection<CompetitionTypeData> competitionTypeID { get; set; } = new ObservableCollection<CompetitionTypeData>();

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();

        public SportsSettingsViewModel()
        {
            LoadData();
        }
        public async Task LoadData()
        {
            try
            {
                var result = await ComboBoxHelper.GetAllSportsSetting();

                //CutofDate = Convert.ToDateTime(result.Where(c => c.SettingName == "CutOfDate").FirstOrDefault().Value);
                string cutOffDateString = result.Where(c => c.SettingName == "CutOfDate").FirstOrDefault()?.Value;
                if (DateTime.TryParseExact(cutOffDateString, "M-d-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var cutOffDate))
                {
                    CutofDate = cutOffDate;
                }
                else
                {
                    await UIHelper.ShowErrorMessage("The CutOffDate is in an invalid format.");
                }

                NoOfGames = result.Where(c => c.SettingName == "GamesAllowed").FirstOrDefault().Value;
                // ActiveCompetition = result.Where(c => c.SettingName == "Default").FirstOrDefault().Value;
                MaxPartiPerGamePerDist = result.Where(c => c.SettingName == "Max Participants").FirstOrDefault().Value;
                Position1 = result.Where(c => c.SettingName == "Position 1").FirstOrDefault().Value;
                Position2 = result.Where(c => c.SettingName == "Position 2").FirstOrDefault().Value;
                Position3 = result.Where(c => c.SettingName == "Position 3").FirstOrDefault().Value;
                Position4 = result.Where(c => c.SettingName == "Position 4").FirstOrDefault().Value;
                Position5 = result.Where(c => c.SettingName == "Position 5").FirstOrDefault().Value;
                Position6 = result.Where(c => c.SettingName == "Position 6").FirstOrDefault().Value;

                await LoadCompetitionType();
                var defaultCompID = result.FirstOrDefault(c => c.SettingName == "Default")?.Value;
                if (!string.IsNullOrEmpty(defaultCompID))
                {
                    SelectedcompetitionID = competitionID
                        .FirstOrDefault(c => c.CompetitionTypeID.ToString() == defaultCompID);
                }

                await LoadSportsSetting();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        //public async Task CompetitionTypeChanged()
        //{
        //    try
        //    {
        //        if (SelectedcompetitionID != null)
        //        {
        //            // Call IsStateLevelEventAsync with the selected competition type ID
        //            bool isStateLevelEvent = await ResultHelper.IsStateLevelEventAsync((short)SelectedcompetitionID.CompetitionTypeID);

        //            // Enable or disable the MaxParticipants field based on the result
        //            IsMaxParticipantsEnabled = isStateLevelEvent;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //    }
        //}
        private async Task LoadCompetitionType()
        {
            try
            {
                competitionID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionID();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(competitionID.Add);
                //}
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadSportsSetting()
        {
            try
            {
                SportsSettingID.Clear();

                var result = await ComboBoxHelper.GetAllSportsSettingName();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                //    result.ForEach(SportsSettingID.Add);
                //}
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        //[RelayCommand]
        //async Task Validation()
        //{
        //    try
        //    {
        //        // Check for special characters and numbers in AgeGroupName, CodePrefix, MaleLUN, and FemaleLUN
        //        //if (Regex.IsMatch(noOfGames, @"[^a-zA-Z\s]"))
        //        //{
        //        //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Age Group Name");
        //        //    return;
        //        //}


        //        if (await SaveAsync() == true)
        //        {
        //            await UIHelper.ShowMessage("Save Successfully");

        //            ClearFields();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //    }
        //}
        private bool ValidatePosition(string position)
        {
            return int.TryParse(position, out _);
        }
        [RelayCommand]
        private async Task Validation()
        {
            try
            {
                if (!ValidatePosition(Position1) || !ValidatePosition(Position2) ||
                    !ValidatePosition(Position3) || !ValidatePosition(Position4) ||
                    !ValidatePosition(Position5) || !ValidatePosition(Position6))
                {
                    await UIHelper.ShowErrorMessage("Please enter valid integers for all positions.");
                    return;
                }

                if (await SaveAsync())
                {
                    await UIHelper.ShowMessage("Saved Successfully");
                    ClearFields();
                    LoadData();
                }
                else
                {
                    await UIHelper.ShowErrorMessage("Failed to save settings");
                }

                ClearFields();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }


        //private async Task<bool> SaveAsync()
        //{
        //    try
        //    {
        //        //SportsAppV2Context obj = new SportsAppV2Context.CreateNewContext();
        //        // SportsAppV2Context db = SportsAppV2Context.CreateNewContext();
        //        SportsSettingsTable mp = new SportsSettingsTable();

        //        mp.SettingName = SettingName;
        //        mp.Value = value;
        //        mp.StatusID = (int)StatusValue.Active;
        //        mp.CreatedBy = CurrentSessionViewModel.Current.UserID;
        //        _db.Add(mp);
        //        _db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //        return false;
        //    }
        //}
        public async Task<bool> SaveAsync()
        {
            try
            {
                var settingsToSave = new List<SportsSettingsTable>
            {
                new SportsSettingsTable { SettingName = "CutOfDate", Value = CutofDate.ToString("M/d/yyyy"), StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "GamesAllowed", Value = NoOfGames, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Default", Value = SelectedcompetitionID?.CompetitionTypeID.ToString(), StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Max Participants", Value = MaxPartiPerGamePerDist, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 1", Value = Position1, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 2", Value = Position2, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 3", Value = Position3, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 4", Value = Position4, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 5", Value = Position5, StatusID = (int)StatusValue.Active },
                new SportsSettingsTable { SettingName = "Position 6", Value = Position6, StatusID = (int)StatusValue.Active }
            };

                foreach (var setting in settingsToSave)
                {
                    var existing = _db.SportsSettingsTable
                        .FirstOrDefault(s => s.SettingName == setting.SettingName);

                    if (existing != null)
                    {
                        existing.Value = setting.Value;
                        existing.StatusID = setting.StatusID;
                        existing.LastModifiedBy = CurrentSessionViewModel.Current.UserID;
                        existing.LastModifiedDateTime = DateTime.Now;
                    }
                    else
                    {
                        setting.CreatedBy = CurrentSessionViewModel.Current.UserID;
                        setting.CreatedDateTime = DateTime.Now;
                        _db.SportsSettingsTable.Add(setting);
                    }
                }

                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
                return false;
            }
        }

        //private async Task SaveSettingsAsync(object value, int settingID)
        //{
        //    try
        //    {
        //        using var db = SportsAppV2Context.CreateNewContext();
        //        var setting = await db.SportsSettingsTable.FindAsync(settingID);

        //        if (setting != null)
        //        {
        //            setting.Value = value?.ToString();
        //            setting.LastModifiedBy = CurrentSessionViewModel.Current.UserID;
        //            setting.LastModifiedDateTime = DateTime.Now;

        //            db.Update(setting);
        //        }
        //        else
        //        {
        //            // Optionally handle insert if not found
        //            setting = new SportsSettingsTable
        //            {
        //                SportsSettingsID = settingID,
        //                Value = value?.ToString(),
        //                CreatedBy = CurrentSessionViewModel.Current.UserID,
        //                CreatedDateTime = DateTime.Now
        //            };
        //            db.Add(setting);
        //        }

        //        await db.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //    }
        //}


        protected async override void ClearCurrentModel()
        {
            CutofDate = DateTime.Today;

            NoOfGames = null;

            SelectedcompetitionID = null;

            MaxPartiPerGamePerDist = null;

            Position1 = null;

            Position2 = null;

            Position3 = null;

            Position4 = null;

            Position5 = null;

            Position6 = null;


            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            CutofDate = DateTime.Today;

            NoOfGames = null;

            SelectedcompetitionID = null;

            MaxPartiPerGamePerDist = null;

            Position1 = null;

            Position2 = null;

            Position3 = null;

            Position4 = null;

            Position5 = null;

            Position6 = null;

        }
        [RelayCommand]
        public async Task PrintSportsSettingsAsync()
        {
            var settings = await ResultHelper.GetAllSportsSettingsWithDisplayAsync();
            var sb = new StringBuilder();
            sb.AppendLine("SettingName\tValue\tStatusID\tCreatedBy\tCreatedDateTime\tLastModifiedBy\tLastModifiedDateTime");

            foreach (var setting in settings)
            {
                sb.AppendLine($"{setting.SettingName}\t" +
                              $"{setting.Value}\t" +
                              $"{setting.StatusID}\t" +
                              $"{setting.CreatedBy}\t" +
                              $"{setting.CreatedDateTime.ToString("g", CultureInfo.InvariantCulture)}\t" +
                              $"{setting.LastModifiedBy?.ToString() ?? "N/A"}\t" +
                              $"{setting.LastModifiedDateTime?.ToString("g", CultureInfo.InvariantCulture) ?? "N/A"}");
            }
            //await File.WriteAllTextAsync(filePathCsv, sb.ToString());

            //// Open the CSV file
            //await Launcher.Default.OpenAsync(new OpenFileRequest("Sports Settings List (CSV)", new FileResult(filePathCsv)));
            string contentToPrint = sb.ToString();
            _printService.PrintAsync(contentToPrint);
        }
        public SportsSettingsViewModel(IPrintService printService)
        {
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));
        }

    }
}