//using ACS.Sports.App.Helpers;
//using ACS.Sports.App.Pages;
//using ACS.Sports.App.Models.Mobile;
//using CommunityToolkit.Mvvm.ComponentModel;
//using CommunityToolkit.Mvvm.Input;
//using System.Collections.ObjectModel;
//using ACS.Sports.App.ViewModel;
//using ACS.Sports.DAL.Master;
//using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
//using ACS.Sports.DAL.DBContext;
//using CommunityToolkit.Maui.Views;

//namespace ACS.Sports.App.ViewModel;

//public partial class LoginViewModel : BaseViewModel
//{
//    public LoginViewModel()
//    {

//    }

//    [ObservableProperty]
//    string username;

//    [ObservableProperty]
//    string password;

//    [ObservableProperty]
//    bool rememberMe;

//    [RelayCommand]
//    async Task Login()
//    {
//        try
//        {
//            if (await ValidateEmpty(Username, "Username") == false) return;
//            if (await ValidateEmpty(Password, "Password") == false) return;

//            var validate = ComboBoxHelper.ValidateUser(Username, Password);

//            if (string.Compare(validate, "Success") == 0)
//            {
//                var userDetails = (from b in _db.User_LoginUserTable where b.UserName == username select b).FirstOrDefault();
//                var person = _db.PersonTable.Where(b => b.PersonID == userDetails.UserID).FirstOrDefault();

//                CurrentSessionViewModel.Current.UserFullname = $"{person.PersonFirstName} {person.PersonLastName}";
//                CurrentSessionViewModel.Current.Username = username;
//                CurrentSessionViewModel.Current.LoggedInDateTime = DateTime.Now;
//                CurrentSessionViewModel.Current.UserID = userDetails.UserID;
//                if (RememberMe)
//                {
//                    ACSAppSettings.RememberMeEnabled = true;
//                    ACSAppSettings.Username = this.Username;
//                    ACSAppSettings.Password = this.Password;


//                }
//            }
//            else
//            {
//                await UIHelper.ShowErrorMessage("validation failed for user-" + username);
//                return;
//            }

//            await AppFlyoutHelper.AddFlyoutMenusDetails();
//        }
//        catch (Exception ex)
//        {
//            await UIHelper.HandleException(ex);
//        }
//    }

//    [RelayCommand]
//    async Task Settings()
//    {
//        try
//        {
//            var settingsPasswordPage = new SettingsPassword();
//            var result = await Application.Current.MainPage.ShowPopupAsync(settingsPasswordPage);

//            // Check if the password is correct
//            if (settingsPasswordPage.IsPasswordCorrect)
//            {
//                await Shell.Current.GoToAsync(nameof(ConnectionSetting));
//            }
//        }
//        catch (Exception ex)
//        {
//            await UIHelper.HandleException(ex);
//        }
//    }
//}
using ACS.Sports.App.Helpers;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.DBContext;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Linq;
using ACS.Sports.App.Pages;
using CommunityToolkit.Maui.Views;

namespace ACS.Sports.App.ViewModel;

public partial class LoginViewModel : BaseViewModel
{
    public LoginViewModel()
    {
    }

    [ObservableProperty]
    string username;

    [ObservableProperty]
    string password;

    [ObservableProperty]
    bool rememberMe;

    [RelayCommand]
    async Task Login()
    {
        try
        {
            if (!await ValidateEmpty(Username, "Username")) return;
            if (!await ValidateEmpty(Password, "Password")) return;

            var validate = ComboBoxHelper.ValidateUser(Username, Password);

            if (string.Equals(validate, "Success", StringComparison.OrdinalIgnoreCase))
            {
                var userDetails = _db.User_LoginUserTable.FirstOrDefault(b => b.UserName == Username);
                var person = _db.PersonTable.FirstOrDefault(b => b.PersonID == userDetails.UserID);

                CurrentSessionViewModel.Current.UserFullname = $"{person.PersonFirstName} {person.PersonLastName}";
                CurrentSessionViewModel.Current.Username = Username;
                CurrentSessionViewModel.Current.UserID = userDetails.UserID;
                CurrentSessionViewModel.Current.LoggedInDateTime = DateTime.Now;

                if (RememberMe)
                {
                    ACSAppSettings.RememberMeEnabled = true;
                    ACSAppSettings.Username = Username;
                    ACSAppSettings.Password = Password;
                }
                else
                {
                    ACSAppSettings.RememberMeEnabled = false;
                    ACSAppSettings.Username = "";
                    ACSAppSettings.Password = "";
                }

                await AppFlyoutHelper.AddFlyoutMenusDetails();
            }
            else
            {
                await UIHelper.ShowErrorMessage("Validation failed for user - " + Username);
                return;
            }
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }

    [RelayCommand]
    async Task Settings()
    {
        try
        {
            var settingsPasswordPage = new SettingsPassword();
            var result = await Application.Current.MainPage.ShowPopupAsync(settingsPasswordPage);

            if (settingsPasswordPage.IsPasswordCorrect)
            {
                await Shell.Current.GoToAsync(nameof(ConnectionSetting));
            }
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }
}
