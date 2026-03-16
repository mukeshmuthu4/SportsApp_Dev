
using ACS.Sports.App.Pages;
using ACS.Sports.App.ViewModel;
namespace ACS.Sports.App.Pages;

public partial class DesktopDashboardPage : ACSBasePage
{
	public DesktopDashboardPage()
	{
		InitializeComponent();
       // PageTitle = "Dashboard";
    }

    public DesktopDashboardPage(DashboardViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
    }
    protected override void OnPageReappearing()
    {
        base.OnPageReappearing();

        if (BindingContext is DashboardViewModel vm)
        {
            vm.LoadDashboardData();
        }

        base.Title = "Dashboard";
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();

        base.Title = "Dashboard";
    }
}