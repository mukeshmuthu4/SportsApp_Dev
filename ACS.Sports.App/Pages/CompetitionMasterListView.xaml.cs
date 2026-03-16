using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class CompetitionMasterListView : ACSBasePage
{
	public CompetitionMasterListView(CompetitionMasterViewModel model )
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;

        ControlHelper.ApplyGridStyles(competitionMasterViewDetailsGrid, true);
    }
    private CompetitionMasterViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {

          //  PageViewModel.Current.IsBusy = true;
           
            base.OnPageAppearing();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {
           // PageViewModel.Current.IsBusy = false;
            //base.IsBusy = false;
        }
    }
    protected override void OnPageReappearing()
    {
        base.OnPageReappearing();
    }

    private void searchPicker_SuggestionItemSelected(object sender, Telerik.Maui.Controls.AutoComplete.SuggestionItemSelectedEventArgs e)
    {

    }
}