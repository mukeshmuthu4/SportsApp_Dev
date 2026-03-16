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
using Telerik.Reporting.Processing;
using Telerik.Reporting;
using Microsoft.IdentityModel.Tokens;
using ACS.Sports.App.ViewModel.ReportView;
using ACS.Sports.App.Pages.ReportView;

namespace ACS.Sports.App.ViewModel
{
    public partial class DistrictParticipantListViewModel : BaseViewModel
    {
        [ObservableProperty]
        string competition;

        [ObservableProperty]
        DateTime? stateDate;

        [ObservableProperty]
        DateTime? endDate;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        DynamicData selectedReportType;

        [ObservableProperty]
        DynamicData selectedGender;

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<DynamicData> ReportType { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();

        public DistrictParticipantListViewModel()
        {

        }
        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionID();
                await LoadReportType();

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
        private async Task LoadReportType()
        {
            try
            {
                ReportType.Clear();

                var result = await ComboBoxHelper.GetAllReportType();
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

            selectedcompetitionID = null;


            selectedReportType = null;

            StateDate = DateTime.Today;

            EndDate = DateTime.Today;

            base.ClearCurrentModel();
        }
        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionID = null;


            selectedReportType = null;

            StateDate = DateTime.Today;

            EndDate = DateTime.Today;


            ;
        }
        [RelayCommand]
        private async Task ExportToPdf()
        {

            try
            {
                if (selectedReportType == null || string.IsNullOrWhiteSpace(selectedReportType.Value))
                {
                    await UIHelper.ShowErrorMessage("Please select a report type.");
                    return;
                }
                string reportName;
                ReportPageViewModel reportPageViewModel;

                if (SelectedReportType.Value.ToString() == "S")
                {
                    //if (StateDate == null)
                    //{
                    //    await UIHelper.ShowErrorMessage("Select a start date");
                    //    return;
                    //}

                    //if (EndDate == null)
                    //{
                    //    await UIHelper.ShowErrorMessage("Select a end date");
                    //    return;
                    //}
                    StateDate ??= new DateTime(1900, 1, 1);
                    EndDate ??= DateTime.Today;
                    reportName = "DistrictParticipantListReport"; // For Summary report
                    reportPageViewModel = new ReportPageViewModel
                    {
                        SelectedCompetitionTypeID = (short?)(SelectedcompetitionID?.CompetitionTypeID ?? -1),
                        StartDate = StateDate,
                        EndDate = EndDate,
                        ReportName = reportName,
                    };
                  
                }
                else
                {
                    reportName = "AbstractParticipantsCount";  //For detail
                    reportPageViewModel = new ReportPageViewModel
                    {
                        ReportName = reportName,
                        SelectedCompetitionTypeID = (short)(SelectedcompetitionID?.CompetitionTypeID ?? -1),
                    };
                }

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