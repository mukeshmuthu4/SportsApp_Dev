using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class StateMaster : ACSBasePage
{
	public StateMaster(StateMasterViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }
    private StateMasterViewModel CurrentViewModel { get; set; }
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
        stateNameEntry.Focus();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void MaxparticiPerGamePerStateEntry_SelectionChanged(object sender, EventArgs e)
    {
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.StateMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }

    private void StateNameEntry_Completed(object sender, EventArgs e)
    {
        shortNameEntry.Focus();
    }
    private void ShortNameEntry_Completed(object sender, EventArgs e)
    {
        maxparticiPerGamePerStateEntry.Focus();
    }
#endif

}