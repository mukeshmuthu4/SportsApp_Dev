using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel.ReportView;
using static System.Net.WebRequestMethods;

namespace ACS.Sports.App.Pages.ReportView;

public partial class ReportPage : ContentPage
{
    public ReportPage(ReportPageViewModel model)
    {
        InitializeComponent();

        model.LoadReportData();
        string parameterString = string.Join("&", model.Parameters
     .Select(kvp => $"RPARAM_{kvp.Key}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"));

     //string fullUrl = $"http://sports.devappes.com/ShowReport/ShowStaticReport?reportName={model.ReportFileName}&{parameterString}";
     //string fullUrl = $"https://localhost:44375/ShowReport/ShowStaticReport?reportName={model.ReportFileName}&{parameterString}";
     //string fullUrl = $"http://sportsapp.bo.devappes.com/ShowReport/ShowStaticReport?reportName={model.ReportFileName}&{parameterString}";
     //string fullUrl = $"http://192.168.0.4:8097/ShowReport/ShowStaticReport?reportName={model.ReportFileName}&{parameterString}";
     string fullUrl = $"http://www.sportsapp.com:8001/ShowReport/ShowStaticReport?reportName={model.ReportFileName}&{parameterString}";
        ReportWebView.Source = fullUrl;


        base.BindingContext = CurrentViewModel = model;
    }

    //public ReportPage(ReportPageViewModel model)
    //{
    //    InitializeComponent();
    //    model.LoadReportData();
    //    ReportWebView.Source = "https://localhost:7245" + $"/ShowReport/ShowStaticReport?reportName={model.ReportName}&{model.Parameters}";
    //    base.BindingContext = CurrentViewModel = model;
    //    //#if WINDOWS
    //    //        ReportWebView.Navigated += ReportWebView_Navigated;
    //    //#endif
    //}

    private ReportPageViewModel CurrentViewModel { get; set; }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            //if (BindingContext is ReportPageViewModel viewModel)
            //{
            //    viewModel.WebView = ReportWebView;
            //    await viewModel.LoadReportData();
            //}
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", "Failed to load report", "OK");
        }
    }
}
