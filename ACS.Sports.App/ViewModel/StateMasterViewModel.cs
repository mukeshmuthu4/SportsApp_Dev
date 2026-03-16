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
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Documents.Fixed.Model.Data;

namespace ACS.Sports.App.ViewModel
{
    public partial class StateMasterViewModel : BaseViewModel, ILookupViewModel
    {
        private readonly IPrintService _printService;

        [ObservableProperty]
        int stateID;

        [ObservableProperty]
        string stateName;

        [ObservableProperty]
        string shortName;

        [ObservableProperty]
        short maxParticiPerGamePerState;

        public ObservableCollection<StateMasterListViewData> NewItemList { get; set; } = new ObservableCollection<StateMasterListViewData>();
        public StateMasterViewModel()
        {
           
        }
        public List<string> MaxParticipant { get; set; } = new List<String>() { "1", "2", "3", "4", "5","10","15","20","25" };

        [RelayCommand]
        async Task Validation()
        {
            try
            {
                // Check if "stateName" is empty
                if (string.IsNullOrWhiteSpace(stateName))
                {
                    await UIHelper.ShowErrorMessage("State Name is required.");
                    return;
                }

                // Check if "shortName" is empty
                if (string.IsNullOrWhiteSpace(shortName))
                {
                    await UIHelper.ShowErrorMessage("Short Name is required.");
                    return;
                }

                if (MaxParticipant == null)
                {
                    await UIHelper.ShowErrorMessage("Max Participants Per Game Per State Required");
                    return;
                }
                if (IsDuplicateStateName(stateName))
                {
                    await UIHelper.ShowErrorMessage("State Name already exists. Please choose a different Name.");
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
        //private bool IsDuplicateGameCode(string gameCode)
        //{
        //    using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
        //    {
        //        return db.GameTable.Any(g => g.GameCode == gameCode && g.GameID != GameID);
        //    }
        //}
        private bool IsDuplicateStateName(string stateName)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.StateTable.Any(g => g.StateName == stateName && g.StateID != StateID);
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
               
                StateTable mp = new StateTable();
                if (IsEditMode)
                {
                    mp = StateTable.GetItem(_db, StateID);
                }
                else
                {
                    _db.Add(mp);
                }
                mp.StateName = stateName;
                mp.StateShortName = shortName;
                mp.MaxParticipants =(byte)maxParticiPerGamePerState;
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
       
        protected override void ClearCurrentModel()
        {
            IsEditMode = false;

            StateName = null;

            ShortName = null;

            MaxParticiPerGamePerState = 0;


            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            StateName = null;

            ShortName = null;

            MaxParticiPerGamePerState = 0;

            IsEditMode = false;
        }

        #region Lookup Related items

        public List<StateMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<StateMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllStateList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.StateName.ToUpper().Contains(searchText)
                                                                     || b.StateShortName.ToUpper().Contains(searchText)
                                                                      || b.MaxParticipants.ToString().Contains(searchText));

            LookupSearchList.Clear();
            foreach (StateMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "StateName",
                "StateShortName",
                "MaxParticipants"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search State Master";
        }

        public void ItemSelected(object selectedItem)
        {
            StateMasterListViewData data = selectedItem as StateMasterListViewData;
            if (data != null)
            {
                this.StateID = data.StateID;
                this.StateName = data.StateName;
                this.ShortName = data.StateShortName;
                this.MaxParticiPerGamePerState = data.MaxParticipants;

               
                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is StateMasterListViewData State)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.StateTable.FindAsync(State.StateID);
            //            if (entity != null)
            //            {
            //                db.StateTable.Remove(entity);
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
        [RelayCommand]
        public async Task PrintStatesAsync()
        {
            var states = await ResultHelper.GetAllStatesWithDisplayAsync();

            var filePathCsv = Path.Combine(FileSystem.AppDataDirectory, "StateList.csv");

            var sb = new StringBuilder();
            sb.AppendLine("StateName,StateShortName,MaxParticipants,StatusID,CreatedBy,CreatedDateTime,LastModifiedBy,LastModifiedDateTime");

            foreach (var state in states)
            {
                sb.AppendLine($"{state.StateName}," +
                              $"{state.StateShortName}," +
                              $"{state.MaxParticipants}," +
                              $"{state.StatusID}," +
                              $"{state.CreatedBy}," +
                              $"{state.CreatedDateTime.ToString("g", CultureInfo.InvariantCulture)}," +
                              $"{state.LastModifiedBy?.ToString() ?? "N/A"}," +
                              $"{state.LastModifiedDateTime?.ToString("g", CultureInfo.InvariantCulture) ?? "N/A"}");
            }

            //// Save the CSV file
            //await File.WriteAllTextAsync(filePathCsv, sb.ToString());

            //// Open the CSV file
            //await Launcher.Default.OpenAsync(new OpenFileRequest("State List (CSV)", new FileResult(filePathCsv)));
            string contentToPrint = sb.ToString();
            _printService.PrintAsync(contentToPrint);
        }
        public StateMasterViewModel(IPrintService printService)
        {
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));
        }

    }
}