using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.App.Pages.Entry;
using ACS.Sports.App.Pages.Reports;

namespace ACS.Sports.App;

public partial class MainMenu : ContentPage
{
    int count = 0;

    public MainMenu()
    {
        InitializeComponent();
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
        try
        {
            await LoadPage(nameof(ParticipantMaster), "");
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }

    private async void competitionMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(CompetitionMaster), "");
    }

    private async void sportsSettingsButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(SportsSettings), "");
    }

    private async void cityMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(CityMaster), "");
    }

    private async void stateMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(StateMaster), "");
    }

    private async void resultButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(Result), "");
    }

    private async void participantListButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ParticipantList), "");
    }

    private async void reportResultButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ReportResult), "");
    }

    private async void certificateButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(Certificate), "");
    }

    private async void allParticipantListButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(AllParticipantList), "");
    }

    private async void districtWisePointsListButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(DistrictWisePointsList), "");
    }

    private async void eventStatusButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(EventStatus), "");
    }

    private async void scoreCardButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ScoreCard), "");
    }

    private async void districtParticipantListButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(DistrictParticipantList), "");
    }

    private async void HeatsReportButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(HeatsReport), "");
    }

    private async void ImportParticipantsButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ImportParticipants), "");
    }

    private async void ManageParticipantsButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ManageParticipants), "");
    }

    private async void zoneMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(ZoneMaster), "");
    }

    private async void schoolMasterButton_Clicked(object sender, EventArgs e)
    {
        await LoadPage(nameof(SchoolMaster), "");
    }
}

