using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.App.Platforms.Windows.Services;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Model;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class ZoneMasterViewModel : BaseViewModel, ILookupViewModel
    {
        [ObservableProperty]
        int zoneID;

        [ObservableProperty]
        string zoneName;

        [ObservableProperty]
        string zoneshortName;
        public ObservableCollection<ZoneMasterListViewData> NewItemList { get; set; } = new ObservableCollection<ZoneMasterListViewData>();
        public ZoneMasterViewModel()
        {

        }
        [RelayCommand]
        async Task Validation()
        {
            try
            {
                // Check if "stateName" is empty
                if (string.IsNullOrWhiteSpace(ZoneName))
                {
                    await UIHelper.ShowErrorMessage("State Name is required.");
                    return;
                }

                // Check if "shortName" is empty
                if (string.IsNullOrWhiteSpace(zoneshortName))
                {
                    await UIHelper.ShowErrorMessage("Short Name is required.");
                    return;
                }
                if (IsDuplicateZoneName(zoneName))
                {
                    await UIHelper.ShowErrorMessage("Zone Name already exists. Please choose a different Name.");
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
        private bool IsDuplicateZoneName(string zoneName)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.ZoneTable.Any(g => g.ZoneName == ZoneName && g.ZoneID != ZoneID);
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

                ZoneTable mp = new ZoneTable();
                if (IsEditMode)
                {
                    mp = ZoneTable.GetItem(_db, ZoneID);
                    mp.LastModifiedBy = CurrentSessionViewModel.Current.UserID;
                    mp.LastModifiedDateTime = DateTime.Now;
                }
                else
                {
                    _db.Add(mp);
                }
                mp.ZoneName = zoneName;
                mp.ZoneShortName = zoneshortName;
                mp.StatusID = (int)StatusValue.Active;
                mp.CreatedBy = CurrentSessionViewModel.Current.UserID;
                mp.CreatedDateTime = DateTime.Now;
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

            ZoneName = null;

            ZoneshortName = null;


            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            ZoneName = null;

            ZoneshortName = null;

            IsEditMode = false;
        }
        #region Lookup Related items

        public List<ZoneMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<ZoneMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllZoneList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.ZoneName.ToUpper().Contains(searchText)
                                                                     || b.ZoneShortName.ToUpper().Contains(searchText));

            LookupSearchList.Clear();
            foreach (ZoneMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "ZoneName",
                "ZoneShortName"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search Zone Master";
        }

        public void ItemSelected(object selectedItem)
        {
           ZoneMasterListViewData data = selectedItem as ZoneMasterListViewData;
            if (data != null)
            {
                this.ZoneID = data.ZoneID;
                this.ZoneName = data.ZoneName;
                this.ZoneshortName = data.ZoneShortName;


                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is ZoneMasterListViewData State)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.ZoneTable.FindAsync(State.ZoneID);
            //            if (entity != null)
            //            {
            //                db.ZoneTable.Remove(entity);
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
        //[RelayCommand]
        //public async Task PrintStatesAsync()
        //{
        //    var states = await ResultHelper.GetAllStatesWithDisplayAsync();

        //    var filePathCsv = Path.Combine(FileSystem.AppDataDirectory, "StateList.csv");

        //    var sb = new StringBuilder();
        //    sb.AppendLine("StateName,StateShortName,MaxParticipants,StatusID,CreatedBy,CreatedDateTime,LastModifiedBy,LastModifiedDateTime");

        //    foreach (var state in states)
        //    {
        //        sb.AppendLine($"{state.StateName}," +
        //                      $"{state.StateShortName}," +
        //                      $"{state.MaxParticipants}," +
        //                      $"{state.StatusID}," +
        //                      $"{state.CreatedBy}," +
        //                      $"{state.CreatedDateTime.ToString("g", CultureInfo.InvariantCulture)}," +
        //                      $"{state.LastModifiedBy?.ToString() ?? "N/A"}," +
        //                      $"{state.LastModifiedDateTime?.ToString("g", CultureInfo.InvariantCulture) ?? "N/A"}");
        //    }

        //    //// Save the CSV file
        //    //await File.WriteAllTextAsync(filePathCsv, sb.ToString());

        //    //// Open the CSV file
        //    //await Launcher.Default.OpenAsync(new OpenFileRequest("State List (CSV)", new FileResult(filePathCsv)));
        //    string contentToPrint = sb.ToString();
        //    _printService.PrintAsync(contentToPrint);
        //}
        //public ZoneMasterViewModel(IPrintService printService)
        //{
        //    _printService = printService ?? throw new ArgumentNullException(nameof(printService));
        //}

    }
}
