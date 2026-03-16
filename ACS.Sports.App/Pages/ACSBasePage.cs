using ACS.Sports.App.Helpers;
using ACS.Sports.App;
//using ACS.Sports.App.ViewModel;
using System.Collections;
using ACS.Sports.App.ViewModel;
using Telerik.Maui.Controls;

namespace ACS.Sports.App.Pages;

public class ACSBasePage : ContentPage
{
    public static ImageSource sharedImageSource = null;

    public ACSBasePage()
    {
        //Shell.SetBackButtonBehavior(this, new BackButtonBehavior()
        //{
        //    IsEnabled = false,
        //    IsVisible = false
        //});
       
        //if (sharedImageSource == null)
        //    sharedImageSource = ImageSource.FromFile("back_ground.png");

        base.BackgroundImageSource = sharedImageSource;
    }

    protected async Task LoadPage(string pageName)
    {
        await Shell.Current.GoToAsync(pageName);
    }

    protected override bool OnBackButtonPressed()
    {
        Navigation.PopAsync();
        //return base.OnBackButtonPressed();

        return true;
    }

    private bool pageAlreadyLoaded = false;
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        Shell.Current.CurrentItem.Title = this.Title;

        try
        {
            if (pageAlreadyLoaded)
                OnPageReappearing();
            else
                OnPageAppearing();
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {
            pageAlreadyLoaded = true;
        }
    }

    protected virtual void OnPageAppearing()
    {

    }

    protected virtual void OnPageReappearing()
    {

    }

    protected void ShowWaitCursor()
    {
        PageViewModel.Current.IsBusy = true;
    }

    protected void HideWaitCursor()
    {
        PageViewModel.Current.IsBusy = false;
    }

    protected virtual void BindPickerValue(Picker picker, IList list)
    {
        picker.ItemsSource = list;

        if ((list != null) && (list.Count == 1))
        {
            picker.SelectedIndex = 0;
        }
    }
    protected virtual async Task BindDataGrid(RadDataGrid dataGrid, IList list, string gridSchemaName)
    {
        //try
        //{
        //    dataGrid.AutoGenerateColumns = false;

        //    if (dataGrid.Columns.Count == 0)
        //    {
        //        //create required columns
        //        var result = await LMSServices.GetGridColumns(gridSchemaName);
        //        if (await UIHelper.IsErrorFound(result))
        //        {
        //            return;
        //        }
        //        else
        //        {
        //            if (result.Items.Count == 0)
        //            {
        //                dataGrid.AutoGenerateColumns = true;
        //            }
        //            else
        //            {
        //                foreach (var item in result.Items)
        //                {
        //                    dataGrid.Columns.Add(new DataGridTextColumn()
        //                    {
        //                        PropertyName = item.SourceColumnName,
        //                        HeaderText = item.ColumnHeader,

        //                        IsVisible = item.IsVisible,
        //                        HeaderStyle = new DataGridColumnHeaderStyle()
        //                        {
        //                            BorderColor = Colors.LightGray,
        //                            BorderThickness = 1,
        //                            //IsOptionsButtonVisible = false,
        //                        }
        //                    });
        //                }
        //            }
        //        }
        //    }

        //    dataGrid.ItemsSource = list;
        //}
        //catch (Exception ex)
        //{
        //    await UIHelper.HandleException(ex);
        //}
    }

}