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
    public partial class DistrictWisePointsListViewModel : BaseViewModel
    {
        [ObservableProperty]
        string competition;

        [ObservableProperty]
        string game;

        [ObservableProperty]
        string ageGroup;

        [ObservableProperty]
        DynamicData selectedGender;


        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;

        [ObservableProperty]
        DynamicData selectedResultType;

        [ObservableProperty]
        DynamicData selectedReportType;

        [ObservableProperty]
        DynamicData selectedSortBy;
        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();
        public ObservableCollection<DynamicData> ResultType { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> ReportType { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> SortBy { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();

        public DistrictWisePointsListViewModel()
        {
           
        }

        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionID();
                await LoadGameID();
                await LoadAgeGroupID();
                await LoadSortBy();
                await LoadResultType();
                await LoadReportType();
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
        private async Task LoadSortBy()
        {
            try
            {
                SortBy.Clear();

                var result = await ComboBoxHelper.GetAllSortBy();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(SortBy.Add);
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

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

            selectedSortBy = null;

            selectedReportType = null;

            selectedResultType = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

            selectedSortBy = null;

            selectedReportType = null;

            selectedResultType = null;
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
                    reportName = "DistrictWisePointsListReport";  // For Summary report
                    reportPageViewModel = new ReportPageViewModel
                    {
                        SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                        SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                        SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                        Gender = SelectedGender?.Value ?? "A",
                        ReportType = int.TryParse(selectedReportType?.Value, out var result) ? result : 1,
                        ReportName = reportName,
                    };
                }
                else
                {
                    reportName = "PointsListDetailed"; // For detailed report
                    reportPageViewModel = new ReportPageViewModel
                    {
                        SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                        SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                        SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                        Gender = SelectedGender?.Value ?? "A",
                        ReportName = reportName,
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