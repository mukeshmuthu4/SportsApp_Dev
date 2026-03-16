using ACS.Sports.App.Pages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class CurrentSessionViewModel : BaseViewModel
    {
        public CurrentSessionViewModel()
        {
            
        }

        static CurrentSessionViewModel currentModel = new CurrentSessionViewModel();
        public static CurrentSessionViewModel Current { get => currentModel; }

		[ObservableProperty]
		string userFullname;

		[ObservableProperty]
        string username;

        public int UserID { get; set; }

        public int LocationID { get; set; }

        [ObservableProperty]
        string usernameString;

        [ObservableProperty]
        DateTime loggedInDateTime;

        [ObservableProperty]
        string loggedInDateTimeString;

        partial void OnUsernameChanged(string oldValue, string newValue)
        {
            UsernameString = $"Welcome {newValue}";
        }

        partial void OnLoggedInDateTimeChanged(DateTime oldValue, DateTime newValue)
        {
          //  LoggedInDateTimeString = $"Logged in at {newValue.ToString("dd/MM/yyyy HH:mm")}";
        }

        [RelayCommand]
        async Task SignOut()
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
        }
    }
}
