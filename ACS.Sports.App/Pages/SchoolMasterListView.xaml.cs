using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class SchoolMasterListView : ACSBasePage
{
	public SchoolMasterListView(SchoolMasterViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;

        ControlHelper.ApplyGridStyles(schoolMasterDetailsGrid, true);
    }
    private SchoolMasterViewModel CurrentViewModel { get; set; }
}