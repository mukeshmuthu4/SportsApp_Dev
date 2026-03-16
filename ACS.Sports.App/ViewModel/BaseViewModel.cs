using ACS.Sports.App.Helpers;
using ACS.Sports.DAL.DBContext;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class BaseViewModel : ObservableObject
    {
        public bool IsEditMode { get; set; } = false;
        protected SportsAppV2Context _db = SportsAppV2Context.CreateNewContext();

        public BaseViewModel()
        {
            LoadData();
        }

        protected virtual async Task<bool> ValidateEmpty(string text, string label)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                await UIHelper.ShowErrorMessage($"{label} Required");
                return false;
            }

            return true;
        }


        [RelayCommand]
        void ClearModel()
        {
            ClearCurrentModel();
        }

        public virtual void RefreshData()
        {

        }

        protected virtual void LoadData()
        {

        }

        protected virtual void ClearCurrentModel()
        {
            LoadData();
        }
    }
}
