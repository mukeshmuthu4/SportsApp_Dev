using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using Telerik.Maui.Controls.DataGrid;

namespace ACS.Sports.App.Pages;

public partial class DataLookupView : ACSBasePage
{
	public DataLookupView(DataLookupViewModel model)
	{
		InitializeComponent();
        base.BindingContext = CurrentViewModel = model;

        ControlHelper.ApplyGridStyles(AgeGroupViewDetailsGrid, true);
    }

    private DataLookupViewModel CurrentViewModel { get; set; }
    
    protected async override void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;

            CurrentViewModel.RefreshData();
            AgeGroupViewDetailsGrid.Columns.Clear();

            this.Title = CurrentViewModel.LookupViewModel.GetPageTitle();

            foreach (var col in CurrentViewModel.LookupViewModel.GetLookupDisplayColumns())
            {
                AgeGroupViewDetailsGrid.Columns.Add(new DataGridTextColumn()
                {
                    HeaderText = col,
                    PropertyName = col,
                    CanUserEdit = false
                });
            }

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

    private void AgeGroupViewDetailsGrid_SelectionChanged(object sender, DataGridSelectionChangedEventArgs e)
    {
        if(e.AddedItems.Any())
            CurrentViewModel.SelectedItem = e.AddedItems.FirstOrDefault();
    }

 
}