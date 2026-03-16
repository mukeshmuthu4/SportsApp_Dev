using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Model;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Telerik.Reporting;

namespace ACS.Sports.App.ViewModel
{
   
    public partial class ParticipantMasterViewModel : BaseViewModel, ILookupViewModel
    {

        [ObservableProperty]
        int participantID;

        [ObservableProperty]
        short competition;

        [ObservableProperty]
        string participantName;

        [ObservableProperty]
        string fatherName;

        [ObservableProperty]
        DateTime dob;

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        short group;

        [ObservableProperty]
        string participantCode;

        [ObservableProperty]
        string mobileNumber;

        [ObservableProperty]
        string address1;

        [ObservableProperty]
        string address2;

        [ObservableProperty]
        string area;

        [ObservableProperty]
        ParticipantMasterCityIDData selectedcityID;

        [ObservableProperty]
        ParticipantMasterStateIDData selectedstateID;

        [ObservableProperty]
        string country;

        [ObservableProperty]
        string school;

        [ObservableProperty]
        string standardName;

        [ObservableProperty]
        string admissionNo;

        [ObservableProperty]
        string photoNo;

        [ObservableProperty]
        string uIDNo;

        [ObservableProperty]
        int? emisNo;

        [ObservableProperty]
        string classes;

        [ObservableProperty]
        int maxCount;

        [ObservableProperty]
        int nextNumber;

        [ObservableProperty]
        string selectedGenderForSave;
      
        [ObservableProperty]
        private int gamesParticipated;

        [ObservableProperty]
        private string codePrefix;


        private string _defaultCompetitionValue;
        public string DefaultCompetitionValue
        {
            get => _defaultCompetitionValue;
            set
            {
                if (_defaultCompetitionValue != value)
                {
                    _defaultCompetitionValue = value;
                    OnPropertyChanged();
                }
            }
        }
        [ObservableProperty]
        string groupName;

        [ObservableProperty]
        DateTime createdDate;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        ZoneIDData selectedZone;

        [ObservableProperty]
        SchoolIDData selectedSchool;

        [ObservableProperty]
        string typedSchoolName;

        [ObservableProperty]
        private int? selectedCompetitionIDValue;

        public ObservableCollection<EntryGameIDData> ParticipantGames { get; set; }

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<ParticipantMasterCityIDData> cityID { get; set; } = new ObservableCollection<ParticipantMasterCityIDData>();

        public ObservableCollection<ParticipantMasterStateIDData> stateID { get; set; } = new ObservableCollection<ParticipantMasterStateIDData>();
        public ObservableCollection<ZoneIDData> zoneID { get; set; } = new ObservableCollection<ZoneIDData>();

        public ObservableCollection<SchoolIDData> schoolID { get; set; } = new ObservableCollection<SchoolIDData>();

        public ObservableCollection<ParticipantMasterListViewData> NewItemList { get; set; } = new ObservableCollection<ParticipantMasterListViewData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public ICommand RemoveCommand { get; }
        public ParticipantMasterViewModel()
        {
            ParticipantGames = new ObservableCollection<EntryGameIDData>();
            LoadData();
            RemoveCommand = new Command<EntryGameIDData>(OnRemoveGame);
        }
        public async Task LoadSettings()
        {
            var setting = await ComboBoxHelper.GetSettingValueAsync(2);
            if (int.TryParse(setting, out int maxCountValue))
            {
                MaxCount = maxCountValue; 
            }
            else
            {
                MaxCount = 0; 
            }
            DefaultCompetitionValue = await ComboBoxHelper.GetSettingValueAsync(3);
        }
        private void OnRemoveGame(EntryGameIDData game)
        {

            var gameToRemove = ParticipantGames.FirstOrDefault(g => g.GameID == game.GameID);
            if (gameToRemove != null)
            {
                ParticipantGames.Remove(gameToRemove);
            }
            else
            {
                UIHelper.ShowErrorMessage("Game not found in ParticipantGames.");
            }
        }

