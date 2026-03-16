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
using System.Xml.Linq;
using System.Text.RegularExpressions;
using ACS.Sports.DAL.Models;
using ACS.Sports.DAL.Master;

namespace ACS.Sports.App.ViewModel
{
    public partial class AgeGroupMasterViewModel : BaseViewModel, ILookupViewModel
    {
        [ObservableProperty]
        int ageGroupID;
        [ObservableProperty]
        string ageGroupName;

        [ObservableProperty]
        short? startingAge;

        [ObservableProperty]
        short? endingAge;

        [ObservableProperty]
        string codePrefix;

        [ObservableProperty]
        short? maleLUN;

        [ObservableProperty]
        short? femaleLUN;

        [ObservableProperty]
        short? boysLUN;

        [ObservableProperty]
        short? girlsLUN;
        public ObservableCollection<AgeGroupListViewData> NewItemList { get; set; } = new ObservableCollection<AgeGroupListViewData>();

        public AgeGroupMasterViewModel()
        {

        }


        [RelayCommand]
        async Task Validation()
        {
            try
            {
                // Check for special characters and numbers in AgeGroupName, CodePrefix, MaleLUN, and FemaleLUN
                //if (Regex.IsMatch(ageGroupName, @"[^a-zA-Z\s]"))
                //{
                //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Age Group Name");
                //    return;
                //}
                if (AgeGroupName == null)
                {
                    await UIHelper.ShowErrorMessage("AgeGroup Name Required");
                    return;
                }
                //if (!Regex.IsMatch(codePrefix, "^[0-9]+$"))
                //{
                //    await UIHelper.ShowErrorMessage("Only numbers are allowed in Code Prefix.");
                //    return;
                //}

                //if (Regex.IsMatch(maleLUN, @"[^a-zA-Z]"))
                //{
                //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Male LUN");
                //    return;
                //}
                //if (Regex.IsMatch(femaleLUN, @"[^a-zA-Z]"))
                //{
                //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Female LUN");
                //    return;
                //}
                //if (!int.TryParse(StartingAge, out _))
                //{
                //    await UIHelper.ShowErrorMessage("Starting Age must be a valid integer");
                //    return;
                //}
                //if (!int.TryParse(endingAge, out _))
                //{
                //    await UIHelper.ShowErrorMessage("Ending Age must be a valid integer");
                //    return;
                //}


                // Check for duplicate AgeGroupName in the database
                if (IsDuplicateAgeGroup(ageGroupName))
                {
                    await UIHelper.ShowErrorMessage("Age Group Name already exists. Please choose a different name.");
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

        private bool IsDuplicateAgeGroup(string ageGroupName)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.AgeGroupTable.Any(a => a.AgeGroupName == ageGroupName && a.AgeGroupID != AgeGroupID);
            }
        }
        private async Task<bool> SaveAsync()
        {
            try
            {
                //SportsAppV2Context obj = new SportsAppV2Context.CreateNewContext();

                AgeGroupTable mp = new AgeGroupTable();
                if (IsEditMode)
                {
                    mp = AgeGroupTable.GetItem(_db, (short)AgeGroupID);
                }
                else
                {
                    _db.Add(mp);
                }
                mp.AgeGroupName = ageGroupName;
                mp.StartAge = (short)startingAge;
                mp.EndAge = (short)endingAge;
                mp.CodePrefix = codePrefix;
                mp.LastUsedNoM = (short)maleLUN;
                mp.LastUsedNoF = (short)femaleLUN;
                //mp.LastUsedNoC = (short)BoysLUN;
                mp.LastUsedNoB = (short)boysLUN;
                mp.LastUsedNoG = (short)girlsLUN;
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

        protected override void ClearCurrentModel()
        {
            IsEditMode = false;

            AgeGroupName = null;
            StartingAge = null;
            EndingAge = null;
            CodePrefix = null;
            MaleLUN = null;
            FemaleLUN = null;
            //ChildLUN = null;
            BoysLUN = null; 
            GirlsLUN = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            AgeGroupName = null;
            StartingAge = null;
            EndingAge = null;
            CodePrefix = null;
            MaleLUN = null;
            FemaleLUN = null;
            //ChildLUN = null;
            BoysLUN = null;
            GirlsLUN = null;

            IsEditMode = false;
        }

        #region Lookup Related items

        public List<AgeGroupListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<AgeGroupListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllAgeGroupList();

            foreach (AgeGroupListViewData data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.AgeGroupName.ToUpper().Contains(searchText)
                                        || b.CodePrefix.ToUpper().Contains(searchText)
                                        || b.StartAge.ToString().Contains(searchText));

            LookupSearchList.Clear();
            foreach (AgeGroupListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "AgeGroupName",
                "StartAge",
                "EndAge",
                "CodePrefix",
                "LastUsedNoM",
                "LastUsedNoF",
                "LastUsedNoB",
                "LastUsedNoG"
                //"LastUsedNoC"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search Age Group Master";
        }

        public void ItemSelected(object selectedItem)
        {
            AgeGroupListViewData data = selectedItem as AgeGroupListViewData;
            if (data != null)
            {
                this.AgeGroupID = data.AgeGroupID;
                this.AgeGroupName = data.AgeGroupName;
                this.StartingAge = data.StartAge;
                this.EndingAge = data.EndAge;
                this.CodePrefix = data.CodePrefix;
                this.MaleLUN = data.LastUsedNoM;
                this.FemaleLUN = data.LastUsedNoF;
                //this.ChildLUN = data.LastUsedNoC;
                this.BoysLUN = data.LastUsedNoB;
                this.GirlsLUN = data.LastUsedNoG;
                //this.SelectedResultType = data.ResultType;

                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is AgeGroupListViewData ageGroup)
            //    {
            //        if (!short.TryParse(ageGroup.AgeGroupID.ToString(), out short ageGroupId))
            //        {
            //            await UIHelper.ShowErrorMessage("Invalid Age Group ID.");
            //            return;
            //        }

            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.AgeGroupTable.FindAsync(ageGroupId);
            //            if (entity != null)
            //            {
            //                db.AgeGroupTable.Remove(entity);
            //                await db.SaveChangesAsync();
            //                await UIHelper.ShowMessage("Age Group deleted successfully.");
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