using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using Telerik.Maui.Controls;
using Windows.Foundation.Metadata;

namespace ACS.Sports.App.Pages;

public partial class SportsSettings : ACSBasePage
{
	public SportsSettings(SportsSettingsViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }
    private SportsSettingsViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;
            CurrentViewModel.LoadData();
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
        CurrentViewModel.LoadData();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    //private void OnComboBoxSelectionChanged(object sender, Telerik.Maui.Controls.ComboBoxSelectionChangedEventArgs e)
    //{
    //    // Call the ViewModel method to update the logic and state
    //    if (BindingContext is SportsSettingsViewModel viewModel)
    //    {
    //        viewModel.CompetitionTypeChanged();
    //    }
    //}

    private async void OnCompetitionTypeSelectionChanged(object sender, Telerik.Maui.Controls.ComboBoxSelectionChangedEventArgs e)
    {
        maxParPerGamesPerDistEntry.Focus();
        //try
        //{
        //    var selectedCompetition = activeCompetitionEntry.SelectedItem as CompetitionIDData;

        //    if (selectedCompetition != null)
        //    {
        //        bool isStateLevelEvent = await ResultHelper.IsStateLevelEventAsync((short)selectedCompetition.CompetitionTypeID);
        //        maxParPerGamesPerDistEntry.IsEnabled = isStateLevelEvent;
        //        CurrentViewModel.IsMaxParticipantsEnabled = isStateLevelEvent;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    await UIHelper.HandleException(ex);
        //}
    }

    private void OnPositionTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = sender as RadEntry;

        if (entry != null)
        {
            if (!int.TryParse(entry.Text, out _))
            {
                entry.Text = string.Empty;
            }
        }
    }
    private void NumberOfGamesEntry_SelectionChanged(object sender, EventArgs e)
    {
        activeCompetitionEntry.Focus();
    }
    private void MaxParPerGamesPerDistEntry_SelectionChanged(object sender, EventArgs e)
    {
        cuttoffDatePicker.Focus();
    }

    private void CutoffDatePicker_DateSelected(object sender, DateChangedEventArgs e)
    {
        // Optional: show next section or confirmation
        // Example: DisplayAlert("Info", "Cutoff date selected.", "OK");
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.SportsSettingsViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif

}