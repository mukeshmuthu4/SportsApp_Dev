using ACS.Sports.App.ViewModel.Reports;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages.Reports;

public partial class HeatsReport : ACSBasePage
{
	public HeatsReport(HeatsReportViewModel model)
	{
		InitializeComponent();
        InitializeComponent();
        base.BindingContext = CurrentViewModel = model;
    }
    private HeatsReportViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
            //GetPageViewModel().Current.IsBusy = true;

            base.OnPageAppearing();
            CurrentViewModel.LoadHeatResultsAsync();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {
            PageViewModel.Current.IsBusy = false;
            //base.IsBusy = false;
        }

        //static global::System.Object GetPageViewModel()
        //{
        //    return PageViewModel;
        //}
    }
    protected override void OnPageReappearing()
    {
        base.OnPageReappearing();
    }
}