using ACS.Sports.App.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Reporting.Processing;
using Telerik.Reporting;
using DocumentFormat.OpenXml.Bibliography;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Services;
using ACS.Sports.DAL.DBContext;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using ACS.Sports.DAL.Master;
using System.Globalization;
using System.Collections;
using System.Text.RegularExpressions;
using ACS.Sports.App.Pages.ReportView;
using ACS.Sports.App.Platforms.Windows.Services;
using DocumentFormat.OpenXml.Math;



namespace ACS.Sports.App.ViewModel.ReportView
{
    public partial class ReportPageViewModel : ObservableObject
    {
        private readonly IPrintService _printService;

        [ObservableProperty]
        string? selectedGender;

        [ObservableProperty]
        short? selectedCompetitionTypeID;

        [ObservableProperty]
        short? selectedGameID;

        [ObservableProperty]
        short? selectedAgeGroupID;

        [ObservableProperty]
        short? selectedCityID;

        [ObservableProperty]
        short? selectedStateID;

        [ObservableProperty]
        string? selectedGroupBy;

        [ObservableProperty]
        private int? competitionID;

        [ObservableProperty]
        private short? gameID;

        [ObservableProperty]
        private short? ageGroupID;

        [ObservableProperty]
        private string? gender;

        [ObservableProperty]
        private short? city;

        [ObservableProperty]
        private short? state;

        [ObservableProperty]
        private int? position;

        [ObservableProperty]
        private DateTime? startDate;

        [ObservableProperty]
        private DateTime? endDate;

        [ObservableProperty]
        DateTime? addedAfter;

        [ObservableProperty]
        private int? reportType;

        [ObservableProperty]
        private string? resultType;

        [ObservableProperty]
        private string? reportName;
        [ObservableProperty]
        private string? reportFileName;

        [ObservableProperty]
        private string? reportFor;


        [ObservableProperty]
        private bool? printCertificateNo;


        private string _htmlReportContent;
        public WebView WebView { get; set; }

        //private HtmlWebViewSource _webViewSource;
        //public HtmlWebViewSource WebViewSource
        //{
        //    get => _webViewSource;
        //    set
        //    {
        //        _webViewSource = value;
        //        OnPropertyChanged();
        //    }
        //}
        private HtmlWebViewSource _webViewSource;
        public HtmlWebViewSource WebViewSource
        {
            get => _webViewSource;
            set
            {
                if (_webViewSource != value)
                {
                    _webViewSource = value;
                    OnPropertyChanged(nameof(WebViewSource)); 
                }
            }
        }
        private Dictionary<string, object> _parameters;

        public Dictionary<string, object> Parameters
        {
            get => _parameters;
            set => SetProperty(ref _parameters, value); 
        }

        public ReportPageViewModel()
        {
        }
        public ReportPageViewModel(int competitionID, short gameID, short ageGroupID, string gender, short city, short state, string reportName, IPrintService printService)
        {
            //LoadStaticReportHtml();
            Debug.WriteLine("Default constructor called");
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));
            CompetitionID = competitionID;
            GameID = gameID;
            AgeGroupID = ageGroupID;
            Gender = gender;
            City = city;
            State = state;
            ReportName = reportName;

