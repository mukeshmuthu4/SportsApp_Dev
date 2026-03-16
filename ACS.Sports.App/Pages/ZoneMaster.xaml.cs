using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class ZoneMaster : ACSBasePage
{
	public ZoneMaster(ZoneMasterViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;
    }
    private ZoneMasterViewModel CurrentViewModel { get; set; }
    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void ZoneNameEntry_Completed(object sender, EventArgs e)
    {

    }

    private void ShortNameEntry_Completed(object sender, EventArgs e)
    {

    }
}