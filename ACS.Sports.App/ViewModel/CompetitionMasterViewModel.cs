using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL.DBContext;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.App.Models;
using ACS.Sports.DAL.Models;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace ACS.Sports.App.ViewModel
{
    public partial class CompetitionMasterViewModel : BaseViewModel, ILookupViewModel
    {

        [ObservableProperty]
        string competitionCode;

        [ObservableProperty]
        string competitionName;

        [ObservableProperty]
        CompetitionTypeData selectedcompetitionTypeID;

        [ObservableProperty]
        DateTime startDate;

        [ObservableProperty]
        DateTime endDate;

        [ObservableProperty]
        short competitionID;

        [ObservableProperty]
        private string eventOrganizer;

        [ObservableProperty]
        private string eventName;

        [ObservableProperty]
        private string venue;

        [ObservableProperty]
        private string eventDate;

        public ObservableCollection<EntryGameIDData> CompetitionGames { get; set; }
        public ObservableCollection<CompetitionTypeData> competitionTypeID { get; set; } = new ObservableCollection<CompetitionTypeData>();
        public ObservableCollection<CompetitionMasterListViewData> NewItemList { get; set; } = new ObservableCollection<CompetitionMasterListViewData>();
        public ICommand RemoveCommand { get; }
        public async void LoadData()
        {
            try
            {
              
                await LoadCompetitionType();

                base.LoadData();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        public CompetitionMasterViewModel()
        {
            CompetitionGames = new ObservableCollection<EntryGameIDData>();
            RemoveCommand = new Command<EntryGameIDData>(OnRemoveGame);
            startDate = DateTime.Now;
            endDate = DateTime.Now;
        }
        private void OnRemoveGame(EntryGameIDData game)
        {
            var gameToRemove = CompetitionGames.FirstOrDefault(g => g.GameID == game.GameID);
            if (gameToRemove != null)
            {
                CompetitionGames.Remove(gameToRemove);
            }
            else
            {
                UIHelper.ShowErrorMessage("Game not found in ParticipantGames.");
            }
        }


        [RelayCommand]
        async Task Validation()
        {
            try
            {
                if (EventOrganizer == null)
                {
                    await UIHelper.ShowErrorMessage("EventOrganizer is required");
                    return;
                }
                if (EventName == null)
                {
                    await UIHelper.ShowErrorMessage("EventName is required");
                    return;
                }
                if (Venue == null)
                {
                    await UIHelper.ShowErrorMessage("Venue is required");
                    return;
                }
                if (EventDate == null)
                {
                    await UIHelper.ShowErrorMessage("EventDate is required");
                    return;
                }
                if (competitionCode == null)
                {
                    await UIHelper.ShowErrorMessage("Competition Code Required");
                    return;
                }
                if (competitionName == null)
                {
                    await UIHelper.ShowErrorMessage("Competition Name Required");
                    return;
                }
                if (SelectedcompetitionTypeID == null)
                {
                    await UIHelper.ShowErrorMessage("Competition TypeID Name Required");
                    return;
                }
                // Check for special characters and numbers in competition name
                //if (Regex.IsMatch(competitionName, @"[^a-zA-Z\s]"))
                //{
                //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Competition Name");
                //    return;
                //}

                // Check if startDate is past date
                if (startDate.Date < DateTime.Today)
                {
                    await UIHelper.ShowErrorMessage("Start Date cannot be a past date");
                    return;
                }

                // Check if endDate is past date
                if (endDate.Date < DateTime.Today)
                {
                    await UIHelper.ShowErrorMessage("End Date cannot be a past date");
                    return;
                }

                // Check if startDate is after endDate
                if (startDate.Date > endDate.Date)
                {
                    await UIHelper.ShowErrorMessage("Start Date cannot be after End Date");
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
              //SportsAppV2Context obj = new SportsAppV2Context.CreateNewContext();
             
              CompetitionTable mp = new CompetitionTable();
                if (IsEditMode)
                {
                    mp = CompetitionTable.GetItem(_db, CompetitionID);
                }
                else
                {
                    _db.Add(mp);
                }
                mp.CompetitionCode = competitionCode;
                mp.CompetitionName = competitionName;
                mp.CompetitionTypeID = selectedcompetitionTypeID.CompetitionTypeID;
                mp.StartDate = startDate;
                mp.EndDate = endDate;
                mp.EventOrganizer = eventOrganizer;
                mp.EventName = eventName;
                mp.Venue = venue;
                mp.EventDate = eventDate;
                mp.StatusID = (int)StatusValue.Active;
                mp.CreatedBy = CurrentSessionViewModel.Current.UserID;

                _db.SaveChanges();

                return true;
            }
          catch (Exception ex)
          {
              await UIHelper.HandleException(ex);
                return false;
            }
      }

        private async Task LoadCompetitionType()
        {
            try
            {
                competitionTypeID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionType();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                    result.ForEach(competitionTypeID.Add);
                //}
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

       
        protected override void ClearCurrentModel()
        {
            IsEditMode = false;
            CompetitionCode = null;
            CompetitionName = null;
            SelectedcompetitionTypeID = null;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
            CompetitionGames = null;
            CompetitionGames = null;
            EventDate = null;
            EventOrganizer = null;
            Venue = null;
            EventName = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            CompetitionCode = null;
            CompetitionName = null;
            SelectedcompetitionTypeID = null;
            StartDate = DateTime.Today;
            EndDate = DateTime.Today;
            IsEditMode = false;
            CompetitionGames = null;
            EventDate = null;
            EventOrganizer = null;
            Venue = null;
            EventName = null;
        }

        #region Lookup Related items

        public List<CompetitionMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<CompetitionMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllCompetitionList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.CompetitionCode.ToUpper().Contains(searchText)
                                        || b.CompetitionName.ToUpper().Contains(searchText) 
                                        || b.StartDate.ToString().Contains(searchText)
                                        || b.EndDate.ToString().Contains(searchText)
                                        || b.CompetitionTypeID.ToString().Contains(searchText));

            LookupSearchList.Clear();
            foreach (CompetitionMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "CompetitionCode",
                "CompetitionName",
                "StartDate",
                 "EndDate",
                 "EventOrganizer",
                 "EventName",
                 "Venue",
                 "EventDate",
                "CompetitionTypeID"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search Competition Master";
        }

        public void ItemSelected(object selectedItem)
        {
            CompetitionMasterListViewData data = selectedItem as CompetitionMasterListViewData;
            if (data != null)
            {
                this.CompetitionID = data.CompetitionID;
                this.CompetitionCode = data.CompetitionCode;
                this.CompetitionName = data.CompetitionName;
                this.StartDate = data.StartDate;
                this.EndDate = data.EndDate;
                this.EventOrganizer = data.EventOrganizer;
                this.EventName = data.EventName;
                this.Venue = data.Venue;
                this.EventDate = data.EventDate;
                this.SelectedcompetitionTypeID = competitionTypeID.Where(b => b.CompetitionTypeID == data.CompetitionTypeID).FirstOrDefault();
                

                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is CompetitionMasterListViewData Competition)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.CompetitionTable.FindAsync(Competition.CompetitionID);
            //            if (entity != null)
            //            {
            //                db.CompetitionTable.Remove(entity);
            //                await db.SaveChangesAsync();
            //            }
            //            else
            //            {
            //                await UIHelper.ShowErrorMessage("Age Group not found.");
            //            }
            //        }
            //    }
            //    else
            //    {
            //        throw new ArgumentException("Invalid item type for deletion.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    await UIHelper.HandleException(ex);
            //}
        }

        #endregion
    }
}


