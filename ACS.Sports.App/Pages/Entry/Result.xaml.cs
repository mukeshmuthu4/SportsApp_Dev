using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.App.ViewModel.Entry;
using ACS.Sports.DAL.Model;
using System.Collections.Specialized;
using Telerik.Maui.Controls;

namespace ACS.Sports.App.Pages.Entry;

public partial class Result : ACSBasePage
{
    private ResultViewModel CurrentViewModel { get; set; }

    public Result(ResultViewModel model)
    {
        InitializeComponent();
        BindingContext = CurrentViewModel = model;

        // Subscribe to collection changes for FilteredResults
        if (CurrentViewModel.FilteredResults is INotifyCollectionChanged notifyCollection)
        {
            notifyCollection.CollectionChanged += OnFilteredResultsChanged;
        }

#if WINDOWS
        Loaded += OnPageLoaded;
#endif
    }

    protected override async void OnPageAppearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;
            base.OnPageAppearing();
            await CurrentViewModel.LoadDataAsync();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {
            PageViewModel.Current.IsBusy = false;
        }
    }

    protected override async void OnPageReappearing()
    {
        try
        {
            PageViewModel.Current.IsBusy = true;
            base.OnPageReappearing();
            await CurrentViewModel.LoadDataAsync();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {
            PageViewModel.Current.IsBusy = false;
        }
    }

    private async void OnFilteredResultsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        //if (e.Action == NotifyCollectionChangedAction.Replace && e.OldItems != null && e.NewItems != null)
        //{
        //    var oldItem = e.OldItems[0] as ResultEntryGridView;
        //    var newItem = e.NewItems[0] as ResultEntryGridView;
        //    if (oldItem != null && newItem != null && oldItem.ResultID == newItem.ResultID)
        //    {
        //        await CurrentViewModel.UpdateExistingResultAsync(newItem);
        //    }
        //}
    }

    private void OnCompetitionSelectionChanged(object sender, EventArgs e)
    {
        CurrentViewModel.LoadResultsAsync();
    }

    private void OnGameSelectionChanged(object sender, EventArgs e)
    {
        CurrentViewModel.LoadResultsAsync();
    }

    private void OnAgeGroupSelectionChanged(object sender, EventArgs e)
    {
        CurrentViewModel.LoadResultsAsync();
    }

    private void OnGenderSelectionChanged(object sender, EventArgs e)
    {
        CurrentViewModel.LoadResultsAsync();
    }

#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ResultViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }

    private async void OnCommitEdit(object sender, Telerik.Maui.Controls.DataGrid.CurrentCellChangedEventArgs e)
    {
    //    try
    //    {
    //        var grid = sender as RadDataGrid; 
    //        var cellInfo = grid?.CurrentCell;

    //        if (cellInfo?.Item is ResultEntryGridView row)
    //        {
    //            await CurrentViewModel.OnGridCellCommitAsync(row);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine($"Error in OnCommitEdit: {ex.Message}");
    //    }
    }


#endif
}