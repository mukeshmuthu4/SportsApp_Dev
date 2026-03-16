using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class ConnectionSetting : ContentPage
{
	public ConnectionSetting(ConnectionSettingViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;
    }
    private ConnectionSettingViewModel CurrentViewModel { get; set; }
    private async void closeButton_Clicked(object sender, EventArgs e)
    {
        await Application.Current.MainPage.Navigation.PopAsync();
    }
}