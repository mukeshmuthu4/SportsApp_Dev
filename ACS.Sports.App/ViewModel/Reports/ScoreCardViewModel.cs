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
    public partial class ScoreCardViewModel : BaseViewModel
    {
        [ObservableProperty]
        string competition;

        [ObservableProperty]
        string game;

        [ObservableProperty]
        string ageGroup;

        [ObservableProperty]
        string resultType;

        [ObservableProperty]
        DynamicData selectedGender;

        [ObservableProperty]
        CompetitionTypeData selectedcompetitionTypeID;
        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        [ObservableProperty]
        EntryGameIDData selectedGameID;

        [ObservableProperty]
        EntryAgeGroupIDData selectedAgeGroupID;

        //public ObservableCollection<CompetitionTypeData> competitionTypeID { get; set; } = new ObservableCollection<CompetitionTypeData>();
        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();

        public ObservableCollection<EntryGameIDData> GameID { get; set; } = new ObservableCollection<EntryGameIDData>();
        public ObservableCollection<EntryAgeGroupIDData> AgeGroupID { get; set; } = new ObservableCollection<EntryAgeGroupIDData>();
        public ObservableCollection<DynamicData> GenderList { get; set; } = new ObservableCollection<DynamicData>();

        public ScoreCardViewModel()
        {
           
        }

        [RelayCommand]
        protected override async void LoadData()
        {
            try
            {

               // await LoadCompetitionType();
                await LoadGameID();
                await LoadAgeGroupID();
                await LoadCompetitionID();
                await LoadGenderID();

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

        protected override void ClearCurrentModel()
        {

            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

            base.ClearCurrentModel();
        }


        [RelayCommand]
        public void ClearFilters()
        {
            selectedcompetitionID = null;

            selectedGameID = null;

            selectedAgeGroupID = null;

            SelectedGender = null;

        }
        [RelayCommand]
        private async Task ExportToPdf()
        {
            try
            {
                if (SelectedGameID == null)
                {
                    await UIHelper.ShowErrorMessage("Please select a Game.");
                    return;
                }

                string reportName;
                ReportPageViewModel reportPageViewModel;

           
              if (string.Equals(SelectedGameID?.GameName, "POLE VAULT", StringComparison.OrdinalIgnoreCase)
        || string.Equals(SelectedGameID?.GameName, "HIGH JUMP", StringComparison.OrdinalIgnoreCase))
                {
                    reportName = "ResultCardHP";
                    reportPageViewModel = new ReportPageViewModel
                    {
                        SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                        SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                        SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                        Gender = SelectedGender?.Value ?? "A",
                        ReportName = reportName,
                    };
                }
                else if (SelectedGameID?.ResultType == "D")
                {
                    reportName = "DistanceCard";
                    reportPageViewModel = new ReportPageViewModel
                    {
                        SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID ?? -1,
                        SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
                        SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
                        Gender = SelectedGender?.Value ?? "A",
                        ReportName = reportName,
                    };
                }
                else
                {
                    reportName = "ResultCard";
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

        //private async Task ExportToPdf()
        //{
        //    try
        //    {
        //        if (SelectedGameID == null)
        //        {
        //            await UIHelper.ShowErrorMessage("Please select a Game.");
        //            return;
        //        }
        //        string reportName;
        //        ReportPageViewModel reportPageViewModel;
        //        if (SelectedGameID?.ResultType == "D")
        //        {
        //            reportName = "DistanceCard";
        //            reportPageViewModel = new ReportPageViewModel
        //            {
        //                SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID??-1,
        //                SelectedGameID = (short?)SelectedGameID?.GameID??-1,
        //                SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID??-1,
        //                Gender = SelectedGender?.Value ?? "A",
        //                ReportName = reportName,
        //            };
        //        }
        //        else
        //        {
        //            reportName = "ResultCard";
        //            reportPageViewModel = new ReportPageViewModel
        //            {
        //                SelectedCompetitionTypeID = (short?)SelectedcompetitionID?.CompetitionTypeID??-1,
        //                SelectedGameID = (short?)SelectedGameID?.GameID ?? -1,
        //                SelectedAgeGroupID = (short?)SelectedAgeGroupID?.AgeGroupID ?? -1,
        //                Gender = SelectedGender?.Value ?? "A",
        //                ReportName = reportName,
        //            };
        //        }
        //        // Create a new instance of ReportPageViewModel


        //        var reportPage = new ReportPage(reportPageViewModel);
        //        reportPage.BindingContext = reportPageViewModel;
        //        await Shell.Current.Navigation.PushAsync(reportPage);
        //    }
        //    catch (Exception ex)
        //    {
        //        await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        //    }
        //}

    }
}