            SelectedCompetitionTypeID = (short?)competitionID;
            SelectedGameID = gameID;
            SelectedAgeGroupID = ageGroupID;
            SelectedCityID = city;
            SelectedStateID = state;
        }

        public async Task LoadReportData(int pageIndex = 1)
        {
            try
            {
                //var reportPath = GetReportFilePath(ReportName);
                Parameters = CreateParameters();
                string reportFilePath = GetReportFilePath(ReportName);

                //var html = GenerateHtmlReportViewer(reportFilePath, Parameters);

                //WebViewSource = new HtmlWebViewSource
                //{
                //    Html = html
                //};
                //var html = GenerateHtmlReportViewer(reportPath, parameters);

                //var deviceInfo = new Hashtable
                //{
                //    ["StartPage"] = pageIndex,
                //    ["EndPage"] = pageIndex
                //};
                //totalPageCount = await GetTotalPageCountFromReport();
                //OnPropertyChanged(nameof(CurrentPageDisplay));
                //WebViewSource = await GenerateAndLoadReport(reportFilePath, Parameters, deviceInfo);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public Dictionary<string, object> CreateParameters()
        {
            Parameters = new Dictionary<string, object>();

            if (ReportName == "ResultReport")
            {

                Parameters.Add("CompatitionID", (SelectedCompetitionTypeID));
                Parameters.Add("GameID",(SelectedGameID));
                Parameters.Add("AgeGroupID", (SelectedAgeGroupID));
                Parameters.Add("Gender", Gender);
                Parameters.Add("City", SelectedCityID);
                //Parameters.Add("Position", Position);
                Parameters.Add("State", SelectedStateID);
                Parameters.Add("StartDate", StartDate);
                Parameters.Add("EndDate", EndDate);
                Parameters.Add("ReportType", int.Parse(ReportFor));
                //parameters.Add("ReportName", ReportName);
            }
            if (ReportName == "HeatsReport")
            {

                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender);
                //parameters.Add("City", SelectedCityID);
                //parameters.Add("Position", Position);
                //parameters.Add("State", SelectedStateID);
                //parameters.Add("StartDate", StartDate);
                //parameters.Add("EndDate", EndDate);
                //parameters.Add("ReportType", ReportFor);
                //parameters.Add("ReportName", ReportName);
            }
            if (ReportName == "Certificate")
            {

                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender);
                Parameters.Add("ReportType", int.Parse(ResultType));
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "DistrictParticipantListReport")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("StartDate", StartDate);
                Parameters.Add("EndDate", EndDate);
                // parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "DistrictWisePointsListReport")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                Parameters.Add("ReportType", ReportType);
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "PointsListDetailed")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "GetParticipantList")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                Parameters.Add("City", Convert.ToInt32(SelectedCityID));
                Parameters.Add("State", Convert.ToInt32(SelectedStateID));
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "EventStatus")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("ResultType", ResultType?.ToString());
                Parameters.Add("StartDate", StartDate);
                Parameters.Add("EndDate", EndDate);
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "DistanceCard")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "ResultCard")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "ResultCardHP")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "GetAbstractParticipantList(EventParticipant)")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("GameID", Convert.ToInt16(SelectedGameID));
                Parameters.Add("AgeGroupID", Convert.ToInt16(SelectedAgeGroupID));
                Parameters.Add("Gender", Gender?.ToString());
                Parameters.Add("City", Convert.ToInt32(SelectedCityID));
                Parameters.Add("State", Convert.ToInt32(SelectedStateID));
                Parameters.Add("AddedAfter", AddedAfter);
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "AbstractParticipantsCount")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                //parameters.Add("ReportName", ReportName);
            }
            else if (ReportName == "ParticipantCertificate")
            {
                Parameters.Add("CompatitionID", Convert.ToInt16(SelectedCompetitionTypeID));
                Parameters.Add("State", Convert.ToInt16(SelectedStateID));
                //parameters.Add("ReportName", ReportName);
            }
            // parameters["ConnectionStringParameter"] = "data source=acsserver.southindia.cloudapp.azure.com;initial catalog=SportsAppV2;persist security info=True;user id=sa;password=ACS@123;timeout=600000;TrustServerCertificate=true";
            Parameters["ConnectionStringParameter"] = "SportsApplication(New)";
            return Parameters;
        }
        public string GetReportFilePath(string reportName)
        {
            var appDirectory = AppContext.BaseDirectory;

            ReportFileName = "";
            switch (reportName)
            {
                case "ResultReport":
                    ReportFileName = "GetResultDetails.trdp";
                    return ReportFileName;
                case "Certificate":
                    ReportFileName = "GetCertificate.trdp";
                    return ReportFileName;
                case "DistrictParticipantListReport":
                    ReportFileName = "GetDistrictWiseParticipantCount.trdp";
                    return ReportFileName;
                case "DistrictWisePointsListReport":
                    ReportFileName = "GetDistrictWisePointLists.trdp";
                    return ReportFileName;
                case "PointsListDetailed":
                    ReportFileName = "GetPointsListDetailed.trdp";
                    return ReportFileName;
                case "GetParticipantList":
                    ReportFileName = "GetParticipantLists.trdp";
                    return ReportFileName;
                case "EventStatus":
                    ReportFileName = "GetEventStatus.trdp";
                    return ReportFileName;
                case "DistanceCard":
                    ReportFileName = "GetDistanceCard.trdp";
                    return ReportFileName;
                case "ResultCard":
                    ReportFileName = "GetResultCard.trdp";
                    return ReportFileName;
                case "ResultCardHP":
                    ReportFileName = "GetResultCardHP.trdp";
                    return ReportFileName;
                case "GetAbstractParticipantList(EventParticipant)":
                    ReportFileName = "GetAbstractParticipantList(EventParticipant).trdp";
                    return ReportFileName;
                case "AbstractParticipantsCount":
                    ReportFileName = "GetAbstractParticipantCount.trdp";
                    return ReportFileName;
                case "HeatsReport":
                    ReportFileName = "GetHeatsReport.trdp";
                    return ReportFileName;
                case "ParticipantCertificate":
                    ReportFileName = "GetResultParticipantCertificate.trdp";
                    return ReportFileName;
                    //default:
                    //    return string.Empty;
            }
            return ReportFileName;
        }
        //public string GetReportFilePath(string reportName)
        //{
        //    var appDirectory = AppContext.BaseDirectory;

        //    var reportFilePath = "";
        //    switch (reportName)
        //    {
        //        case "ResultReport":
        //            reportFilePath = "GetResultDetails.trdp";
        //            return reportFilePath;
        //        case "Certificate":
        //            reportFilePath = "GetCertificate.trdp";
        //            return reportFilePath;
        //        case "DistrictParticipantListReport":
        //            reportFilePath = "GetDistrictWiseParticipantCount.trdp";
        //            return reportFilePath;
        //        case "DistrictWisePointsListReport":
        //            reportFilePath = "GetDistrictWisePointList.trdp";
        //            return reportFilePath;
        //        case "PointsListDetailed":
        //            reportFilePath = "GetPointsListDetailed.trdp";
        //            return reportFilePath;
        //        case "GetParticipantList":
        //            reportFilePath = "GetParticipantLists.trdp";
        //            return reportFilePath;
        //        case "EventStatus":
        //            reportFilePath = "GetEventStatus.trdp";
        //            return reportFilePath;
        //        case "DistanceCard":
        //            reportFilePath = "GetDistanceCard.trdp";
        //            return reportFilePath;
        //        case "ResultCard":
        //            reportFilePath = "GetResultCard.trdp";
        //            return reportFilePath;
        //        case "GetAbstractParticipantList(EventParticipant)":
        //            reportFilePath = "GetAbstractParticipantList(EventParticipant).trdp";
        //            return reportFilePath;
        //        case "AbstractParticipantsCount":
        //            reportFilePath = "GetAbstractParticipantCount.trdp";
        //            return reportFilePath;
        //        case "HeatsReport":
        //            reportFilePath = "GetHeatsReport.trdp";
        //            return reportFilePath;
        //            //default:
        //            //    return string.Empty;
        //    }
        //    return reportFilePath;
        //}
        //public string GetReportFilePath(string reportName)
        //{
        //    var appDirectory = AppContext.BaseDirectory;

        //    var reportFilePath = "";
        //    switch (reportName)
        //    {
        //        case "ResultReport":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetResultDetails.trdp");
        //            return reportFilePath;
        //        case "Certificate":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetCertificate.trdp");
        //            return reportFilePath;
        //        case "DistrictParticipantListReport":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetDistrictWiseParticipantCount.trdp");
        //            return reportFilePath;
        //        case "DistrictWisePointsListReport":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetDistrictWisePointList.trdp");
        //            return reportFilePath;
        //        case "PointsListDetailed":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetPointsListDetailed.trdp");
        //            return reportFilePath;
        //        case "GetParticipantList":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetParticipantLists.trdp");
        //            return reportFilePath;
        //        case "EventStatus":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetEventStatus.trdp");
        //            return reportFilePath;
        //        case "DistanceCard":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetDistanceCard.trdp");
        //            return reportFilePath;
        //        case "ResultCard":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetResultCard.trdp");
        //            return reportFilePath;
        //        case "GetAbstractParticipantList(EventParticipant)":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetAbstractParticipantList(EventParticipant).trdp");
        //            return reportFilePath;
        //        case "AbstractParticipantsCount":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetAbstractParticipantCount.trdp");
        //            return reportFilePath;
        //        case "HeatsReport":
        //            reportFilePath = Path.Combine(appDirectory, "Report Template", "GetHeatsReport.trdp");
        //            return reportFilePath;
        //            //default:
        //            //    return string.Empty;
        //    }
        //    return reportFilePath;
        //}
        //public async Task<HtmlWebViewSource> GenerateAndLoadReport(string reportPath, Dictionary<string, object> parameters, Hashtable deviceInfo = null)
        //{
        //    try
        //    {
        //        var reportSource = new UriReportSource { Uri = reportPath };  

        //        foreach (var parameter in parameters)
        //        {
        //            reportSource.Parameters.Add(new Telerik.Reporting.Parameter(parameter.Key, parameter.Value));
        //        }

        //        string connectionString = ACSAppSettings.GetConnectionString();
        //        reportSource.Parameters.Add(new Telerik.Reporting.Parameter("ConnectionString", connectionString));

        //        var reportProcessor = new ReportProcessor();
        //        var streams = new Dictionary<string, MemoryStream>();
        //        string mainStreamName = null;
        //        CreateStream createStreamCallback = (name, extension, encoding, mimeType) =>
        //        {
        //            var memoryStream = new MemoryStream();
        //            string streamKey = $"{name}.{extension}";
        //            streams[streamKey] = memoryStream;

        //            if (mainStreamName == null)
        //                mainStreamName = streamKey;

        //            return memoryStream;
        //        };

        //        reportProcessor.RenderReport("HTML5", reportSource, deviceInfo ?? new Hashtable(), createStreamCallback, out string documentName);

        //        if (mainStreamName != null && streams.TryGetValue(mainStreamName, out var reportStream))
        //        {
        //            var webViewSource = new HtmlWebViewSource
        //            {
        //                Html = Encoding.UTF8.GetString(reportStream.ToArray())
        //            };
        //            return webViewSource;
        //        }

        //        return null; // Or handle error appropriately
        //    }
        //    catch (Exception ex)
        //    {
        //        await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        //        return null;
        //    }
        //}


        public async Task<HtmlWebViewSource> GenerateAndLoadReport(string reportFilePath, Dictionary<string, object> parameters, Hashtable deviceInfo = null)
        {
            try
            {
                // Create the ReportSource object
                var reportSource = new UriReportSource
                {
                    Uri = reportFilePath
                };
                foreach (var parameter in parameters)
                {
                    reportSource.Parameters.Add(new Telerik.Reporting.Parameter(parameter.Key, parameter.Value));
                }

                string connectionString = ACSAppSettings.GetConnectionString();
                reportSource.Parameters.Add(new Telerik.Reporting.Parameter("ConnectionString", connectionString));

                var reportProcessor = new ReportProcessor();
                var streams = new Dictionary<string, MemoryStream>();
                string mainStreamName = null;
                CreateStream createStreamCallback = (name, extension, encoding, mimeType) =>
                {
                    var memoryStream = new MemoryStream();
                    string streamKey = $"{name}.{extension}";
                    streams[streamKey] = memoryStream;

                    if (mainStreamName == null)
                        mainStreamName = streamKey;

                    return memoryStream;
                };

                //var deviceInfo = new System.Collections.Hashtable(); 
                //var deviceInfo = new System.Collections.Hashtable
                //{
                //    ["StartPage"] = currentPageIndex,  // 1-based index
                //    ["EndPage"] = currentPageIndex     // Render only one page
                //};

                reportProcessor.RenderReport(
                    "HTML5",
                    reportSource,
                    deviceInfo ?? new Hashtable(),
                    createStreamCallback,
                    out string documentName
                );
                if (mainStreamName != null && streams.TryGetValue(mainStreamName, out MemoryStream mainStream))
                {
                    mainStream.Position = 0;
                    string htmlContent = new StreamReader(mainStream).ReadToEnd();

                    var match = Regex.Match(htmlContent, @"Page\s+\d+\s+of\s+(\d+)", RegexOptions.IgnoreCase);
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int parsedPageCount))
                    {
                        totalPageCount = parsedPageCount;
                    }
                    else
                    {
                        totalPageCount = 0;
                    }

                    string jsScript = @"
            <script>
                function goToFirstPage() {
                    Telerik.Reporting.Viewer.pageIndex = 0;
                    Telerik.Reporting.Viewer.render();
                }

                function goToPreviousPage() {
                    if (Telerik.Reporting.Viewer.pageIndex > 0) {
                        Telerik.Reporting.Viewer.pageIndex--;
                        Telerik.Reporting.Viewer.render();
                    }
                }

                function goToNextPage() {
                    if (Telerik.Reporting.Viewer.pageIndex < Telerik.Reporting.Viewer.pageCount - 1) {
                        Telerik.Reporting.Viewer.pageIndex++;
                        Telerik.Reporting.Viewer.render();
                    }
                }

                function goToLastPage() {
                    Telerik.Reporting.Viewer.pageIndex = Telerik.Reporting.Viewer.pageCount - 1;
                    Telerik.Reporting.Viewer.render();
                }
            </script>";

                    int bodyIndex = htmlContent.IndexOf("</body>");
                    if (bodyIndex != -1)
                    {
                        htmlContent = htmlContent.Insert(bodyIndex, jsScript);
                    }
                    _htmlReportContent = htmlContent;
                    return new HtmlWebViewSource
                    {
                        Html = htmlContent
                    };
                }
                else
                {
                    _htmlReportContent = null;
                    return new HtmlWebViewSource
                    {
                        Html = "<h1>Report generation failed. No main content found.</h1>"
                    };
                }
            }
            catch (Exception ex)
            {
                _htmlReportContent = null;
                return new HtmlWebViewSource
                {
                    Html = "<h1>Failed to load the report. Please try again later.</h1>"
                };
            }
        }
        int currentPageIndex = 1;
        private int totalPageCount = 0;
        public string CurrentPageDisplay => $"Page {currentPageIndex} of {totalPageCount}";


        [RelayCommand]
        public async Task OnNextPageClicked()
        {
            if (currentPageIndex < totalPageCount)
            {
                currentPageIndex++;
                await LoadReportData(currentPageIndex);
                OnPropertyChanged(nameof(CurrentPageDisplay));
            }
        }

        [RelayCommand]
        public async Task OnPreviousPageClicked()
        {
            if (currentPageIndex > 1)
            {
                currentPageIndex--;
                await LoadReportData(currentPageIndex);
                OnPropertyChanged(nameof(CurrentPageDisplay));
            }
        }
        [RelayCommand]
        public async Task OnFirstPageClicked()
        {
            currentPageIndex = 1;
            await LoadReportData(currentPageIndex);
            OnPropertyChanged(nameof(CurrentPageDisplay));
        }

        [RelayCommand]
        public async Task OnLastPageClicked()
        {
            if (totalPageCount > 0)
            {
                currentPageIndex = totalPageCount;
                await LoadReportData(currentPageIndex);
                OnPropertyChanged(nameof(CurrentPageDisplay));
            }
        }
        private async Task<int> GetTotalPageCountFromReport()
        {
            return totalPageCount;
        }

        [RelayCommand]
        public async Task OnPrintClicked()
        {
            string js = "printReport();";
            await ExecuteJavaScriptAsync(js);
        }

        public async Task ExecuteJavaScriptAsync(string js)
        {
            if (WebView != null)
            {
                await WebView.EvaluateJavaScriptAsync(js);
            }
            else
            {
                Debug.WriteLine("WebView is not assigned.");
            }
        }
        //private string SaveHtmlToTempFile(string htmlContent)
        //{
        //    string tempFilePath = Path.Combine(FileSystem.CacheDirectory, "TempReport.html");
        //    File.WriteAllText(tempFilePath, htmlContent);
        //    return tempFilePath;
        //}
        private string SaveHtmlToTempFile(string htmlContent)
        {
            string tempFilePath = Path.Combine(Path.GetTempPath(), $"CombinedReport_{DateTime.Now.Ticks}.html");
            File.WriteAllText(tempFilePath, htmlContent);
            return tempFilePath;
        }

        [RelayCommand]
        public async Task PrintReportsSettingsAsync()
        {
            if (string.IsNullOrWhiteSpace(_htmlReportContent))
            {
                Application.Current.MainPage.DisplayAlert("Error", "No report content to print.", "OK");
                return;
            }

#if WINDOWS
            try
            {

                string path = SaveHtmlToTempFile(_htmlReportContent);
                //await _printService.PrintAsync(_htmlReportContent);
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "msedge.exe", // Or "chrome.exe"
                        Arguments = $"--print-preview \"{path}\"",
                        UseShellExecute = true
                    }
                };
                process.Start();
            }
            catch (Exception ex)
            {
                await UIHelper.ShowErrorMessage("Unable to print");
            }
