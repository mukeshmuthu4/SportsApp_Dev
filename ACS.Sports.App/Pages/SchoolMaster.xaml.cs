using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class SchoolMaster : ACSBasePage
{
	public SchoolMaster(SchoolMasterViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;
    }
    private SchoolMasterViewModel CurrentViewModel { get; set; }
    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void SchoolNameEntry_Completed(object sender, EventArgs e)
    {

    }

    private void SchoolShortNameEntry_Completed(object sender, EventArgs e)
    {

    }
}