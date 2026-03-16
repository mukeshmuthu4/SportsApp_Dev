using ACS.Sports.App.Pages;
using ACS.Sports.App.Pages.Reports;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.Model;

namespace ACS.Sports.App;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
        this.BindingContext = CurrentSessionViewModel.Current;

        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(ConnectionSetting), typeof(ConnectionSetting));
        Routing.RegisterRoute(nameof(DesktopDashboardPage), typeof(DesktopDashboardPage));
        Routing.RegisterRoute(nameof(MainMenu), typeof(MainMenu));
        Routing.RegisterRoute(nameof(AgeGroupMaster), typeof(AgeGroupMaster));
        Routing.RegisterRoute(nameof(DataLookupView), typeof(DataLookupView));

        Routing.RegisterRoute(nameof(GamesMaster), typeof(GamesMaster));
        Routing.RegisterRoute(nameof(GamesMasterListView), typeof(GamesMasterListView));

        Routing.RegisterRoute(nameof(ParticipantMaster), typeof(ParticipantMaster));
        Routing.RegisterRoute(nameof(ParticipantMasterListView), typeof(ParticipantMasterListView));

        Routing.RegisterRoute(nameof(CompetitionMaster), typeof(CompetitionMaster));
        Routing.RegisterRoute(nameof(CompetitionMasterListView), typeof(CompetitionMasterListView));

        Routing.RegisterRoute(nameof(SportsSettings), typeof(SportsSettings));
        Routing.RegisterRoute(nameof(CityMaster), typeof(CityMaster));

        Routing.RegisterRoute(nameof(StateMaster), typeof(StateMaster));
        Routing.RegisterRoute(nameof(StateMasterListView), typeof(StateMasterListView));

        //Routing.RegisterRoute(nameof(Pages.Entry.Result), typeof(ResultEntry));

        Routing.RegisterRoute(nameof(ImportParticipants), typeof(ImportParticipants));
        Routing.RegisterRoute(nameof(ManageParticipants), typeof(ManageParticipants));

        Routing.RegisterRoute(nameof(CityListView), typeof(CityListView));

        Routing.RegisterRoute(nameof(ZoneMaster), typeof(ZoneMaster));
        Routing.RegisterRoute(nameof(SchoolMaster), typeof(SchoolMaster));

        Routing.RegisterRoute(nameof(Pages.Entry.Result), typeof(Pages.Entry.Result));

        Routing.RegisterRoute(nameof(Pages.Reports.ParticipantList), typeof(Pages.Reports.ParticipantList));
        Routing.RegisterRoute(nameof(Pages.Reports.ReportResult), typeof(Pages.Reports.ReportResult));
        Routing.RegisterRoute(nameof(Pages.Reports.Certificate), typeof(Pages.Reports.Certificate));
        Routing.RegisterRoute(nameof(Pages.Reports.AllParticipantList), typeof(Pages.Reports.AllParticipantList));
        Routing.RegisterRoute(nameof(Pages.Reports.DistrictWisePointsList), typeof(Pages.Reports.DistrictWisePointsList));
        Routing.RegisterRoute(nameof(Pages.Reports.EventStatus), typeof(Pages.Reports.EventStatus));
        Routing.RegisterRoute(nameof(Pages.Reports.ScoreCard), typeof(Pages.Reports.ScoreCard));
        Routing.RegisterRoute(nameof(Pages.Reports.DistrictParticipantList), typeof(Pages.Reports.DistrictParticipantList));
        Routing.RegisterRoute(nameof(Pages.Reports.HeatsReport), typeof(Pages.Reports.HeatsReport));
        Routing.RegisterRoute(nameof(Pages.ReportView.ReportPage), typeof(Pages.ReportView.ReportPage));

    }
    private async void OnAgeGroupMasterClicked(object sender, EventArgs e) =>
      await Shell.Current.GoToAsync(nameof(AgeGroupMaster));

    private async void OnGamesMasterClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(GamesMaster));

    private async void OnCompetitionMasterClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(CompetitionMaster));

    private async void OnParticipantMasterClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ParticipantMaster));

    private async void OnStateMasterClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(StateMaster));

    private async void OnCityMasterClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(CityMaster));


    // 🔹 Reports Handlers
    private async void OnParticipantListClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ParticipantList));

    private async void OnReportResultClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ReportResult));

    private async void OnCertificateClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(Certificate));

    private async void OnAllParticipantListClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(AllParticipantList));

    private async void OnDistrictWisePointsListClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(DistrictWisePointsList));

    private async void OnDistrictParticipantListClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(DistrictParticipantList));

    private async void OnScoreCardClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ScoreCard));

    private async void OnEventStatusClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(EventStatus));


    // 🔹 Participant Management Handlers
    private async void OnImportParticipantsClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ImportParticipants));

    private async void OnManageParticipantsClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ManageParticipants));

    private async void OnDashboardClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DesktopDashboardPage));
    }

    private async void OnMainMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MainMenu));
    }

    private async void OnResultEntryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Pages.Entry.Result));
    }

    private async void OnZoneMasterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ZoneMaster));
    }

    private async void OnSchoolMasterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SchoolMaster));
    }
}
