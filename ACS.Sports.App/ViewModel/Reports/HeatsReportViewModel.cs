using ACS.Sports.App.Helpers;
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
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;


namespace ACS.Sports.App.ViewModel.Reports
{
    public partial class HeatsReportViewModel : BaseViewModel
    {
        private bool _isTrialsColumnVisible;
        private bool _isHeatsNoColumnVisible;

        public bool IsTrialsColumnVisible
        {
            get => _isTrialsColumnVisible;
            set
            {
                if (_isTrialsColumnVisible != value)
                {
                    _isTrialsColumnVisible = value;
                    OnPropertyChanged(nameof(IsTrialsColumnVisible));
                }
            }
        }

        public bool IsHeatsNoColumnVisible
        {
            get => _isHeatsNoColumnVisible;
            set
            {
                if (_isHeatsNoColumnVisible != value)
                {
                    _isHeatsNoColumnVisible = value;
                    OnPropertyChanged(nameof(IsHeatsNoColumnVisible));
                }
            }
        }
        private EntryGameIDData _selectedGameID;

        public EntryGameIDData SelectedGameID
        {
            get => _selectedGameID;
            set
            {
                if (_selectedGameID != value)
                {
                    _selectedGameID = value;
                    OnPropertyChanged(nameof(SelectedGameID));

                    // Call method to update columns when selection changes
                    UpdateGridColumns(value?.ResultType);
                }
            }
        }

        [ObservableProperty]
        DateTime eventDate;

        [ObservableProperty]
        DynamicData selectedResultType;

        [ObservableProperty]
        string competitionCode;

        [ObservableProperty]
        string competitionName;

        [ObservableProperty]
        string fatherName;

        [ObservableProperty]
        string participantName; 

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        CompetitionTypeData selectedcompetitionTypeID;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        DynamicData selectedReportFor;

        [ObservableProperty]
        DateTime startDate;

        [ObservableProperty]
        DateTime endDate;

        [ObservableProperty]
        ParticipantMasterCityIDData selectedcityID;

        [ObservableProperty]
        ParticipantMasterStateIDData selectedstateID;

          [ObservableProperty]
        int? position;
        //[ObservableProperty]
        //EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;

        private ObservableCollection<HeatsReportGridView> _heatResults;
        public ObservableCollection<HeatsReportGridView> HeatResults
        {
            get => _heatResults;
            set => SetProperty(ref _heatResults, value);
        }

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();

