using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class DataLookupViewModel : BaseViewModel
    {      
        public DataLookupViewModel()
        {
           
        }

        public static ILookupViewModel CurrentLookupViewModel { get; set; }

        [ObservableProperty]
        string searchText;

        [ObservableProperty]
        ILookupViewModel lookupViewModel;

        [ObservableProperty]
        object lookupList;

        [ObservableProperty]
        object selectedItem;

        partial void OnSearchTextChanged(string value)
        {
            LookupViewModel.FilterLookupData(value);
        }

        partial void OnLookupViewModelChanged(ILookupViewModel value)
        {
            LookupViewModelChanged();
        }

        private async Task LookupViewModelChanged()
        {
            try
            {
                LookupList = LookupViewModel.GetLookupData();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        public override void RefreshData()
        {
            LookupViewModel = CurrentLookupViewModel;

            base.LoadData();
        }

        [RelayCommand]
        async Task ClosePage()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task OpenItem()
        {
            if(SelectedItem == null)
            {
                await UIHelper.ShowMessage("Select a item");
                return;
            }

            LookupViewModel.ItemSelected(SelectedItem);
            await Application.Current.MainPage.Navigation.PopAsync();
        }
        partial void OnSelectedItemChanged(object value)
        {
            DeleteItemCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanDeleteItem))]
        public async Task DeleteItem()
        {
            try
            {
                if (SelectedItem == null)
                    return;

                // Ask for confirmation
                bool confirm = await UIHelper.ConfirmAction("Are you sure you want to delete?");
                if (!confirm)
                    return;

                //await LookupViewModel.DeleteItem(SelectedItem);
                await LookupViewModel.DeleteItem();
                // Refresh the lookup data
                await LookupViewModel.LoadLookupData();

                // Refresh grid
                LookupList = LookupViewModel.GetLookupData();

                SelectedItem = null;
            }
            catch (Exception ex)
            {
                if (UIHelper.IsForeignKeyError(ex))
                    await UIHelper.ShowErrorMessage("Cannot delete participant because related records exist.");
                else
                    await UIHelper.HandleException(ex);
            }
        }

        private bool CanDeleteItem()
        {
            return SelectedItem != null;
        }

    }
}