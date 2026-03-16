using ACS.Sports.App.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class ConnectionSettingViewModel : BaseViewModel
    {
    [ObservableProperty]
        private string serviceUrl = ACSAppSettings.ApplicationURL;

        [RelayCommand]
        async Task SaveSettings()
        {
            var nURL = ServiceUrl;

            if (string.IsNullOrEmpty(nURL))
            {
                await UIHelper.ShowErrorMessage("URL required");
                return;
            }

            if (nURL.EndsWith("/") || nURL.EndsWith("\\"))
                nURL = nURL.Substring(0, nURL.Length - 1);

            ACSAppSettings.ApplicationURL = nURL;
            await UIHelper.ShowMessage("Saved successfully");
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        [RelayCommand]
        async Task TestServerURL()
        {
            var nURL = ServiceUrl;
            if (nURL.EndsWith("/") || nURL.EndsWith("\\"))
                nURL = nURL.Substring(0, nURL.Length - 1);

            if (string.IsNullOrEmpty(nURL))
            {
                await UIHelper.ShowErrorMessage("URL required");
                return;
            }

            var oldURL = ACSAppSettings.ApplicationURL;

            try
            {
                ACSAppSettings.ApplicationURL = nURL;
                await UIHelper.ShowMessage("URL updated successfully");
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
            finally
            {
                ACSAppSettings.ApplicationURL = oldURL;
            }
        }

        public override void RefreshData()
        {
            ServiceUrl = ACSAppSettings.ApplicationURL;

            base.RefreshData();
        }

        protected override void ClearCurrentModel()
        {
            base.ClearCurrentModel();
        }
    }
}
