using ACS.Sports.App;
using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.DBContext;
using ACS.Sports.DAL.DBModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Maui.Views;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Telerik.Maui;
using Telerik.Maui.Controls;
using Telerik.Maui.Controls;
using Telerik.Maui.Controls.CollectionView;
using Telerik.Reporting;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;

namespace ACS.Sports.App.Pages;

public partial class ParticipantMaster : ACSBasePage
{
    //private RadPopup _gamePopup;
    //private List<Game> selectedGames = new List<Game>();
    //public ObservableCollection<EntryGameIDData> ParticipantGames { get; set; }

    public ParticipantMaster(ParticipantMasterViewModel model)
    {
        InitializeComponent();
#if WINDOWS
        Loaded += OnPageLoaded;
#endif
        //SetupPopup();
        base.BindingContext = CurrentViewModel = model;
        CurrentViewModel.ParticipantGames = new ObservableCollection<EntryGameIDData>();
        participantDetailsGrid.ItemsSource = CurrentViewModel.ParticipantGames;
        ControlHelper.ApplyGridStyles(participantDetailsGrid, true);
    }
    private ParticipantMasterViewModel CurrentViewModel { get; set; }
    protected async override void OnPageAppearing()
    {
        try
        {

            // CurrentViewModel.MaxCount = await ResultHelper.LoadMaxParticipantSettingAsync();
            base.OnPageAppearing();
            if (BindingContext is ParticipantMasterViewModel vm)
            {
                vm.LoadData();
            }
            var viewModel = BindingContext as ParticipantMasterViewModel;

            if (viewModel != null)
            {
                viewModel.ParticipantGames.CollectionChanged += (s, e) =>
                {
                    viewModel.GamesParticipated = viewModel.ParticipantGames.Count;
                    Console.WriteLine($"GamesParticipated updated to: {viewModel.GamesParticipated}");
                };

            }
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
        finally
        {

            //base.IsBusy = false;
        }
    }
    //protected async override void OnPageReappearing()
    //{
    //    base.OnPageReappearing();
    //    var viewModel = BindingContext as ParticipantMasterViewModel;

    //    if (viewModel != null)
    //    {
    //        viewModel.ParticipantGames.CollectionChanged += (s, e) =>
    //        {
    //            viewModel.GamesParticipated = viewModel.ParticipantGames.Count;
    //            Console.WriteLine($"GamesParticipated updated to: {viewModel.GamesParticipated}");
    //        };

    //    }

    //}
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CurrentViewModel.ClearFields();
    }
    private async void OnGridTapped(object sender, EventArgs e)
    {
        try
        {
            if (CurrentViewModel.MaxCount <= 0)
            {
                await UIHelper.ShowErrorMessage("No games are allowed to be selected.");
                return;
            }
            var result = await this.ShowPopupAsync(new GamesSearchPage(CurrentViewModel));

            if (result is EntryGameIDData selectedGame)
            {
                AddGameToGrid(selectedGame);
            }
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }
    private async void AddGameToGrid(EntryGameIDData selectedGame)
    {
        if (CurrentViewModel.SelectedcompetitionID == null)
        {
            await UIHelper.ShowErrorMessage("Please select a Competition before adding a game.");
            return;
        }

        if (selectedGame == null)
        {
            await UIHelper.ShowErrorMessage("Please select a Game before adding.");
            return;
        }

        if (CurrentViewModel.SelectedGender == null)
        {
            await UIHelper.ShowErrorMessage("Please select a Gender before adding a game.");
            return;
        }

        if (CurrentViewModel.SelectedcityID == null)
        {
            await UIHelper.ShowErrorMessage("Please select a City before adding a game.");
            return;
        }

        if (CurrentViewModel.SelectedstateID == null)
        {
            await UIHelper.ShowErrorMessage("Please select a State before adding a game.");
            return;
        }

        if (CurrentViewModel.MaxCount <= 0)
        {
            await UIHelper.ShowErrorMessage("Please set a valid Max Game Count before adding a game.");
            return;
        }

        if (CurrentViewModel.ParticipantGames.Count >= CurrentViewModel.MaxCount)
        {
            await UIHelper.ShowErrorMessage($"You can only select up to {CurrentViewModel.MaxCount} games.");
            return;
        }

        if (selectedGame != null && CurrentViewModel.ParticipantGames.Any(g => g.GameID == selectedGame.GameID))
        {
            await UIHelper.ShowErrorMessage("This game has already been added.");
            return;
        }

        bool isAllowed = await ResultHelper.ValidateParticipantCountAsync(
     (short)CurrentViewModel.SelectedcompetitionID.CompetitionTypeID,
     new List<int> { selectedGame.GameID },
     CurrentViewModel.Group,
     CurrentViewModel.SelectedGender.Value,
     CurrentViewModel.SelectedcityID.CityID,
     CurrentViewModel.SelectedstateID.StateID,
     CurrentViewModel.MaxCount,
     CurrentViewModel.IsEditMode ? CurrentViewModel.ParticipantID : (int?)null);


        if (!isAllowed)
        {
            await UIHelper.ShowErrorMessage($"{selectedGame.GameName} - Exceeds max number of participants for the city {CurrentViewModel.SelectedcityID}");
            return;
        }

        CurrentViewModel.ParticipantGames.Add(selectedGame);
        CurrentViewModel.GamesParticipated = CurrentViewModel.ParticipantGames.Count;
        //CurrentViewModel.GamesParticipated++;
    }
    private async Task UpdateGroupDetailsAsync()
    {
        DateTime dob = CurrentViewModel.Dob;
        DateTime minDate = new DateTime(1900, 1, 1);
        DateTime maxDate = new DateTime(2079, 6, 6);
        if (dob == default || dob.Year < 1900)
            return;

        if (dob < minDate || dob > maxDate)
        {
            await DisplayAlert("Invalid DOB", "Please select a valid date of birth within the valid range.", "OK");
            return;
        }

        try
        {
            System.Data.DataTable tbl = await ResultHelper.GetGroupDetailsAsync(dob);

            if (tbl.Rows.Count == 0)
            {
                await DisplayAlert("Invalid Group", "Invalid age, or age group not found", "OK");
                return;
            }

            groupEntry.Text = tbl.Rows[0]["AgeGroupName"].ToString();
            CurrentViewModel.Group = short.Parse(tbl.Rows[0]["AgeGroupID"].ToString());

            string gender = CurrentViewModel.SelectedGender?.Value?.ToString();
            if (!new[] { "M", "F", "B", "G" }.Contains(gender))
            {
                //await DisplayAlert("Invalid Gender", "Please select a valid gender.", "OK");
                return;
            }

            // Store gender for use in SaveAsync
            CurrentViewModel.SelectedGenderForSave = gender;

            // Define mappings for genderColumn
            var genderColumnMap = new Dictionary<string, string>
            {
                { "M", "LastUsedNoM" },
                { "F", "LastUsedNoF" },
                { "B", "LastUsedNoB" },
                { "G", "LastUsedNoG" }
            };

            string genderColumn = genderColumnMap.TryGetValue(gender, out var column) ? column : "LastUsedNoM";

            string codePrefix = tbl.Rows[0]["CodePrefix"].ToString(); // e.g., "40Plus"
            string numberFormat = tbl.Rows[0]["NumberFormat"].ToString(); // e.g., "00"
            int ageGroupId = int.Parse(tbl.Rows[0]["AgeGroupID"].ToString());

            // Get the next number based on LastUsedNo for the group/gender
            int nextNumber = await GetNextNumberForGroupAsync(ageGroupId, genderColumn);

            string formattedNumber = nextNumber.ToString(numberFormat);
            string finalCode = $"{codePrefix}{formattedNumber}";

            // Collision check with retry to find the next available number
            int attempts = 0;
            const int maxAttempts = 100;
            while (await IsParticipantCodeDuplicateAsync(finalCode) && attempts < maxAttempts)
            {
                nextNumber++;
                formattedNumber = nextNumber.ToString(numberFormat);
                finalCode = $"{codePrefix}{formattedNumber}";
                attempts++;
            }

            if (attempts >= maxAttempts)
            {
                await DisplayAlert("Duplicate", $"Cannot generate a unique code for '{finalCode}'. Please contact admin.", "OK");
                return;
            }

            // Ensure nextNumber does not exceed short.MaxValue
            if (nextNumber > short.MaxValue)
            {
                await DisplayAlert("Error", $"Participant code number {nextNumber} exceeds maximum value ({short.MaxValue}).", "OK");
                return;
            }

            // Store nextNumber for use in SaveAsync
            CurrentViewModel.NextNumber = nextNumber;

            // Assign to CurrentViewModel (do not save to DB here)
            CurrentViewModel.ParticipantCode = finalCode;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred while fetching group details: {ex.Message}", "OK");
        }
    }

    private async Task<bool> IsParticipantCodeDuplicateAsync(string participantCode)
    {
        using var db = SportsAppV2Context.CreateNewContext();
        return await db.ParticipantTable
            .AnyAsync(p => p.ParticipantCode.ToLower() == participantCode.ToLower());
    }

    private async Task<int> GetNextNumberForGroupAsync(int ageGroupId, string genderColumn)
    {
        using var db = SportsAppV2Context.CreateNewContext();
        try
        {
            var ageGroup = await db.AgeGroupTable
                .FirstOrDefaultAsync(g => g.AgeGroupID == (short)ageGroupId);

            if (ageGroup == null)
            {
                Console.WriteLine($"No age group found for AgeGroupID: {ageGroupId}");
                return 0;
            }

            int lastUsedNumber = genderColumn switch
            {
                "LastUsedNoM" => ageGroup.LastUsedNoM,
                "LastUsedNoF" => ageGroup.LastUsedNoF,
                "LastUsedNoB" => ageGroup.LastUsedNoB,
                "LastUsedNoG" => ageGroup.LastUsedNoG,
                _ => 0
            };

            return lastUsedNumber + 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetNextNumberForGroupAsync: {ex.Message}");
            return 0;
        }
    }

    private async Task UpdateLastUsedNumberAsync(int ageGroupId, string gender, int nextNumber)
    {
        using var db = SportsAppV2Context.CreateNewContext();
        try
        {
            var ageGroup = await db.AgeGroupTable
                .FirstOrDefaultAsync(g => g.AgeGroupID == (short)ageGroupId);

            if (ageGroup != null)
            {
                switch (gender)
                {
                    case "M":
                        ageGroup.LastUsedNoM = (short)nextNumber;
                        break;
                    case "F":
                        ageGroup.LastUsedNoF = (short)nextNumber;
                        break;
                    case "B":
                    case "G":
                        ageGroup.LastUsedNoC = (short)nextNumber;
                        break;
                }
                // No SaveChangesAsync here; saving is handled in SaveAsync
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in UpdateLastUsedNumberAsync: {ex.Message}");
        }
    }

    private async void DOBPicker_DateSelected(object sender, DateChangedEventArgs e)
    {

        //if (e.NewDate != e.OldDate)
        //{
        //    await UpdateGroupDetailsAsync();
        //}
        await UpdateGroupDetailsAsync();
        genderEntry.Focus();
    }
    private async void Gender_SelectionChanged(object sender, ComboBoxSelectionChangedEventArgs e)
    {
        if (e.AddedItems != null && e.AddedItems.Count() > 0)
        {
            await UpdateGroupDetailsAsync();
        }
    }
    private void CompetitionEntry_SelectionChanged(object sender, EventArgs e) => participantNameEntry.Focus();
    private void Address2Entry_Completed(object sender, EventArgs e) => areaEntry.Focus();
    private void ParticipantNameEntry_Completed(object sender, EventArgs e) => fatherNameEntry.Focus();
    private void AreaEntry_SelectionChanged(object sender, EventArgs e) => cityEntry.Focus();
    private void FatherNameEntry_Completed(object sender, EventArgs e) => DOBPicker.Focus();
    private void CityEntry_SelectionChanged(object sender, EventArgs e) => stateEntry.Focus();
    //private void DOBPicker_DateSelected(object sender, DateChangedEventArgs e) => stateEntry.Focus();
    private void StateEntry_SelectionChanged(object sender, EventArgs e) => countryEntry.Focus();
    private void GenderEntry_SelectionChanged(object sender, EventArgs e) => participantCodeEntry.Focus();
    private void CountryEntry_SelectionChanged(object sender, EventArgs e) => schoolEntry.Focus();
    private void SchoolEntry_Completed(object sender, EventArgs e) => standardNameEntry.Focus();
    private void ParticipantCodeEntry_Completed(object sender, EventArgs e) => mobileNoEntry.Focus();
    private void StandardNameEntry_Completed(object sender, EventArgs e) => admissionNoEntry.Focus();
    private void MobileNoEntry_Completed(object sender, EventArgs e) => address1Entry.Focus();
    private void AdmissionNoEntry_Completed(object sender, EventArgs e) => photoNoEntry.Focus();
    private void Address1Entry_Completed(object sender, EventArgs e) => uidNoEntry.Focus();
    private void PhotoNoEntry_Completed(object sender, EventArgs e)
    { }
    private void UIDNoEntry_Completed(object sender, EventArgs e)
    {
        address2Entry.Focus();
        // Final field - optionally, submit form or show success
        // Example: DisplayAlert("Done", "Form completed", "OK");
    }
#if WINDOWS
    private void OnPageLoaded(object sender, EventArgs e)
    {
        KeyboardAcceleratorHelper.RegisterCtrlS(this, () =>
        {
            if (BindingContext is ACS.Sports.App.ViewModel.ParticipantMasterViewModel vm)
            {
                if (vm.ValidationCommand?.CanExecute(null) == true)
                    vm.ValidationCommand.Execute(null);
            }
        });
    }


    private void CompetitionEntry_SelectionChanged(object sender, ComboBoxSelectionChangedEventArgs e)
    {
        participantNameEntry.Focus();
    }

    private void OnGridTapped(object sender, TappedEventArgs e)
    {

    }

    private void EmisNoEntry_Completed(object sender, EventArgs e)
    {
        classEntry.Focus();
    }

    private void classEntry_Completed(object sender, EventArgs e)
    {

    }

    private void ZoneEntry_SelectionChanged(object sender, ComboBoxSelectionChangedEventArgs e)
    {

    }

    private void SchoolEntry_SelectionChanged(object sender, ComboBoxSelectionChangedEventArgs e)
    {

    }

    private async void GroupEntry_Completed(object sender, EventArgs e)
    {
        try
        {
            var groupName = groupEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(groupName))
            {
                await UIHelper.ShowErrorMessage("Please enter a valid Group Name.");
                return;
            }

            using var db = SportsAppV2Context.CreateNewContext();
            var group = await db.AgeGroupTable
                .FirstOrDefaultAsync(g => g.AgeGroupName.ToLower() == groupName.ToLower());

            if (group == null)
            {
                await UIHelper.ShowErrorMessage($"No group found with name '{groupName}'.");
                return;
            }

            CurrentViewModel.Group = group.AgeGroupID;
            CurrentViewModel.GroupName = group.AgeGroupName;
            CurrentViewModel.CodePrefix = group.CodePrefix;  

            string genderCode = CurrentViewModel.SelectedGender?.Value ?? CurrentViewModel.SelectedGenderForSave;

            if (string.IsNullOrEmpty(genderCode))
            {
                await UIHelper.ShowErrorMessage("Please select a gender before generating participant code.");
                return;
            }
            short nextNumber = 0;
            switch (genderCode)
            {
                case "M":
                    nextNumber = (short)(group.LastUsedNoM + 1);
                    break;
                case "F":
                    nextNumber = (short)(group.LastUsedNoF + 1);
                    break;
                case "B":
                    nextNumber = (short)(group.LastUsedNoB + 1);
                    break;
                case "G":
                    nextNumber = (short)(group.LastUsedNoG + 1);
                    break;
            }

            CurrentViewModel.NextNumber = nextNumber;
            CurrentViewModel.ParticipantCode = $"{group.CodePrefix}{nextNumber:D3}";

            await UIHelper.ShowMessage(
                $"Group {groupName},Prefix: {group.CodePrefix},Participant Code: {CurrentViewModel.ParticipantCode}");
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }
    }
#endif



