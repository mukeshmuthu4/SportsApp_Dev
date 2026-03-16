using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;

namespace ACS.Sports.App.Pages;

public partial class AgeGroupMaster : ACSBasePage
{
	public AgeGroupMaster(AgeGroupMasterViewModel model)
	{
        InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif

        base.BindingContext = CurrentViewModel = model;
    }

    private AgeGroupMasterViewModel CurrentViewModel { get; set; }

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
        ageGroupNameEntry.Focus();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private void StartingAgeEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = startingAgeEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !short.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Starting Age must be a valid number.");
            startingAgeEntry.Text = string.Empty;
        }
    }

    private void EndingAgeEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = endingAgeEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !short.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Ending Age must be a valid number.");
            endingAgeEntry.Text = string.Empty;
        }
    }
    private void MaleLUNEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = maleLUNEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Male LUN must be a valid integer.");
            maleLUNEntry.Text = string.Empty;
        }
    }
    private void FemaleLUNEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var enteredText = femaleLUNEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Female LUN must be a valid integer.");
            femaleLUNEntry.Text = string.Empty;
        }
    }
    private void AgeGroupNameEntry_Completed(object sender, EventArgs e)
    {
        startingAgeEntry.Focus();
    }

    private void StartingAgeEntry_Completed(object sender, EventArgs e)
    {
        endingAgeEntry.Focus();
    }

    private void EndingAgeEntry_Completed(object sender, EventArgs e)
    {
        codePrefixEntry.Focus();
    }

    private void CodePrefixEntry_Completed(object sender, EventArgs e)
    {
        maleLUNEntry.Focus();
    }

    private void MaleLUNEntry_Completed(object sender, EventArgs e)
    {
        femaleLUNEntry.Focus();
    }

    private void FemaleLUNEntry_Completed(object sender, EventArgs e)
    {
        boysLUNEntry.Focus();
        // Optionally trigger SaveCommand if this is the last field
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
            if (BindingContext is ACS.Sports.App.ViewModel.AgeGroupMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }
#endif
    //private void ChildLUNEntry_Completed(object sender, EventArgs e)
    //{

    //}

    //private void ChildLUNEntry_TextChanged(object sender, TextChangedEventArgs e)
    //{
    //    var enteredText = childLUNEntry.Text;
    //    if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
    //    {
    //        UIHelper.ShowErrorMessage("Child LUN must be a valid integer.");
    //        childLUNEntry.Text = string.Empty;
    //    }
    //}

    private void boysLUNEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
       
    }

    private void girlsLUNEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
       
    }

    private void boysLUNEntry_Completed(object sender, EventArgs e)
    {
        var enteredText = boysLUNEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Boys LUN must be a valid integer.");
            boysLUNEntry.Text = string.Empty;
        }
    }

    private void girlsLUNEntry_Completed(object sender, EventArgs e)
    {
        var enteredText = girlsLUNEntry.Text;
        if (!string.IsNullOrEmpty(enteredText) && !int.TryParse(enteredText, out _))
        {
            UIHelper.ShowErrorMessage("Girls LUN must be a valid integer.");
            girlsLUNEntry.Text = string.Empty;
        }
    }
}