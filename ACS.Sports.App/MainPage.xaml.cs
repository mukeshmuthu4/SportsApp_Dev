using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;

namespace ACS.Sports.App;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
        //this.webView.Source = new HtmlWebViewSource
        //{
        //    Html = @"<HTML><BODY><H1>.NET MAUI</H1><p><a href=" + "viewer.html" + ">next page</a></p></BODY></HTML>"
        //};
    }
    private void ClearAllData()
    {

    }

    private async Task LoadPage(string pageName, string rightsName)
    {
        try
        {
            //if (string.IsNullOrEmpty(rightsName) == false)
            //{
            //    if (UserInfo.HasRight(rightsName))
            //    {

            //    }
            //    else
            //    {
            //        await UIHelper.ShowMessage("Permission Denied");
            //        return;
            //    }
            //}

            ClearAllData();
            await Shell.Current.GoToAsync(pageName);
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }
    private async void ageGroupMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(AgeGroupMaster), "");
    }

    private async void gamesMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(GamesMaster), "");
    }

    private async void participantMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ParticipantMaster), "");
    }
}