        public ObservableCollection<DynamicData> ResultType { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public HeatsReportViewModel()
        {
            eventDate = DateTime.Now;
            HeatResults = new ObservableCollection<HeatsReportGridView>();
        }
        public async Task LoadHeatResultsAsync()
        {
            try
            {
                var results = await ResultHelper.GetHeatsReportAsync();

                // Convert HeatsReportGridView to HeatsGridView (if necessary)
                var heatResults = results.Select(r => new HeatsReportGridView
                {
                    ResultID = r.ResultID,
                    ParticipantCode = r.ParticipantCode,
                    ParticipantName = r.ParticipantName,
                    FatherName = r.FatherName,
                    Wind = r.Wind,
                    MSecond = r.MSecond,
                    BipNo = r.BipNo,
                    CertificateNo = r.CertificateNo,
                    Trials = r.Trials,
                    HeatsNo = r.HeatsNo
                }).ToList();

                HeatResults.Clear();
                foreach (var result in heatResults)
                {
                    HeatResults.Add(result);
                }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        protected override async void LoadData()
        {
            try
            {
                await LoadHeatResultsAsync();
                await LoadCompetitionID();
                await LoadGameID();
                await LoadResultType();
                await LoadGenderID();
                await LoadAgeGroupID();
                base.LoadData();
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
                //var selectedGameID = GameID.FirstOrDefault();
                //if (selectedGameID != null)
                //{
                //    var gameResultType = selectedGameID.ResultType; 

                //    UpdateGridColumns(gameResultType); 
                //}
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
        [RelayCommand]

        async Task Validation()
        {
            try
            {
                if (await SaveAsync() == true)
                {
                    await UIHelper.ShowMessage("Save Successfully");

                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }
        }
        private async Task<bool> SaveAsync()
        {
            try
            {
                
                // Handle null or invalid dates properly
                DateTime validEventDate = EventDate == default ? DateTime.Now : EventDate;

                // Ensure date is within SQL Server's valid range
                if (validEventDate < new DateTime(1753, 1, 1) || validEventDate > new DateTime(9999, 12, 31))
                {
                    validEventDate = DateTime.Now; // Use current date as fallback
                }

                // Create a list of heat results to save
                var heatResultsToSave = HeatResults.Select(result => new ResultsTable
                {
                    ResultID = result.ResultID,
                    Wind = result.Wind,
                    MSecond = result.MSecond,
                    BipNo = result.BipNo,
                    CertificateNo = result.CertificateNo,
                    Trials = result.Trials,
                    HeatsNo = result.HeatsNo,
                    EventDate = validEventDate // Use the validated date
                }).ToList();

                // Process each result
                foreach (var result in heatResultsToSave)
                {
                    var existingResult = await _db.ResultsTable
                        .FirstOrDefaultAsync(r => r.ResultID == result.ResultID);

                    if (existingResult != null)
                    {
                        // Update only the fields that should change
                        existingResult.Wind = result.Wind;
                        existingResult.MSecond = result.MSecond;
                        existingResult.BipNo = result.BipNo;
                        existingResult.CertificateNo = result.CertificateNo;
                        existingResult.Trials = result.Trials;
                        existingResult.HeatsNo = result.HeatsNo;
                        existingResult.EventDate = validEventDate;
                    }
                    else
                    {
                        _db.ResultsTable.Add(result);
                    }
                }

                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
                return false;
            }
        }



        protected override void ClearCurrentModel()
        {
            IsEditMode = false;
            ParticipantName = null;
            FatherName = null;
            CompetitionName = null;
            CompetitionCode = null; 
            SelectedResultType = null;
            SelectedGender = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            ParticipantName = null;
            FatherName = null;
            CompetitionName = null;
            CompetitionCode = null;
            SelectedResultType = null;
            SelectedResultType = null;
            SelectedGender = null;
            IsEditMode = false;
        }

        public void ItemSelected(object selectedItem)
        {
            //GamesMasterListViewData data = selectedItem as GamesMasterListViewData;
            //if (data != null)
            //{
            //    this.GameID = data.GameID;
            //    this.GameCode = data.GameCode;
            //    this.GameName = data.GameName;

            //    this.SelectedResultType = ResultType.Where(b => b.Value == data.ResultType).FirstOrDefault();
            //    //this.SelectedResultType = data.ResultType;

            //    IsEditMode = true;
            //}
        }
        private void UpdateGridColumns(string gameResultType)
        {
            if (gameResultType == "D")
            {
                IsTrialsColumnVisible = true;
                IsHeatsNoColumnVisible = false;
            }
            else if (gameResultType == "T")
            {
                IsTrialsColumnVisible = false;
                IsHeatsNoColumnVisible = true;
            }
        }
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {

                // Create a new instance of ReportPageViewModel
                var reportPageViewModel = new ReportPageViewModel
                {
                    SelectedCompetitionTypeID = (short?)SelectedcompetitionTypeID?.CompetitionTypeID ?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                    Gender = SelectedGender?.Value ?? "A",
                    //SelectedCityID = (short?)SelectedcityID?.CityID ?? -1,
                    //Position = Position ?? 1,
                    //SelectedStateID = (short?)SelectedstateID?.StateID ?? -1,
                    //StartDate = StartDate,
                    //EndDate = EndDate,
                    //ReportFor = SelectedReportFor?.Value,
                    ReportName = "HeatsReport",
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
