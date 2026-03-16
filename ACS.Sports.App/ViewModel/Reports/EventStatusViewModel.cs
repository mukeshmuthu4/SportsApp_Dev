using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACS.Sports.App.ViewModel.ReportView;
using ACS.Sports.App.Pages.ReportView;

namespace ACS.Sports.App.ViewModel
{
    public partial class EventStatusViewModel : BaseViewModel
    {
       

        [ObservableProperty]
        DateTime? startDate;

        [ObservableProperty]
        DateTime? endDate;

        [ObservableProperty]
        CompetitionTypeData selectedcompetitionTypeID;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        DynamicData selectedReportType;
        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();

        public ObservableCollection<CompetitionTypeData> competitionTypeID { get; set; } = new ObservableCollection<CompetitionTypeData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();

        public ObservableCollection<DynamicData> ReportType { get; set; } = new ObservableCollection<DynamicData>();



        public EventStatusViewModel()
        {
           startDate = new DateTime(1900, 1, 1);
            endDate = DateTime.Now;
        }

        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionType();
                await LoadGameID();
                await LoadReportType();
                await LoadCompetitionID();

                base.LoadData();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadCompetitionID()
        {
            try
            {
                competitionID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(competitionID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadCompetitionType()
        {
            try
            {
                competitionTypeID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionType();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(competitionTypeID.Add);
                //}
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadGameID()
        {
            try
            {
                GameID.Clear();

                var result = await ComboBoxHelper.GetAllGameID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(GameID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }

        }
        private async Task LoadReportType()
        {
            try
            {
                ReportType.Clear();

                var result = await ComboBoxHelper.GetAllEventReportType();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(ReportType.Add);
                //}
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        protected override void ClearCurrentModel()
        {

            selectedcompetitionTypeID = null;

            selectedGameID = null;

            selectedReportType = null;

            StartDate = DateTime.Today;

            EndDate = DateTime.Today;

            base.ClearCurrentModel();
        }
        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionTypeID = null;

            selectedGameID = null;

            selectedReportType = null;

            StartDate = DateTime.Today;

            EndDate = DateTime.Today;

            ;
        }
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {

                // Create a new instance of ReportPageViewModel
                var reportPageViewModel = new ReportPageViewModel
                {
                    SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    ResultType = SelectedReportType?.Value,
                    //ResultType = "P",
                    StartDate = StartDate ?? new DateTime(2016, 12, 23),
                    EndDate = EndDate ?? new DateTime(2017, 3, 1),
                    ReportName = "EventStatus",
                };
                var reportPage = new ReportPage(reportPageViewModel);
                reportPage.BindingContext = reportPageViewModel;
                await Shell.Current.Navigation.PushAsync(reportPage);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

    }
}