using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
    public partial class CertificateViewModel : BaseViewModel
    {


        [ObservableProperty]
        DynamicData selectedGender;


        [ObservableProperty]
        CompetitionIDData selectedcompetitionTypeID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;

        [ObservableProperty]
        DynamicData selectedResultType;

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();
        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();
        public ObservableCollection<DynamicData> ResultType { get; set; } = new ObservableCollection<DynamicData>();

        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();
        public CertificateViewModel()
        {
           
        }
        protected override async void LoadData()
        {
            try
            {

                await LoadCompetitionID();
                await LoadGameID();
                await LoadAgeGroupID();
                await LoadResultType();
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
        #endregion

        protected override void ClearCurrentModel()
        {

            SelectedcompetitionTypeID = null;

            SelectedGameID = null;

            SelectedAgeGroupID = null;

            SelectedGender = null;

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

            SelectedResultType = null;

        }
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {
                //if (SelectedcompetitionTypeID == null ||
                //    SelectedGameID == null ||
                //    SelectedAgeGroupID == null ||
                //    string.IsNullOrWhiteSpace(SelectedGender?.Value) ||
                //    string.IsNullOrWhiteSpace(SelectedResultType?.Value))
                //{
                //    await UIHelper.ShowErrorMessage("Please select all required fields before exporting the report.");
                //    return;
                //}
                // Create a new instance of ReportPageViewModel
                var reportPageViewModel = new ReportPageViewModel
                {
                    SelectedCompetitionTypeID = (short?)selectedcompetitionTypeID?.CompetitionTypeID ?? -1,
                    SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                    SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                    Gender = SelectedGender?.Value ?? "A",
                    ResultType = "2",
                    ReportName = "Certificate",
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