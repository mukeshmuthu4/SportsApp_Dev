//using ACS.Sports.App.Helpers;
//using ACS.Sports.App.Models;
//using ACS.Sports.App.ViewModel;
//using System.Net;

//namespace ACS.Sports.App.Pages;

//public partial class LoginPage : ContentPage
//{
//    public LoginPage()
//    {
//        InitializeComponent();

//        this.BindingContext = new LoginViewModel();
//    }

//    public LoginPage(LoginViewModel vm)
//    {
//        InitializeComponent();

//        BindingContext = vm;
//    }

//    protected async override void OnAppearing()
//    {

//        try
//        {
//            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
//        }
//        catch (Exception ex)
//        { await UIHelper.HandleException(ex); }

//        try
//        {
//            //versionLabel.Text = ACSAppSettings.GetAppVersionString();
//            //usernameEntry.Text = ACSAppSettings.Username;
//            //passwordEntry.Text = ACSAppSettings.Password;

//            //if (string.IsNullOrEmpty(usernameEntry.Text))
//            //{
//            //    usernameEntry.Text = "admin";
//            //    passwordEntry.Text = "admin";
//            //}
//        }
//        catch (Exception ex)
//        {
//            await UIHelper.HandleException(ex);
//        }

//        base.OnAppearing();
//        //deviceNoLabel.Text = "Device No:" + ACSAppSettings.DeviceIMEI;
//        //buildVerLabel.Text = "Build Version: " + ACSAppSettings.GetAppVersionString();
//    }


//    private async Task LoadLocationDetails()
//    {

//    }

//    private void settingsButton_Clicked(object sender, EventArgs e)
//    {

//    }
//    private void UsernameEntry_Completed(object sender, EventArgs e)
//    {
//        passwordEntry.Focus(); // Move focus to Password field
//    }

//    private void PasswordEntry_Completed(object sender, EventArgs e)
//    {
//        // Assuming you have a Command named "SaveCommand" in your ViewModel
//        var viewModel = BindingContext as LoginViewModel;
//        if (viewModel?.LoginCommand?.CanExecute(null) == true)
//        {
//            viewModel.LoginCommand.Execute(null); // Trigger Save
//        }
//    }

//}
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using System.Net;

namespace ACS.Sports.App.Pages;

public partial class LoginPage : ContentPage
{
    private LoginViewModel vm;

    public LoginPage()
    {
        InitializeComponent();
        vm = new LoginViewModel();
        this.BindingContext = vm;
    }

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        this.BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            if (ACSAppSettings.RememberMeEnabled)
            {
                usernameEntry.Text = ACSAppSettings.Username;
                passwordEntry.Text = ACSAppSettings.Password;
            }
        }
        catch (Exception ex)
        {
            UIHelper.HandleException(ex);
        }

        try
        {
            // Load saved credentials if RememberMe is enabled
            if (ACSAppSettings.RememberMeEnabled)
            {
                vm.Username = ACSAppSettings.Username;
                vm.Password = ACSAppSettings.Password;
                vm.RememberMe = true;
            }
        }
        catch (Exception ex)
        {
            UIHelper.HandleException(ex);
        }
    }

    private void UsernameEntry_Completed(object sender, EventArgs e)
    {
        passwordEntry.Focus();
    }

    private void PasswordEntry_Completed(object sender, EventArgs e)
    {
        if (vm?.LoginCommand?.CanExecute(null) == true)
        {
            vm.LoginCommand.Execute(null);
        }
    }
}
