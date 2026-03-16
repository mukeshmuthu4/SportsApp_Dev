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
    public partial class AllParticipantListViewModel : BaseViewModel
    {
        [ObservableProperty]
        string competition;

        [ObservableProperty]
        string game;



        [ObservableProperty]
        string ageGroup;

        [ObservableProperty]
        DynamicData? selectedGender;

        [ObservableProperty]
        string city;

        [ObservableProperty]
        string state;


        [ObservableProperty]
        DateTime? addedAfter;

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
        public ObservableCollection<DynamicData> GroupBy { get; set; } = new ObservableCollection<DynamicData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public AllParticipantListViewModel()
        {

        }




        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionID();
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




        #region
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




        #endregion

        protected override void ClearCurrentModel()
        {

            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

            selectedcityID = null;

            selectedstateID = null;

            selectedGroupBy = null;

            //addedAfter = null;

            base.ClearCurrentModel();
        }


        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

            selectedcityID = null;

            selectedstateID = null;

            selectedGroupBy = null;

            //addedAfter = null;
        }
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {

                // Create a new instance of ReportPageViewModel
                var reportPageViewModel = new ReportPageViewModel
                {
                    Gender = SelectedGender?.Value ?? "A", 
                    SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                    SelectedCityID = (short?)SelectedcityID?.CityID ?? -1,
                    SelectedStateID = (short?)SelectedstateID?.StateID ?? -1,
                    AddedAfter = AddedAfter ?? new DateTime(2013, 1, 1),
                    ReportName = "GetAbstractParticipantList(EventParticipant)",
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