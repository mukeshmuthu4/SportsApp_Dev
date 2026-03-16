using ACS.Sports.App.Helpers;
using CommunityToolkit.Maui.Views;

namespace ACS.Sports.App.Pages;

public partial class SettingsPassword : Popup
{
    private const string CorrectPassword = "Password";
    public bool IsPasswordCorrect { get; private set; }
    public SettingsPassword()
	{
		InitializeComponent();
        IsPasswordCorrect = false;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        try
        {
            if (passwordEntry == null || errorMessage == null)
            {
                await UIHelper.ShowErrorMessage("Controls are not initialized.");
                return;
            }

            var enteredPassword = passwordEntry?.Text;

            if (string.IsNullOrEmpty(enteredPassword))
            {
                errorMessage.IsVisible = true;
                errorMessage.Text = "Password is required!";
                return;
            }

            if (enteredPassword == CorrectPassword)
            {
                IsPasswordCorrect = true;
                //await UIHelper.ShowMessage("Password is Valid");
                Close();
            }

            else
            {
                await UIHelper.ShowErrorMessage("Invalid Password");
                passwordEntry.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            await UIHelper.HandleException(ex);
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        passwordEntry.Text = string.Empty;
        Close(false);
    }
}