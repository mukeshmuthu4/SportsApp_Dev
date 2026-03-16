using ACS.Sports.App.Helpers;

namespace ACS.Sports.App.Controls;

public partial class ACSBarcodeEntry : ContentView
{

    public event EventHandler BarcodeRead;
    public ACSBarcodeEntry()
    {
        InitializeComponent();

      
    }
    public string Text
    {
        get => barcodeEntry.Text;
        set => barcodeEntry.Text = value;
    }
    public bool ReadOnly
    {
        get => barcodeEntry.IsReadOnly;
        set => barcodeEntry.IsReadOnly = value;
    }

    public string Placeholder
    {
        get => barcodeEntry.Placeholder;
        set => barcodeEntry.Placeholder = value;
    }

    public string ToastMessage { get; set; }

    private async void startBarcodeScanner_Clicked(object sender, EventArgs e)
    {
        try
        {
            //var scanPage = PageCreationHelper.BarcodeScannerPage();
            //scanPage.OnScanResult += (result) =>
            //{
            //    scanPage.IsScanning = false;

            //    Device.BeginInvokeOnMainThread(() =>
            //    {
            //        var format = result?.BarcodeFormat.ToString() ?? string.Empty;
            //        var value = result?.Text ?? string.Empty;

            //        barcodeEntry.Text = value;

            //        //AutoComplete.Text = value;
            //        ProcessBarcodeDataReaded();

            //        Navigation.PopAsync();
            //    });

            //};

            //await Navigation.PushAsync(scanPage);
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }

    private void ProcessBarcodeDataReaded()
    {
        if (!string.IsNullOrWhiteSpace(barcodeEntry.Text))
        {
            barcodeEntry.Text = barcodeEntry.Text.ToUpper();

            BarcodeRead?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BarcodeEntry_Completed(object sender, EventArgs e)
    {
        ProcessBarcodeDataReaded();
    }

    public new bool Focus()
    {
        return barcodeEntry.Focus();
    }

    private void barcodeEntry_Focused(object sender, FocusEventArgs e)
    {
        //if (!string.IsNullOrEmpty(ToastMessage))
        //    ACSCommonService.ShowToastMessage(ToastMessage);
    }

}