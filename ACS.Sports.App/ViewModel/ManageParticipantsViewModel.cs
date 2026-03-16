using ACS.Sports.App.Helpers;
using ACS.Sports.DAL.DBModel;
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

namespace ACS.Sports.App.ViewModel
{
     public partial class ManageParticipantsViewModel : BaseViewModel
    {
        [ObservableProperty]
        string selectedOptionType;

        [ObservableProperty]
        CompetitionIDData selectedcompetitionID;

        public ObservableCollection<CompetitionIDData> competitionID { get; set; } = new ObservableCollection<CompetitionIDData>();

        public ManageParticipantsViewModel()
        {
            LoadData();
        }
        protected override async void LoadData()
        {
            try
            {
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
        [RelayCommand]
        private async void Generate()
        {
            try
            {
                if (SelectedcompetitionID == null)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Please select a competition.", "OK");
                    return;
                }
                if (string.IsNullOrWhiteSpace(SelectedOptionType))
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Please select a bib type option.", "OK");
                    return;
                }
                short compatitionID = (short)SelectedcompetitionID.CompetitionTypeID;
                short optionType = SelectedOptionType switch
                {
                    "Sequence Number for All" => 1,
                    "Sequence Number for Each Gender" => 2,
                    "Sequence Number for Each Age Group" => 3,
                    "Sequence Number for Each Age Group and Gender" => 4,
                    _ => 1
                };
                //short compId = (short)SelectedcompetitionID.CompetitionID;
                //short type = 1; 

                int rowsAffected = await ResultHelper.RegerateBIPNo(optionType, compatitionID);
                if (rowsAffected > 0)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", $"BIB numbers regenerated successfully. {rowsAffected} participants updated.", "OK");
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Warning", "No participants were updated. Please check the competition data.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to regenerate BIB numbers: {ex.Message}", "OK");
            }
        }
        private void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

    }
}