        public async void LoadData()
        {
            try
            {
                await LoadSettings();

                await LoadCompetitionID();

                await LoadonCityID();

                await LoadonStateID();

                await LoadGenderID();

                await LoadZoneID();

                await LoadSchoolID();

                base.LoadData();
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
                if (participantName == null)
                {
                    await UIHelper.ShowErrorMessage("Participant Name Required");
                    return;
                }

                if (participantCode == null)
                {
                    await UIHelper.ShowErrorMessage("Participant Code Required");
                    return;
                }
                if (selectedcompetitionID == null)
                {
                    await UIHelper.ShowErrorMessage("Competition selection is required");
                    return;
                }

                if (selectedstateID == null)
                {
                    await UIHelper.ShowErrorMessage("State selection is required");
                    return;
                }

                if (selectedcityID == null)
                {
                    await UIHelper.ShowErrorMessage("City selection is required");
                    return;
                }
                if (await SaveAsync() == true)
                {
                    await UIHelper.ShowMessage("Save Successfully");

                    ClearFields();
                }


            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        [RelayCommand]
        async Task SearchItem()
        {
            try
            {
                DataLookupViewModel.CurrentLookupViewModel = this;
                LoadLookupData();

                await Shell.Current.GoToAsync(nameof(DataLookupView));
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        private async Task<bool> SaveAsync()
        {
            try
            {
                bool isDuplicate = _db.ParticipantTable
                .Any(p => p.ParticipantCode.ToLower() == participantCode.ToLower() &&
                      (!IsEditMode || p.ParticipantID != ParticipantID));

                if (isDuplicate)
                {
                    await UIHelper.ShowErrorMessage("Participant Code already exists.");
                    return false;
                }

                ParticipantTable mp = new ParticipantTable();
                if (IsEditMode)
                {
                    mp = ParticipantTable.GetItem(_db, ParticipantID);
                }
                else
                {
                    _db.Add(mp);
                }
                mp.ParticipantCode = participantCode;
                mp.ParticipantName = participantName;
                mp.FatherName = fatherName;
                mp.GroupID = group;
                mp.DOB = Dob;
                mp.Gender = mp.Gender = selectedGender.Value; 
                mp.MobileNo = mobileNumber;
                mp.Address1 = address1;
                mp.Address2 = address2;
                mp.Area = area;
                mp.CityID = selectedcityID.CityID;
                mp.StateID = selectedstateID.StateID;
                mp.Country = country;
                mp.CompetitionID =(short) selectedcompetitionID.CompetitionTypeID;
                mp.CreatedDate = createdDate;
                mp.School = school;
                mp.StandardName = standardName;
                mp.AdmissionNo = admissionNo;
                mp.PhotoNo = photoNo;
                mp.UIDNo = UIDNo;
                mp.StatusID = (int)StatusValue.Active;
                mp.CreatedBy = CurrentSessionViewModel.Current.UserID;
                mp.EmisNo = EmisNo; 
                mp.Class = Classes;
                mp.ZoneID = SelectedZone?.ZoneID;
                if (selectedSchool != null)
                {
                    mp.SchoolID = selectedSchool.SchoolID;
                    mp.School = null;
                }
                else if (!string.IsNullOrWhiteSpace(TypedSchoolName))
                {
                    mp.School = TypedSchoolName;
                    mp.SchoolID = null;
                }

                _db.SaveChanges();
                int savedParticipantId = mp.ParticipantID;
                if (!IsEditMode && NextNumber > 0 && !string.IsNullOrEmpty(SelectedGenderForSave))
                {
                    using var db = SportsAppV2Context.CreateNewContext();
                    var ageGroup = await db.AgeGroupTable
                        .FirstOrDefaultAsync(g => g.AgeGroupID == (short)group);
                    if (ageGroup != null)
                    {
                        switch (SelectedGenderForSave)
                        {
                            case "M":
                                ageGroup.LastUsedNoM = (short)NextNumber;
                                break;
                            case "F":
                                ageGroup.LastUsedNoF = (short)NextNumber;
                                break;
                            case "B":
                            case "G":
                                ageGroup.LastUsedNoC = (short)NextNumber;
                                break;
                        }
                        await db.SaveChangesAsync();
                    }
                }
                // Optionally clear existing line items in edit mode
                if (IsEditMode)
                {
                    var existingItems = _db.ParticipantGamesLineItemTable
                                           .Where(x => x.ParticipantID == savedParticipantId)
                                           .ToList();
                    _db.ParticipantGamesLineItemTable.RemoveRange(existingItems);
                }
                foreach (var game in ParticipantGames) 
                {
                    var lineItem = new ParticipantGamesLineItemTable
                    {
                        ParticipantID = savedParticipantId,
                        GameID = (short)game.GameID,
                        CreatedDateTime = DateTime.Now,
                        CreatedBy = CurrentSessionViewModel.Current.UserID,
                        StatusID = (int)StatusValue.Active
                    };

                    _db.ParticipantGamesLineItemTable.Add(lineItem);
                }
                _db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);

                return true;
            }
        }

        #region Loading Methods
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
        private async Task LoadZoneID()
        {
            try
            {
                zoneID.Clear();

                var result = await ComboBoxHelper.GetAllZoneID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(zoneID.Add);
                // }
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
                schoolID.Clear();

                var result = await ComboBoxHelper.GetAllSchoolID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(schoolID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        //[RelayCommand]
        //public async Task OnGroupNameEntered()
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(GroupName))
        //        {
        //            await UIHelper.ShowErrorMessage("Please enter a valid Group Name.");
        //            return;
        //        }

        //        using var db = SportsAppV2Context.CreateNewContext();

        //        // Try to find the group by its name
        //        var group = await db.AgeGroupTable
        //            .FirstOrDefaultAsync(g => g.AgeGroupName.ToLower() == GroupName.ToLower());

        //        if (group == null)
        //        {
        //            await UIHelper.ShowErrorMessage($"No group found with name '{GroupName}'.");
        //            return;
        //        }

        //        // Set the group ID property
        //        Group = group.AgeGroupID;

        //        // Determine the next participant code based on gender
        //        string genderCode = SelectedGender?.Value ?? SelectedGenderForSave;

        //        if (string.IsNullOrEmpty(genderCode))
        //        {
        //            await UIHelper.ShowErrorMessage("Please select a gender before generating participant code.");
        //            return;
        //        }

        //        short nextNumber = 0;
        //        switch (genderCode)
        //        {
        //            case "M":
        //                nextNumber = (short)(group.LastUsedNoM + 1);
        //                break;
        //            case "F":
        //                nextNumber = (short)(group.LastUsedNoF + 1);
        //                break;
        //            case "B":
        //            case "G":
        //                nextNumber = (short)(group.LastUsedNoC + 1);
        //                break;
        //        }

        //        NextNumber = nextNumber;

        //        ParticipantCode = $"{group.AgeGroupName.Substring(0, Math.Min(3, group.AgeGroupName.Length)).ToUpper()}{nextNumber:D3}";


        //        await UIHelper.ShowMessage($"Group '{GroupName}' found. Next code: {ParticipantCode}");
        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //    }
        //}

        #endregion

        #region Clear Method

        protected override void ClearCurrentModel()
        {
            IsEditMode = false;

            SelectedcompetitionID = null;
            ParticipantName = null;
            FatherName = null;
            Dob = DateTime.Today;
            SelectedGender = null;
            Group = 0;
            ParticipantCode = null;
            MobileNumber = null;
            Address1 = null;
            Address2 = null;
            Area = null;
            SelectedcityID = null;
            SelectedstateID = null;
            Country = null;
            School = null;
            StandardName = null;
            AdmissionNo = null;
            PhotoNo = null;
            ParticipantGames.Clear();
            GroupName = null;
            SelectedSchool = null;
            SelectedZone = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            SelectedcompetitionID = null;
            ParticipantName = null;
            FatherName = null;
            SelectedGender = null;
            Group = 0;
            ParticipantCode = null;
            MobileNumber = null;
            Address1 = null;
            Address2 = null;
            Area = null;
            SelectedcityID = null;
            SelectedstateID = null;
            Country = null;
            School = null;
            StandardName = null;
            AdmissionNo = null;
            PhotoNo = null;
            ParticipantGames.Clear();
            GroupName = null;
            SelectedZone = null;
            SelectedSchool = null;
            Dob = new DateTime(2000, 1, 1);
            IsEditMode = false;
        }
        #endregion
        #region Lookup Related items

        public List<ParticipantMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<ParticipantMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllParticipantList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        //public void FilterLookupData(string searchText)
        //{
        //    searchText = searchText.ToUpper();
        //    var filteredItems = LookupSearchList_OriginalData.Where(b => b.ParticipantCode.ToUpper().Contains(searchText)
        //         || b.ParticipantName.ToUpper().Contains(searchText) || b.FatherName.ToUpper().Contains(searchText)
        //         || b.MobileNo.ToString().Contains(searchText));

        //    LookupSearchList.Clear();
        //    foreach (ParticipantMasterListViewData data in filteredItems)
        //    {
        //        LookupSearchList.Add(data); 
        //    }
        //}
        public void FilterLookupData(string searchText)
        {
            searchText = searchText?.ToUpper() ?? string.Empty;

            var filteredItems = LookupSearchList_OriginalData.Where(b =>
                (b.ParticipantCode?.ToUpper() ?? "").Contains(searchText)
                || (b.ParticipantName?.ToUpper() ?? "").Contains(searchText)
                || (b.FatherName?.ToUpper() ?? "").Contains(searchText)
                || (b.MobileNo ?? "").Contains(searchText)  // MobileNo is string
            );

            LookupSearchList.Clear();
            foreach (ParticipantMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }


        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "ParticipantCode","ParticipantName","FatherName",
                "GroupID","DOB","Gender",
                "MobileNo","Address1","Address2",
                "Area","Country","CompetitionName",
                 "CreatedDate","School","StandardName",
                "AdmissionNo","PhotoNo","CityName","StateName"
            };
        }
        public object GetLookupData()
        {
            return LookupSearchList;
        }
        public string GetPageTitle()
        {
            return "Search Participant Master";
        }
        public async void ItemSelected(object selectedItem)
        {
            ParticipantMasterListViewData data = selectedItem as ParticipantMasterListViewData;
            if (data != null)
            {
                this.ParticipantID = data.ParticipantID;
                this.ParticipantName = data.ParticipantName;
                this.ParticipantCode = data.ParticipantCode;
                this.FatherName = data.FatherName;
                this.Group = (short)data.GroupID;
                this.Dob = (DateTime)data.DOB;
                this.SelectedGender = GenderList.Where(b => b.Value == data.Gender).FirstOrDefault();
                this.MobileNumber = data.MobileNo;
                this.Address1 = data.Address1;
                this.Address2 = data.Address2;
                this.Area = data.Area;
                this.Country = data.Country;
                this.SelectedcompetitionID = competitionID.Where(b => b.CompetitionTypeID == data.CompetitionID).FirstOrDefault();
                this.CreatedDate = data.CreatedDate;
                this.School = data.School;
                this.StandardName = data.StandardName;
                this.AdmissionNo = data.AdmissionNo;
                this.PhotoNo = data.PhotoNo;
                this.SelectedcityID = cityID.Where(b => b.CityID == data.CityID).FirstOrDefault();
                this.SelectedstateID = stateID.Where(b => b.StateID == data.StateID).FirstOrDefault();

                IsEditMode = true;
                await LoadGamesForParticipant(data.ParticipantID);
            }
        }
        public async Task LoadGamesForParticipant(int participantId)
        {
            ParticipantGames.Clear();

            using (var db = SportsAppV2Context.CreateNewContext())
            {
                // Get all linked games for participant
                var lineItems = db.ParticipantGamesLineItemTable
                                  .Where(x => x.ParticipantID == participantId)
                                  .ToList();

                foreach (var item in lineItems)
                {
                    // Fetch Game Name from GameTable
                    var game = db.GameTable
                                 .FirstOrDefault(g => g.GameID == item.GameID);

                    // Add UI model (EntryGameIDData)
                    ParticipantGames.Add(new EntryGameIDData
                    {
                        GameID = item.GameID,
                        GameName = game?.GameName ?? "Unknown",
                        ResultType = game?.ResultType ?? string.Empty,
                        IsManualPosition = game?.IsManualPosition ?? false
                    });
                }
            }
        }


        [RelayCommand]
        public async Task DeleteItem()
        {
            try
            {
                if (ParticipantID == 0)
                {
                    await UIHelper.ShowErrorMessage("No participant selected.");
                    return;
                }

                using (var db = SportsAppV2Context.CreateNewContext())
                {
                    // 🔥 1. Delete foreign key rows FIRST
                    var childRows = db.ParticipantGamesLineItemTable
                                      .Where(x => x.ParticipantID == ParticipantID)
                                      .ToList();

                    if (childRows.Any())
                    {
                        db.ParticipantGamesLineItemTable.RemoveRange(childRows);
                    }

                    // 🔥 2. Now delete participant
                    var entity = await db.ParticipantTable.FindAsync((int)ParticipantID);

                    if (entity == null)
                    {
                        await UIHelper.ShowErrorMessage("Participant not found.");
                        return;
                    }

                    db.ParticipantTable.Remove(entity);

                    await db.SaveChangesAsync();
                    ClearFields();
                }
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
            {
                await UIHelper.ShowErrorMessage("This participant cannot be deleted because it is used in another table.");
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        #endregion
    }
}