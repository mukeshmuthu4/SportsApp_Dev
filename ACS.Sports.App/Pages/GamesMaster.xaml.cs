using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.Master;

namespace ACS.Sports.App.Pages;

public partial class GamesMaster : ACSBasePage
{
	public GamesMaster(GamesMasterViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }
    private GamesMasterViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;

            base.OnPageAppearing();
            gameCodeEntry.Focus();
            if (BindingContext is GamesMasterViewModel vm)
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
        gameCodeEntry.Focus();
        if (BindingContext is GamesMasterViewModel vm)
        {
            vm.LoadData();
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void GameCodeEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = gameCodeEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Game Code must be a valid integer.");
        }
    }

    private async void GameCodeEntry_Focused(object sender, FocusEventArgs e)
    {
        var viewModel = BindingContext as GamesMasterViewModel;
        if (viewModel == null)
            return;

        // Only auto-fetch if no GameCode is entered yet
        if (string.IsNullOrWhiteSpace(viewModel.GameCode))
        {
            try
            {
                string nextCode = await ComboBoxHelper.GetNextGameCodeAsync(); // Your DAL method
                viewModel.GameCode = nextCode;
            }
            catch (Exception ex)
            {
                await UIHelper.ShowErrorMessage("Failed to fetch next Game Code: " + ex.Message);
            }
        }
    }
    private void GameCodeEntry_Completed(object sender, EventArgs e)
    {
        gameNameEntry.Focus();
    }

    private void GameNameEntry_Completed(object sender, EventArgs e)
    {
        resultTypeEntry.Focus();
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.GamesMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif

}