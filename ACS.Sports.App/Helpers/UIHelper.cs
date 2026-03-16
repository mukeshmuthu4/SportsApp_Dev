//using ACS.DPWorld.LMS.Models;
//using ACS.LMS.WebApp.Models.Mobile;
using ACS.Sports.App.Models.Mobile;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ACS.Sports.App.Helpers;

    public static class UIHelper
    {
        public async static Task HandleException(Exception ex)
        {
            await ShowErrorMessage(ex.Message);
        }

        public async static Task ShowMessage(string message)
        {
            await Application.Current.MainPage.DisplayAlert("Success Message", message, "Ok");
        }

        public async static Task ShowErrorMessage(string message, string title = "Warning")
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "Ok");
        }

        public async static Task<bool> ConfirmAction(string message)
        {
            return await Application.Current.MainPage.DisplayAlert("Confirm", message, "Yes", "No");
        }

        public async static Task<string> DisplayActionSheet(string message, params string[] buttons)
        {
            return await Application.Current.MainPage.DisplayActionSheet(message, "Cancel", null, buttons);
        }
        public async static Task<string> ShowMessage(string message, params string[] buttons)
        {
            return await Application.Current.MainPage.DisplayActionSheet(message, "Cancel", null, buttons);
        }


    public async static Task<bool> IsErrorFound(BaseResponse se)
    {
        if (se.IsSuccess) return false;

        await ShowErrorMessage(se.Message);
        return true;
    }

    public async static Task HandleServiceError(BaseResponse se)
    {
        await ShowErrorMessage(se.Message);
    }

    public static bool IsForeignKeyError(Exception ex)
    {
        return ex.InnerException?.Message.Contains("FOREIGN KEY") == true;
    }

    //public async static Task<bool> IsErrorFound(BaseResponse se)
    //{
    //    if (se.IsSuccess) return false;

    //    await ShowErrorMessage(se.Message);
    //    return true;
    //}
}