#else
    Application.Current.MainPage.DisplayAlert("Not Supported", "Printing is only implemented on Windows in this version.", "OK");
#endif
        }
    }
}
//[RelayCommand]
//public async Task PrintReportsSettingsAsync()
//{
//    var reportPath = GetReportFilePath(ReportName);
//    var parameters = CreateParameters();
//    var pagesToPrint = new List<string>();

//    totalPageCount = await GetTotalPageCountFromReport(); // Make sure this returns the actual page count

//    for (int pageIndex = 1; pageIndex <= totalPageCount; pageIndex++)
//    {
//        var deviceInfo = new Hashtable
//        {
//            ["StartPage"] = pageIndex,
//            ["EndPage"] = pageIndex
//        };

//        var source = await GenerateAndLoadReport(reportPath, parameters, deviceInfo);

//        if (source is HtmlWebViewSource htmlSource && !string.IsNullOrWhiteSpace(htmlSource.Html))
//        {
//            pagesToPrint.Add(htmlSource.Html);
//        }
//    }

//    if (pagesToPrint.Count == 0)
//    {
//        Application.Current.MainPage.DisplayAlert("Error", "No pages to print.", "OK");
//        return;
//    }

//    await Print(pagesToPrint);
//}

//public async Task Print(List<string> pagesToPrint)
//{
//    if (string.IsNullOrWhiteSpace(_htmlReportContent))
//    {
//        Application.Current.MainPage.DisplayAlert("Error", "No report content to print.", "OK");
//        return;
//    }

//    if (_printService == null)
//    {
//        Application.Current.MainPage.DisplayAlert("Error", "Print service is not initialized.", "OK");
//        return;
//    }

//    try
//    {
//        string path = SaveHtmlToTempFile(_htmlReportContent);
//        await _printService.PrintAsync(_htmlReportContent);
//    }
//    catch (Exception ex)
//    {
//        await UIHelper.ShowErrorMessage("Unable to print");
//        Console.WriteLine($"Error in printing: {ex.Message}");
//    }
//}
