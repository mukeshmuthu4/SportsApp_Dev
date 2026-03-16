using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class CityMaster : ACSBasePage
{
	public CityMaster(CityMasterViewModel model)
	{
		InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;

    }
    private CityMasterViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;

            base.OnPageAppearing();
            cityShortNameEntry.Focus();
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
        cityShortNameEntry.Focus();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void CityNameEntry_Completed(object sender, EventArgs e)
    {
        cityShortNameEntry.Focus(); 
    }

    private void CityShortNameEntry_Completed(object sender, EventArgs e)
    {
        //var viewModel = BindingContext as YourViewModelClass;
        //if (viewModel?.SaveCommand?.CanExecute(null) == true)
        //{
        //    viewModel.SaveCommand.Execute(null);
        //}
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.CityMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif


}