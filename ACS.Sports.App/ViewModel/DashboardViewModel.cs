using ACS.Sports.App.Helpers;
using ACS.Sports.App.Models;
using ACS.Sports.App.ServiceHelpers;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ACS.Sports.DAL.Master.ComboBoxHelper;

namespace ACS.Sports.App.ViewModel
{
	public partial class DashboardViewModel : BaseViewModel
	{
        public ObservableCollection<DashboardChartItem> DashboardStats { get; set; } = new();

        [ObservableProperty]
        private int participantCount;
        [ObservableProperty]
        private int competitionCount;
        [ObservableProperty]
        private int gameMasterCount;
        [ObservableProperty]
        private int cityCount;
        [ObservableProperty]
        private int stateCount;
        [ObservableProperty]
        private ObservableCollection<GenderCount> genderData;
        [ObservableProperty]
        private ObservableCollection<CompetitionTypeCount> competitionTypeData;

        [ObservableProperty]
        private int maxCompetitionTypeValue; 

        [ObservableProperty]
        private ObservableCollection<AgeGroupCount> ageGroupData;

        [ObservableProperty]
        private int maxAgeGroupValue;

        public DashboardViewModel()
        {
            LoadDashboardData();
        }

        public async void LoadDashboardData()
        {
            ParticipantCount = await ComboBoxHelper.GetParticipantCountAsync();
            CompetitionCount = await ComboBoxHelper.GetCompetationCountAsync(); 
            GameMasterCount = await ComboBoxHelper.GetGameCountAsync();
            CityCount = await ComboBoxHelper.GetCityCountAsync();
            StateCount = await ComboBoxHelper.GetStateCountAsync();

            DashboardStats.Clear();

            DashboardStats.Add(new DashboardChartItem { Category = "Participants", Value = ParticipantCount });
            DashboardStats.Add(new DashboardChartItem { Category = "Competitions", Value = competitionCount });
            DashboardStats.Add(new DashboardChartItem { Category = "Game Masters", Value = gameMasterCount });
            await LoadGenderDataAsync();
            await LoadCompetitionTypeDataAsync();
            await LoadAgeGroupDataAsync();
        }
        private async Task LoadGenderDataAsync()
        {
            var data = await ComboBoxHelper.GetGenderCountsAsync();
            GenderData = new ObservableCollection<GenderCount>(data);
        }
        private async Task LoadCompetitionTypeDataAsync()
        {
            var data = await ComboBoxHelper.GetCompetitionTypeCountsAsync();
            CompetitionTypeData = new ObservableCollection<CompetitionTypeCount>(data);
            MaxCompetitionTypeValue = CompetitionTypeData.Any() ? CompetitionTypeData.Max(x => x.Count) + 2 : 10;
        }
        //private async Task LoadAgeGroupDataAsync()
        //{
        //    var data = await ComboBoxHelper.GetAgeGroupCountsAsync();
        //    AgeGroupData = new ObservableCollection<AgeGroupCount>(data);
        //    MaxAgeGroupValue = AgeGroupData.Any() ? AgeGroupData.Max(x => x.Count) + 2 : 10;
        //}
        private async Task LoadAgeGroupDataAsync()
        {
            var data = await ComboBoxHelper.GetAgeGroupCountsAsync();

            // Only show top 5 based on count
            var top5 = data.OrderByDescending(x => x.Count).Take(5).ToList();
            AgeGroupData = new ObservableCollection<AgeGroupCount>(top5);

            // Add 20% buffer above the max value to prevent label clipping
            MaxAgeGroupValue = AgeGroupData.Any() ? (int)(AgeGroupData.Max(x => x.Count) * 1.2) : 10;

            OnPropertyChanged(nameof(AgeGroupData));
            OnPropertyChanged(nameof(MaxAgeGroupValue));
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

    public class DashboardChartItem
    {
        public string Category { get; set; }
        public int Value { get; set; }
    }
