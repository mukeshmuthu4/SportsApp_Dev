using ACS.Sports.App.Helpers;
using ACS.Sports.App.Models;
using ACS.Sports.App.ViewModel;
using ACS.Sports.App.Models.Mobile;
using Microsoft.Maui.Devices.Sensors;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Web;

namespace ACS.Sports.App.ServiceHelpers;

public class BaseServiceHelper : ContentPage
{
	public BaseServiceHelper()
	{
        var handler = new HttpClientHandler()
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };

        Client = new HttpClient(handler);
        Client.BaseAddress = new Uri($"{ACSAppSettings.ApplicationURL}/");
        //Client.DefaultRequestHeaders.con

        APIServiceName = "MobileAPI";
    }
    public string APIServiceName { get; set; }

    protected HttpClient Client { get; }

    protected string DeviceID
    {
        get
        {
            return ACSAppSettings.DeviceIMEI;
        }
    }

    protected ParameterData[] BasicParameters
    {
        get
        {
            return new ParameterData[]
            {
                new ParameterData() { Name = "deviceID", Value=$"{this.DeviceID}" },
                    new ParameterData() { Name = "appVersion", Value=$"{ACSAppSettings.AppVersion}" },
                    new ParameterData() { Name = "userID", Value=$"{CurrentSessionViewModel.Current.UserID}" },
                    new ParameterData() { Name = "warehouseID", Value=$"{CurrentSessionViewModel.Current.LocationID}" }
            };
        }
    }

    protected async Task<T> GetAsync<T>(string apiMethod, ParameterData[] parameters = null)
    {
        return await GetAsync<T>(apiMethod, true, parameters);
    }

    protected async Task<T> GetAsync<T>(string apiMethod, bool sendBasicParameters = true, ParameterData[] parameters = null)
    {
        var busyEnabledByMe = !ViewModel.PageViewModel.Current.IsBusy;

        try
        {
            ViewModel.PageViewModel.Current.IsBusy = true;

            var requestParameters = "";
            if (sendBasicParameters)
            {
                foreach (var p in this.BasicParameters)
                    requestParameters += $"{p.Name}={HttpUtility.UrlEncode(p.Value)}" + "&";
            }

            if (parameters != null)
            {
                foreach (var p in parameters)
                    requestParameters += $"{p.Name}={HttpUtility.UrlEncode(p.Value)}" + "&";
            }

            var json = await Client.GetAsync($"{APIServiceName}/{apiMethod}?{requestParameters}");
            var res = await json.Content.ReadAsStringAsync();


            if (!json.IsSuccessStatusCode)
                throw new Exception(json.StatusCode.ToString());

            //return json.StatusCode.ToString();
            return await Task.Run(() => JsonConvert.DeserializeObject<T>(res));
        }
        finally
        {
            if (busyEnabledByMe)
                ViewModel.PageViewModel.Current.IsBusy = false;
        }
    }

    protected async Task<T> PostAsync<T>(string apiMethod, BaseRequestData postData, string parameter = "")
    {
        var busyEnabledByMe = !ViewModel.PageViewModel.Current.IsBusy;
        try
        {
            ViewModel.PageViewModel.Current.IsBusy = true;

            var jsonData = JsonConvert.SerializeObject(postData);

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var json = await Client.PostAsync($"{APIServiceName}/{apiMethod}?{parameter}", content);
            var res = await json.Content.ReadAsStringAsync();

            if (!json.IsSuccessStatusCode)
                throw new Exception(json.StatusCode.ToString());

            //return json.StatusCode.ToString();
            return await Task.Run(() => JsonConvert.DeserializeObject<T>(res));
        }
        finally
        {
            if (busyEnabledByMe)
                ViewModel.PageViewModel.Current.IsBusy = false;
        }
    }
}