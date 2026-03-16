using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class GamesMasterListView : ACSBasePage
{
	public GamesMasterListView(GamesMasterViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;

        ControlHelper.ApplyGridStyles(gameListViewDetailsGrid, true);
    }
    private GamesMasterViewModel CurrentViewModel { get; set; }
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

    private void searchPicker_SuggestionItemSelected(object sender, Telerik.Maui.Controls.AutoComplete.SuggestionItemSelectedEventArgs e)
    {

    }
}