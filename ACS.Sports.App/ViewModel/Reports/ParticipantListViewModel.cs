using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
//using iTextSharp.text;
//using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using MauiColors = Microsoft.Maui.Graphics.Colors;
using Telerik.Reporting.Processing;
using Telerik.Reporting;
using ACS.Sports.App.ViewModel.Reports;  
using ACS.Sports.App.Pages.Reports;
using ACS.Sports.App.ViewModel.ReportView;
using ACS.Sports.App.Pages.ReportView;


namespace ACS.Sports.App.ViewModel
{
    public partial class ParticipantListViewModel : BaseViewModel
    {

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;

        [ObservableProperty]
        ParticipantMasterCityIDData selectedcityID;

        [ObservableProperty]
        ParticipantMasterStateIDData selectedstateID;

        [ObservableProperty]
        DynamicData selectedGroupBy;
        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();

        public ObservableCollection<ParticipantMasterCityIDData> cityID { get; set; } = new ObservableCollection<ParticipantMasterCityIDData>();
        public ObservableCollection<ParticipantMasterStateIDData> stateID { get; set; } = new ObservableCollection<ParticipantMasterStateIDData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GroupBy { get; set; } = new ObservableCollection<DynamicData>();
        private readonly SportsAppV2Context _dbContext;

        [ObservableProperty]
        private ObservableCollection<ParticipantTable> participants;
        public ParticipantListViewModel()
        {
            _dbContext = SportsAppV2Context.CreateNewContext();
            LoadParticipants();
        }

        [RelayCommand]
        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionType();
                await LoadGameID();
                await LoadAgeGroupID();
                await LoadonCityID();
                await LoadonStateID();
                await LoadGroupBy();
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
        private async Task LoadCompetitionType()
        {
           try
            {
                competitionID.Clear();

                var result = await ComboBoxHelper.GetAllCompetitionID();
                //if ( UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                    result.ForEach(competitionID.Add);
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

        private async Task LoadGroupBy()
        {
            try
            {
                GroupBy.Clear();

                var result = await ComboBoxHelper.GetAllGroupBy();
                //if (UIHelper.IsErrorFound(result))
                //{

                //}
                //else
                //{
                result.ForEach(GroupBy.Add);
                // }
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

            selectedGender = null;

            selectedcityID = null;

            selectedstateID = null;

            selectedGroupBy = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            selectedGender = null;

            selectedcityID = null;

            selectedstateID = null;

            selectedGroupBy = null;
        }
        private async Task LoadParticipants()
        {
            var data = await GetParticipants();
            Participants = new ObservableCollection<ParticipantTable>(data);
        }

        private async Task<List<ParticipantTable>> GetParticipants()
        {
            return await Task.Run(() =>
            {
                return _dbContext.ParticipantTable
                    .Select(p => new ParticipantTable
                    {
                        ParticipantID = p.ParticipantID,
                        ParticipantName = p.ParticipantName,
                        FatherName = p.FatherName,
                        Gender = p.Gender,
                        City = p.City,
                        State = p.State,
                        Competition = p.Competition,
                        UIDNo = p.UIDNo,
                        GroupID = p.GroupID
                    }).ToList();
            });
        }
       
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {
                await LoadParticipants();

                if (Participants == null || Participants.Count == 0)
                {
                    await Shell.Current.DisplayAlert("No Data", "No participants found for the selected filters.", "OK");
                    return;
                }

                var reportPageViewModel = new ReportPageViewModel
                {
                    SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                    Gender = SelectedGender?.Value ?? "A",
                    SelectedCityID = (short?)SelectedcityID?.CityID ?? -1,
                    SelectedStateID = (short?)SelectedstateID?.StateID ?? -1,
                    ReportName = "GetParticipantList",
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
