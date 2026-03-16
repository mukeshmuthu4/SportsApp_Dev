using ACS.Sports.App.Helpers;
using ACS.Sports.App.Pages;
using ACS.Sports.DAL;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ACS.Sports.App.ViewModel
{
    public partial class GamesMasterViewModel : BaseViewModel, ILookupViewModel
    {
        private readonly IPrintService _printService;
        [ObservableProperty]
        short gameID;

        [ObservableProperty]
        string gameCode;

        [ObservableProperty]
        string gameName;

        [ObservableProperty]
        DynamicData selectedResultType;

        [ObservableProperty]
        private string selectedHeats;
        public ObservableCollection<DynamicData> ResultType { get; set; } = new ObservableCollection<DynamicData>();

        public ObservableCollection<GamesMasterListViewData> NewItemList { get; set; } = new ObservableCollection<GamesMasterListViewData>();
        public GamesMasterViewModel()
        {

        }

        public async void LoadData()
        {
            try
            {
                await LoadResultType();

                base.LoadData();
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

                var result = await ComboBoxHelper.GetAllResultTypes();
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
        [RelayCommand]
        async Task Validation()
        {
            try
            {
                if (string.IsNullOrEmpty(gameCode) || string.IsNullOrEmpty(gameName))
                {
                    await UIHelper.ShowErrorMessage("Game Code and Game Name are mandatory");
                    return;
                }

                // Check for special characters and numbers in game name and result type
                //if (!string.IsNullOrEmpty(gameName) && Regex.IsMatch(gameName, @"[^a-zA-Z\s]"))
                //{
                //    await UIHelper.ShowErrorMessage("Special characters and numbers are not allowed in Game Name");
                //    return;
                //}


                // Check for special characters in game code
                if (!string.IsNullOrEmpty(gameCode) && Regex.IsMatch(gameCode, @"[^a-zA-Z0-9]"))
                {
                    await UIHelper.ShowErrorMessage("Special characters are not allowed in Game Code");
                    return;
                }

                // Check for duplicates in the database
                if (IsDuplicateGameCode(gameCode))
                {
                    await UIHelper.ShowErrorMessage("Game Code already exists. Please choose a different code.");
                    return;
                }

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

        private bool IsDuplicateGameCode(string gameCode)
        {
            using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            {
                return db.GameTable.Any(g => g.GameCode == gameCode && g.GameID != GameID);
            }
        }

        [RelayCommand]
        async Task SearchItem()
        {
            try
            {
                DataLookupViewModel.CurrentLookupViewModel = this;
                LoadLookupData();

                await Shell.Current.GoToAsync(nameof(DataLookupView));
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
                //SportsAppV2Context obj = new SportsAppV2Context.CreateNewContext();

                GameTable mp = new GameTable();
                if (IsEditMode)
                {
                    mp = GameTable.GetItem(_db, GameID);
                }
                else
                {
                    _db.Add(mp);
                }

                mp.GameCode = gameCode;
                mp.GameName = gameName;
                mp.ResultType = selectedResultType.Value;
                mp.IsRelay = true;
                //mp.IsManualPosition = true;
                mp.IsManualPosition = selectedResultType?.Value == "T" ? false : true;
                //mp.HeatsType = SelectedHeats; 
                mp.StatusID = (int)StatusValue.Active;
                mp.CreatedBy = CurrentSessionViewModel.Current.UserID;

                _db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                await UIHelper.HandleException(ex);
            }

            return false;
        }

        protected override void ClearCurrentModel()
        {
            IsEditMode = false;

            GameCode = null;
            GameID = 0;
            GameName = null;
            SelectedResultType = null;

            base.ClearCurrentModel();
        }

        [RelayCommand]
        public void ClearFields()
        {
            GameCode = null;
            GameName = null;
            GameID = 0;
            SelectedResultType = null;

            IsEditMode = false;
        }

        #region Lookup Related items

        public List<GamesMasterListViewData> LookupSearchList_OriginalData { get; set; } = new();
        public ObservableCollection<GamesMasterListViewData> LookupSearchList { get; set; } = new();

        public async Task LoadLookupData()
        {
            LookupSearchList.Clear();
            LookupSearchList_OriginalData.Clear();

            var cityDataDetails = await ComboBoxHelper.GetAllGameList();

            foreach (var data in cityDataDetails)
            {
                LookupSearchList_OriginalData.Add(data);
                LookupSearchList.Add(data);
            }
        }

        public void FilterLookupData(string searchText)
        {
            searchText = searchText.ToUpper();
            var filteredItems = LookupSearchList_OriginalData.Where(b => b.GameCode.ToUpper().Contains(searchText)
                                        || b.GameName.ToUpper().Contains(searchText));

            LookupSearchList.Clear();
            foreach (GamesMasterListViewData data in filteredItems)
            {
                LookupSearchList.Add(data);
            }
        }

        public List<string> GetLookupDisplayColumns()
        {
            return new List<string>()
            {
                "GameCode",
                "GameName",
                "ResultType"
            };
        }

        public object GetLookupData()
        {
            return LookupSearchList;
        }

        public string GetPageTitle()
        {
            return "Search Game Master";
        }

        public void ItemSelected(object selectedItem)
        {
            GamesMasterListViewData data = selectedItem as GamesMasterListViewData;
            if (data != null)
            {
                this.GameID = data.GameID;
                this.GameCode = data.GameCode;
                this.GameName = data.GameName;

                this.SelectedResultType = ResultType.Where(b => b.Value == data.ResultType).FirstOrDefault();
                //this.SelectedResultType = data.ResultType;

                IsEditMode = true;
            }
        }
        public async Task DeleteItem()
        {
            //try
            //{
            //    if (item is GamesMasterListViewData Game)
            //    {
            //        using (SportsAppV2Context db = SportsAppV2Context.CreateNewContext())
            //        {
            //            var entity = await db.GameTable.FindAsync(Game.GameID);
            //            if (entity != null)
            //            {
            //                db.GameTable.Remove(entity);
            //                await db.SaveChangesAsync();
            //            }
            //            else
            //            {
            //                await UIHelper.ShowErrorMessage("Age Group not found.");
            //            }
            //        }
            //    }
            //    else
            //    {
            //        throw new ArgumentException("Invalid item type for deletion.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    await UIHelper.HandleException(ex);
            //}
        }
        #endregion
        [RelayCommand]
        public async Task PrintGamesAsync()
        {
            var games = await ResultHelper.GetAllGamesWithDisplayAsync();

            var filePathCsv = Path.Combine(FileSystem.AppDataDirectory, "GamesList.csv");

            var sb = new StringBuilder();
            sb.AppendLine("GameCode,GameName,ResultType,Relay,ManualPosition,CreatedDateTime,Status");

            foreach (var game in games)
            {
                sb.AppendLine($"{game.GameCode},{game.GameName},{game.ResultType},{game.IsRelay},{game.IsManualPosition},{game.CreatedDateTime},{game.Status?.Status ?? "N/A"}");
            }

            // Save the CSV file
            //await File.WriteAllTextAsync(filePathCsv, sb.ToString());

            //// Allow the user to open/download the CSV file
            //await Launcher.Default.OpenAsync(new OpenFileRequest("Games List (CSV)", new FileResult(filePathCsv)));
            string contentToPrint = sb.ToString();
            _printService.PrintAsync(contentToPrint);
        }
        public GamesMasterViewModel(IPrintService printService)
        {
            _printService = printService ?? throw new ArgumentNullException(nameof(printService));
        }

    }
}