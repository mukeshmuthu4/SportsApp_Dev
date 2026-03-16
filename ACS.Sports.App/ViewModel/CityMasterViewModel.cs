using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ACS.Sports.App.ViewModel
{
    public partial class CityMasterViewModel : BaseViewModel, ILookupViewModel
    {
        private readonly IPrintService _printService;

        [ObservableProperty]
        string cityName;

        [ObservableProperty]
        string cityShortName;


        [ObservableProperty]
        int cityID;

        public ObservableCollection<CityMasterListViewData> NewItemList { get; set; } = new ObservableCollection<CityMasterListViewData>();

        public CityMasterViewModel()
        {

        }


        [RelayCommand]
        async Task Validation()
        {
            try
            {
                // Check if "cityName" is empty or null
                if (string.IsNullOrWhiteSpace(cityName))
                {
                    await UIHelper.ShowErrorMessage("City Name is required.");
                    return;
                }
                if (IsDuplicateCityName(cityName))
                {
                    await UIHelper.ShowErrorMessage("city Name already exists. Please choose a different name.");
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
        private bool IsDuplicateCityName(string cityName)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.CityTable.Any(a => a.CityName == cityName && a.CityID != CityID);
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

                CityTable mp = new CityTable();
                if (IsEditMode)
                {
                    mp = CityTable.GetItem(_db, CityID);
                }
                else
                {
                    _db.Add(mp);
                }
                mp.CityName = cityName;
                mp.CityShortName = cityShortName;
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
            CityName = null;
            CityShortName = null;

            base.ClearCurrentModel();
        }


        [RelayCommand]
        public void ClearFields()
        {
            CityName = null;
            CityShortName = null;
            IsEditMode = false;
        }

        #region Lookup Related items

        public List<CityMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<CityMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllCityList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            //searchText = searchText.ToUpper();
            //var filteredItems = LookupSearchList_OriginalData.Where(b =>b.CityId.ToString().Contains(searchText)
            //                                                       ||b.CityNames.ToUpper().Contains(searchText));
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b =>
                b.CityId.ToString().Contains(searchText) ||
                b.CityNames.ToUpper().Contains(searchText) ||
                (b.CityShortNames != null && b.CityShortNames.ToUpper().Contains(searchText))
            );

            LookupSearchList.Clear();
            foreach (CityMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "CityId",
                "CityNames",
                "CityShortNames"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search City Master";
        }

        public void ItemSelected(object selectedItem)
        {
            CityMasterListViewData data = selectedItem as CityMasterListViewData;
            if (data != null)
            {
                this.CityID = data.CityId;
                this.CityName = data.CityNames;
                this.CityShortName = data.CityShortNames;

                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is CityMasterListViewData Cityid)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.CityTable.FindAsync(Cityid.CityId);
            //            if (entity != null)
            //            {
            //                db.CityTable.Remove(entity);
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
        public async Task PrintCitiesAsync()
        {
            var cities = await ResultHelper.GetAllCitiesWithDisplayAsync();

            var filePathCsv = Path.Combine(FileSystem.AppDataDirectory, "CityList.csv");

            var sb = new StringBuilder();
            sb.AppendLine("CityName,CityShortName,StatusID,CreatedBy,CreatedDateTime,LastModifiedBy,LastModifiedDateTime");

            foreach (var city in cities)
            {
                sb.AppendLine($"{city.CityName}," +
                              $"{city.CityShortName}," +
                              $"{city.StatusID}," +
                              $"{city.CreatedBy}," +
                              $"{city.CreatedDateTime.ToString("g", CultureInfo.InvariantCulture)}," +
                              $"{city.LastModifiedBy?.ToString() ?? "N/A"}," +
                              $"{city.LastModifiedDateTime?.ToString("g", CultureInfo.InvariantCulture) ?? "N/A"}");
            }

            //// Save the CSV file
            //await File.WriteAllTextAsync(filePathCsv, sb.ToString());

            //// Open the CSV file
            //await Launcher.Default.OpenAsync(new OpenFileRequest("City List (CSV)", new FileResult(filePathCsv)));
            string contentToPrint = sb.ToString();
            _printService.PrintAsync(contentToPrint);
        }
        public CityMasterViewModel(IPrintService printService)
        {
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));
        }
    }
}