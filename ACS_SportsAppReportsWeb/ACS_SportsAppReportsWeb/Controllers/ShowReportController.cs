using ACS_SportsAppReportsWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace ACS_SportsAppReportsWeb.Controllers
{
    [Route("ShowReport")]
    public class ShowReportController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly List<Stream> _streams = new List<Stream>();

        public ShowReportController(IWebHostEnvironment env)
        {
            _env = env;
        }

        #region Static Report

        public IActionResult StaticReportIndex(string reportName)
        {
            return View("StaticReportIndex", reportName);
        }
        [HttpGet("ShowStaticReport")]
        public IActionResult ShowStaticReport(IFormCollection request, string reportName)
        {
            ReportModel reportModel = new ReportModel();
            reportModel.ReportName = reportName;

            var queryParams = Request.Query.Keys.Where(b => b.ToUpper().StartsWith("RPARAM_"));
            var postParams = request.Keys.Where(b => b.ToUpper().StartsWith("RPARAM_"));

            foreach (var param in queryParams)
            {
                var paramName = param.Substring("RPARAM_".Length);
                reportModel.ParameterData.Add(new Telerik.Reporting.Parameter(paramName, Request.Query[param]));
            }

            foreach (var param in postParams)
            {
                var paramName = param.Substring("RPARAM_".Length);
                if (!reportModel.ParameterData.Any(b => string.Compare(b.Name, paramName, true) == 0))
                {
                    reportModel.ParameterData.Add(new Telerik.Reporting.Parameter(paramName, request[param]));
                }
            }

            return View("ShowStaticReport", reportModel);
        }
        //public IActionResult ShowStaticReport(IFormCollection request, string reportName)
        //{
        //    ReportModel reportModel = new ReportModel();
        //    reportModel.ReportName = reportName;

        //    // Add query string parameters (no prefix filter)
        //    foreach (var key in Request.Query.Keys)
        //    {
        //        if (!reportModel.ParameterData.Any(p => string.Equals(p.Name, key, StringComparison.OrdinalIgnoreCase)))
        //        {
        //            reportModel.ParameterData.Add(new Telerik.Reporting.Parameter(key, Request.Query[key]));
        //        }
        //    }

        //    // Add form post parameters (no prefix filter)
        //    foreach (var key in request.Keys)
        //    {
        //        if (!reportModel.ParameterData.Any(p => string.Equals(p.Name, key, StringComparison.OrdinalIgnoreCase)))
        //        {
        //            reportModel.ParameterData.Add(new Telerik.Reporting.Parameter(key, request[key]));
        //        }
        //    }

        //    return View("ShowStaticReport", reportModel);
        //}

        #endregion

        #region Export Report to Image (or another format)

        private void ExportToHtml(ReportModel reportModel)
        {
            var report = new Telerik.Reporting.Report();
            //var sqlDataSource = new Telerik.Reporting.SqlDataSource("", "", "", SqlDataSourceCommandType.StoredProcedure);
            var detailSection = new Telerik.Reporting.DetailSection { Height = new Telerik.Reporting.Drawing.Unit(3.0, Telerik.Reporting.Drawing.UnitType.Inch), Name = "detail" };
            report.Items.Add(detailSection);

            var reportProcessor = new Telerik.Reporting.Processing.ReportProcessor();
            var deviceInfo = new System.Collections.Hashtable
            {
                ["OutputFormat"] = "JPEG"
            };

            var reportSource = new Telerik.Reporting.UriReportSource
            {
                Uri = Path.Combine(_env.WebRootPath, "Reports", reportModel.ReportName + ".trdp")
            };

            foreach (var param in reportModel.ParameterData)
            {
                reportSource.Parameters.Add(param.Name, param.Value);
            }

            string documentName = "";
            bool result = reportProcessor.RenderReport("IMAGE", reportSource, deviceInfo, this.CreateStream, out documentName);
            this.CloseStreams();
        }

        private void CloseStreams()
        {
            foreach (var stream in _streams)
            {
                stream.Close();
            }
            _streams.Clear();
        }

        private Stream CreateStream(string name, string extension, System.Text.Encoding encoding, string mimeType)
        {
            var path = Path.Combine(_env.WebRootPath, "ExportFormats");
            var filePath = Path.Combine(path, name + "." + extension);
            var fs = new FileStream(filePath, FileMode.Create);
            _streams.Add(fs);
            return fs;
        }

        #endregion
    }
}