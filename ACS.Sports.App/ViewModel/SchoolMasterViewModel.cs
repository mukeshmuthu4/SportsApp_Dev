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
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class SchoolMasterViewModel : BaseViewModel,ILookupViewModel
    {
        [ObservableProperty]
        int schoolID;

        [ObservableProperty]
        string schoolName;

        [ObservableProperty]
        string zoneName;

        //[ObservableProperty]
        //int zoneID;

        [ObservableProperty]
        ZoneIDData selectedZone;

        [ObservableProperty]
        string schoolshortName;
        public ObservableCollection<ZoneMasterListViewData> NewItemList { get; set; } = new ObservableCollection<ZoneMasterListViewData>();
        public ObservableCollection<ZoneIDData> zoneID { get; set; } = new ObservableCollection<ZoneIDData>();

        public SchoolMasterViewModel()
        {
            LoadData();
        }
        public async void LoadData()
        {
            try
            {
                await LoadZoneID();

                base.LoadData();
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

        [RelayCommand]
        async Task Validation()
        {
            try
            {
                if (SelectedZone?.ZoneID == null)
                {
                    await UIHelper.ShowErrorMessage("Zone is required.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(schoolName))
                {
                    await UIHelper.ShowErrorMessage("School Name is required.");
                    return;
                }

                // Check if "shortName" is empty
                if (string.IsNullOrWhiteSpace(schoolshortName))
                {
                    await UIHelper.ShowErrorMessage("Short Name is required.");
                    return;
                }
                if (IsDuplicateschoolName(schoolName))
                {
                    await UIHelper.ShowErrorMessage("School Name already exists. Please choose a different Name.");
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
        private bool IsDuplicateschoolName(string schoolName)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.SchoolTable.Any(g => g.SchoolName == SchoolName && g.SchoolID != SchoolID);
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

                SchoolTable mp = new SchoolTable();
                if (IsEditMode)
                {
                    mp = SchoolTable.GetItem(_db, SchoolID);
                    mp.LastModifiedBy = CurrentSessionViewModel.Current.UserID;
                    mp.LastModifiedDateTime = DateTime.Now;
                }
                else
                {
                    _db.Add(mp);
                }
                mp.ZoneID = SelectedZone.ZoneID;
                mp.SchoolName = SchoolName;
                mp.SchoolShortName = SchoolshortName;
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

            SchoolName = null;

            SchoolshortName = null;

            SelectedZone = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            SchoolName = null;

            SchoolshortName = null;

            SelectedZone = null;
            IsEditMode = false;
        }
        #region Lookup Related items

        public List<SchoolMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<SchoolMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllSchoolList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.SchoolName.ToUpper().Contains(searchText)
                                                                     || b.SchoolShortName.ToUpper().Contains(searchText)
                                                                     || b.ZoneName.ToUpper().Contains(searchText));

            LookupSearchList.Clear();
            foreach (SchoolMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "ZoneName",
                "SchoolName",
                "SchoolShortName"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search School Master";
        }

        public void ItemSelected(object selectedItem)
        {
            SchoolMasterListViewData data = selectedItem as SchoolMasterListViewData;
            if (data != null)
            {
                this.SchoolID = data.SchoolID;
                this.SelectedZone = zoneID.FirstOrDefault(z => z.ZoneName == data.ZoneName);
                this.SchoolName = data.SchoolName;
                this.SchoolshortName = data.SchoolShortName;


                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is SchoolMasterListViewData State)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.SchoolTable.FindAsync(State.SchoolID);
            //            if (entity != null)
            //            {
            //                db.SchoolTable.Remove(entity);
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
