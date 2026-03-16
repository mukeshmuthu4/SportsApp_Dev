using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class ImportParticipants : ACSBasePage
{
   
    public ImportParticipants(ImportParticipantsViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }
    private ImportParticipantsViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {


            base.OnPageAppearing();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {

            //base.IsBusy = false;
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    protected override void OnPageReappearing()
    {
        base.OnPageReappearing();
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.ImportParticipantsViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif

}