using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class ZoneMasterListView : ACSBasePage
{
	public ZoneMasterListView(ZoneMasterViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;

        ControlHelper.ApplyGridStyles(zoneMasterDetailsGrid, true);
    }
    private ZoneMasterViewModel CurrentViewModel { get; set; }
}