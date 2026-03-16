using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class ManageParticipants : ACSBasePage
{
	public ManageParticipants(ManageParticipantsViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }
    private ManageParticipantsViewModel CurrentViewModel { get; set; }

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
        competitionEntry.Focus();
    }

    private void OnRadioButtonCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton radioButton)
        {
            CurrentViewModel.SelectedOptionType = radioButton.Content.ToString();
        }
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.ManageParticipantsViewModel vm)
            {
                if (vm.GenerateCommand?.CanExecute(null) == true)
                    vm.GenerateCommand.Execute(null);
            }
        });
    }
#endif

}