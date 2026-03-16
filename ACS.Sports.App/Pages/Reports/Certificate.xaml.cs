using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages.Reports;

public partial class Certificate : ACSBasePage
{
	public Certificate(CertificateViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;
    }
    private CertificateViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;

            base.OnPageAppearing();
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
    }
    protected override void OnPageReappearing()
    {
        base.OnPageReappearing();
    }
}