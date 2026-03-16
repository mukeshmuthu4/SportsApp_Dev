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
using ACS.Sports.DAL.DBModel;
using Microsoft.EntityFrameworkCore;
using ACS.Sports.DAL.DBContext;
using Telerik.Reporting.Processing;
using Telerik.Reporting;
using ACS.Sports.App.ViewModel.ReportView;
using ACS.Sports.App.Pages.ReportView;
using Microsoft.Maui.Controls;

namespace ACS.Sports.App.ViewModel
{
    public partial class ReportResultViewModel : BaseViewModel
    {
        //[ObservableProperty]
        //DateTime selectedEndDate;

        //[ObservableProperty]
        //DateTime selectedStartDate;

        [ObservableProperty]
        int? position;

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        DateTime startDate;

        [ObservableProperty]
        DateTime endDate;

        [ObservableProperty]
        bool printCertificateNo;


        [ObservableProperty]
        CompetitionTypeData selectedcompetitionTypeID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;


        [ObservableProperty]
        ParticipantMasterCityIDData selectedcityID;

        [ObservableProperty]
        ParticipantMasterStateIDData selectedstateID;

        [ObservableProperty]
        DynamicData selectedReportFor;

        [ObservableProperty]
        DynamicData selectedResultType;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;
        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();

        public ObservableCollection<ParticipantMasterCityIDData> cityID { get; set; } = new ObservableCollection<ParticipantMasterCityIDData>();

        public ObservableCollection<ParticipantMasterStateIDData> stateID { get; set; } = new ObservableCollection<ParticipantMasterStateIDData>();

        public ObservableCollection<DynamicData> ReportFor { get; set; } = new ObservableCollection<DynamicData>();

        public ObservableCollection<DynamicData> ResultType { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        private readonly SportsAppV2Context _dbContext;
        private ObservableCollection<ResultsTable> Results;
        public ReportResultViewModel()
        {
            _dbContext = SportsAppV2Context.CreateNewContext();
            LoadResults();
            StartDate = new DateTime(1900, 1, 1);
            EndDate = DateTime.Today;
        }

        [RelayCommand]
        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionID();
                await LoadGameID();
                await LoadAgeGroupID();
                await LoadonCityID();
                await LoadonStateID();
                await LoadonReportFor();
                await LoadResultType();
                await LoadGenderID();

                base.LoadData();
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadGenderID()
        {
            try
            {
                GenderList.Clear();

                var result = await ComboBoxHelper.GetAllGender();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(GenderList.Add);
                // }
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
        //private async Task LoadCompetitionType()
        //{
        //    try
        //    {
        //        competitionTypeID.Clear();

        //        var result = await ComboBoxHelper.GetAllCompetitionType();
        //        //if ( UIHelper.IsErrorFound(result))
        //        //{

        //        //}
        //        //else
        //        //{
        //        result.ForEach(competitionTypeID.Add);
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        await UIHelper.HandleException(ex);
        //    }
        //}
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
        private async Task LoadAgeGroupID()
        {
            try
            {
                AgeGroupID.Clear();

                var result = await ComboBoxHelper.GetAllAgeGroupID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(AgeGroupID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        private async Task LoadonCityID()
        {
            try
            {
                cityID.Clear();

                var result = await ComboBoxHelper.GetAllCityID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(cityID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadonStateID()
        {
            try
            {
                stateID.Clear();

                var result = await ComboBoxHelper.GetAllStateID();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(stateID.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadonReportFor()
        {
            try
            {
                ReportFor.Clear();

                var result = await ComboBoxHelper.GetAllReportFor();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(ReportFor.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task LoadResultType()
        {
            try
            {
                ResultType.Clear();

                var result = await ComboBoxHelper.GetAllResultType();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(ResultType.Add);
                // }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }

        protected override void ClearCurrentModel()
        {

            SelectedcompetitionTypeID = null;

            SelectedGameID = null;

            SelectedAgeGroupID = null;

            SelectedGender = null;

            SelectedcityID = null;

            SelectedstateID = null;

            StartDate = DateTime.Today;

            EndDate = DateTime.Today;

            SelectedReportFor = null;

            SelectedResultType = null;

            base.ClearCurrentModel();
        }
        [RelayCommand]
        public void ClearFilters()
        {
            SelectedcompetitionTypeID = null;

            SelectedGameID = null;

            SelectedAgeGroupID = null;

            SelectedGender = null;

            SelectedcityID = null;

            SelectedstateID = null;

            StartDate = DateTime.Today;

            EndDate = DateTime.Today;

            SelectedReportFor = null;

            SelectedResultType = null;
        }
        //private async Task LoadResults()
        //{
        //    var data = await GetResults();
        //    Results = new ObservableCollection<ResultsTable>(data);
        //}

        //private async Task<List<ResultsTable>> GetResults()
        //{
        //    return await Task.Run(() =>
        //    {
        //        return _dbContext.ResultsTable
        //            .Select(r => new ResultsTable
        //            {
        //                ResultID = r.ResultID,
        //                ParticipantID = r.ParticipantID,
        //                CompatitionID = r.CompatitionID,
        //                Position = r.Position,
        //                BipNo = r.BipNo,
        //                AgeGroupID = r.AgeGroupID
        //            }).ToList();
        //    });
        //}
        private async Task LoadResults()
        {
            //var data = await GetResults();
            //Results = new ObservableCollection<ResultsTable>(data);
        }

        [RelayCommand]
        private async Task ExportToPdf()
        {

            try
            {
                if (StartDate == null)
                {
                    await UIHelper.ShowErrorMessage("Please select a Start Date.", "OK");
                    return;
                }

                if (EndDate == null)
                {
                    await UIHelper.ShowErrorMessage("Please select an End Date.", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedReportFor?.Value))
                {
                    await UIHelper.ShowErrorMessage("Please select a Report For value.", "OK");
                    return;
                }
                // Create a new instance of ReportPageViewModel
                var reportPageViewModel = new ReportPageViewModel
                {

                    SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                    Gender = SelectedGender?.Value ?? "A",
                    SelectedCityID = (short?)SelectedcityID?.CityID ?? -1,
                    SelectedStateID = (short?)SelectedstateID?.StateID ?? -1,
                    StartDate = StartDate,
                    EndDate = EndDate,
                    PrintCertificateNo = PrintCertificateNo,
                    ReportFor = SelectedReportFor?.Value,
                    ReportName = "ResultReport",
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