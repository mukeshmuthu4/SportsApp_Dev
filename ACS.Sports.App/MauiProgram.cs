using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.App.Pages.Reports;
using ACS.Sports.App.ViewModel;
using ACS.Sports.App.ViewModel.Entry;
using ACS.Sports.App.ViewModel.Reports;
using ACS.Sports.App.ViewModel.ReportView;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Hosting;
using Syncfusion.Maui.Core.Hosting;
using Telerik.Maui.Controls.Compatibility;
#if WINDOWS
using Microsoft.UI.Xaml.Controls;
#endif
namespace ACS.Sports.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseTelerik()
            .ConfigureSyncfusionCore()
            .UseMauiCommunityToolkit()
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("TelerikFont.ttf", "TelerikFont");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

            });
#if WINDOWS
        EntryHandler.Mapper.AppendToMapping("RemoveUnderlineForDateEntry", (handler, view) =>
        {
            if (handler.PlatformView is TextBox textBox && view is Entry entry && entry.StyleId == "NoUnderlineEntry")
            {
                textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                textBox.BorderBrush = null;
            }
        });
#endif

#if WINDOWS
        builder.Services.AddSingleton(new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        }));
#else
        builder.Services.AddSingleton<HttpClient>();
#endif
#if WINDOWS
        builder.Services.AddSingleton<IPrintService, Platforms.Windows.Services.PrintService>();
#endif

        // Register other services
        //builder.Services.AddSingleton<MainPage>();


        builder.Services.AddSingleton<LoginPage>();
        builder.Services.AddSingleton<ConnectionSetting>();
        builder.Services.AddSingleton<DesktopDashboardPage>();

        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddSingleton<ConnectionSettingViewModel>();
        builder.Services.AddSingleton<AgeGroupMasterViewModel>();
        builder.Services.AddSingleton<CityMasterViewModel>();
        builder.Services.AddSingleton<CompetitionMasterViewModel>();
        builder.Services.AddSingleton<GamesMasterViewModel>();
        builder.Services.AddSingleton<ParticipantMasterViewModel>();
        builder.Services.AddSingleton<ZoneMasterViewModel>();
        builder.Services.AddSingleton<SchoolMasterViewModel>();
        builder.Services.AddSingleton<SportsSettingsViewModel>();
        builder.Services.AddSingleton<StateMasterViewModel>();
        builder.Services.AddSingleton<ResultViewModel>();
        builder.Services.AddSingleton<ParticipantListViewModel>();
        builder.Services.AddSingleton<ReportResultViewModel>();
        builder.Services.AddSingleton<CertificateViewModel>();
        builder.Services.AddSingleton<AllParticipantListViewModel>();
        builder.Services.AddSingleton<DistrictWisePointsListViewModel>();
        builder.Services.AddSingleton<EventStatusViewModel>();
        builder.Services.AddSingleton<ScoreCardViewModel>();
        builder.Services.AddSingleton<DistrictParticipantListViewModel>();
        builder.Services.AddSingleton<DataLookupViewModel>();
        builder.Services.AddSingleton<HeatsReportViewModel>();
        builder.Services.AddSingleton<ImportParticipantsViewModel>();
        builder.Services.AddSingleton<ManageParticipantsViewModel>();
        builder.Services.AddSingleton<ReportPageViewModel>();


        builder.Services.AddTransient<AgeGroupMaster>();
        builder.Services.AddTransient<DataLookupView>();

        builder.Services.AddTransient<GamesMaster>();
        builder.Services.AddTransient<GamesMasterListView>();

        builder.Services.AddTransient<ParticipantMaster>();
        builder.Services.AddTransient<ParticipantMasterListView>();

        builder.Services.AddTransient<CompetitionMaster>();
        builder.Services.AddTransient<CompetitionMasterListView>();

        builder.Services.AddTransient<SportsSettings>();
        builder.Services.AddTransient<CityMaster>();
        builder.Services.AddTransient<CityListView>();

        builder.Services.AddTransient<StateMaster>();
        builder.Services.AddTransient<StateMasterListView>();

        builder.Services.AddTransient<ZoneMaster>();
        builder.Services.AddTransient<StateMasterListView>();

        builder.Services.AddTransient<SchoolMaster>();
        builder.Services.AddTransient<StateMasterListView>();

        builder.Services.AddTransient<ImportParticipants>();
        builder.Services.AddTransient<ManageParticipants>();


        builder.Services.AddTransient<Pages.Entry.Result>();

        builder.Services.AddTransient<Pages.Reports.ParticipantList>();


        builder.Services.AddTransient<Pages.Reports.ReportResult>();
        builder.Services.AddTransient<Pages.Reports.Certificate>();
        builder.Services.AddTransient<Pages.Reports.AllParticipantList>();
        builder.Services.AddTransient<Pages.Reports.DistrictWisePointsList>();
        builder.Services.AddTransient<Pages.Reports.EventStatus>();
        builder.Services.AddTransient<Pages.Reports.ScoreCard>();
        builder.Services.AddTransient<Pages.Reports.DistrictParticipantList>();
        builder.Services.AddTransient<Pages.Reports.HeatsReport>();
        builder.Services.AddTransient<Pages.ReportView.ReportPage>();



#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
