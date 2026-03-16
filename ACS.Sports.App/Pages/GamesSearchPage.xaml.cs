using ACS.Sports.App.Helpers;
using ACS.Sports.App.ViewModel;
using ACS.Sports.DAL.Master;
using ACS.Sports.DAL.Models;
using CommunityToolkit.Maui.Views;

namespace ACS.Sports.App.Pages;

public partial class GamesSearchPage : Popup
{
    private List<EntryGameIDData> _allGames;
    private CompetitionMasterViewModel _competitionViewModel;
    private ParticipantMasterViewModel _participantViewModel;

    public GamesSearchPage(object viewModel)
    {
        InitializeComponent();
        if (viewModel is CompetitionMasterViewModel competition)
        {
            _competitionViewModel = competition;
        }
        else if (viewModel is ParticipantMasterViewModel participant)
        {
            _participantViewModel = participant;
        }
        else
        {
            UIHelper.ShowErrorMessage("Unsupported ViewModel");
        }
        LoadGames();
    }

    private async void LoadGames()
    {
        _allGames = await ComboBoxHelper.GetAllGameID();
        GamesDataGrid.ItemsSource = _allGames;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var filtered = string.IsNullOrWhiteSpace(e.NewTextValue)
            ? _allGames
            : _allGames.Where(g => g.GameName.Contains(e.NewTextValue, StringComparison.OrdinalIgnoreCase)).ToList();

        GamesDataGrid.ItemsSource = filtered;
    }

    private void OnGameSelected(object sender, Telerik.Maui.Controls.DataGrid.DataGridSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is EntryGameIDData selectedGame)
        {
            Close(selectedGame);
        }
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        this.Close();
    }
}
