using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Maui.Views;



namespace ACS.Sports.App.Pages;

public partial class CompetitionMaster : ACSBasePage
{
	public CompetitionMaster(CompetitionMasterViewModel model)
	{
        InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model; 

        //ControlHelper.ApplyGridStyles(competitionMasterDetailsGrid, true);
    }
    private CompetitionMasterViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
           PageViewModel.Current.IsBusy = true;

            base.OnPageAppearing();
            competitionCodeEntry.Focus();
            if (BindingContext is CompetitionMasterViewModel vm)
            {
                vm.LoadData();
            }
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
        competitionCodeEntry.Focus();
        if (BindingContext is CompetitionMasterViewModel vm)
        {
            vm.LoadData();
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private async void OnGridTapped(object sender, EventArgs e)
    {
        var result = await this.ShowPopupAsync(new GamesSearchPage(CurrentViewModel));

        if (result is EntryGameIDData selectedGame)
        {
            AddGameToGrid(selectedGame);
        }
    }
    private async void AddGameToGrid(EntryGameIDData selectedGame)
    {
        if (selectedGame != null && CurrentViewModel.CompetitionGames.Any(g => g.GameID == selectedGame.GameID))
        {
            await UIHelper.ShowErrorMessage("This game has already been added.");
            return;
        }
        CurrentViewModel.CompetitionGames.Add(selectedGame);
    }

    private void CompetitionCodeEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = competitionCodeEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Competition Code must be a valid integer.");
            competitionCodeEntry.Text = e.OldTextValue; 
        }
    }

    private async void CompetitionCodeEntry_Focused(object sender, FocusEventArgs e)
    {
        var vm = this.BindingContext as CompetitionMasterViewModel;
        if (vm != null && string.IsNullOrWhiteSpace(vm.CompetitionCode))
        {
            vm.CompetitionCode = await ComboBoxHelper.GetNextCompetitionCodeAsync();
        }
    }
    private void CompetitionCodeEntry_Completed(object sender, EventArgs e)
    {
        competitionNameEntry.Focus();
    }

    private void CompetitionNameEntry_Completed(object sender, EventArgs e)
    {
        competitionTypeEntry.Focus(); // For RadComboBox, use Focus()
    }

    private void EventOrganizerEntry_Completed(object sender, EventArgs e)
    {
        eventNameEntry.Focus();
    }

    private void EventNameEntry_Completed(object sender, EventArgs e)
    {
        venueEntry.Focus();
    }

    private void VenueEntry_Completed(object sender, EventArgs e)
    {
        eventDatePicker.Focus();
    }

    private void EventDatePickerEntry_Completed(object sender, EventArgs e)
    {
        //var vm = BindingContext as YourViewModel;
        //if (vm?.SaveCommand?.CanExecute(null) == true)
        //    vm.SaveCommand.Execute(null);
    }

#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.CompetitionMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif

}