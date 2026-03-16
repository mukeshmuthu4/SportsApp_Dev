using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using CommunityToolkit.Maui.Views;
using System;
using System.Globalization;

namespace ACS.Sports.App.Controls;

public partial class CustomDatePickerView : ContentView
{
    public event EventHandler<DateChangedEventArgs> DateSelected;
    public static readonly BindableProperty SelectedDateProperty =
        BindableProperty.Create(
            nameof(SelectedDate),
            typeof(DateTime),
            typeof(CustomDatePickerView),
            DateTime.Today,
            BindingMode.TwoWay,
            propertyChanged: OnSelectedDateChanged);

    public DateTime SelectedDate
    {
        get => (DateTime)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public CustomDatePickerView()
    {
        InitializeComponent();
        if (SelectedDate == default || SelectedDate == DateTime.MinValue)
        {
            SelectedDate = DateTime.Today;
        }

        DateEntry.Text = SelectedDate.ToString("dd/MM/yyyy");
    }

    private async void OnIconClicked(object sender, EventArgs e)
    {
        // Create the popup layout manually
        var popupLayout = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 10,
            WidthRequest = 200,
            HeightRequest = 150,
            BackgroundColor = Colors.LightGray
        };

        var popupDatePicker = new DatePicker
        {
            Date = SelectedDate,
            BackgroundColor = Colors.White,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.CenterAndExpand
        };

        var selectButton = new Button
        {
            Text = "Select",
            FontSize = 12,
            HorizontalOptions = LayoutOptions.Center,
            WidthRequest = 100,
            HeightRequest = 50,
        };

        var popupContent = new ContentView
        {
            Content = popupLayout
        };

        popupLayout.Children.Add(popupDatePicker);
        popupLayout.Children.Add(selectButton);

        var popup = new Popup
        {
            Content = popupContent,
            CanBeDismissedByTappingOutsideOfPopup = true
        };

        selectButton.Clicked += (s, args) =>
        {
            SelectedDate = popupDatePicker.Date;
            DateEntry.Text = SelectedDate.ToString("dd/MM/yyyy");
            popup.Close();
        };

        await Application.Current.MainPage.ShowPopupAsync(popup);
    }

    private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        if (DateTime.TryParseExact(e.NewTextValue, "dd/MM/yyyy", null, DateTimeStyles.None, out var parsedDate))
        {
            var oldDate = SelectedDate;

            // Fire event immediately even before updating SelectedDate
            DateSelected?.Invoke(this, new DateChangedEventArgs(oldDate, parsedDate));

            if (SelectedDate != parsedDate)
            {
                SelectedDate = parsedDate;
            }
        }
    }

    private static void OnSelectedDateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CustomDatePickerView view)
        {
            var date = (DateTime)newValue == default ? DateTime.Today : (DateTime)newValue;
            view.DateEntry.Text = date.ToString("dd/MM/yyyy");
        }
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        SelectedDate = e.NewDate;
        DateEntry.Text = SelectedDate.ToString("dd/MM/yyyy");

        // Raise the custom event
        DateSelected?.Invoke(this, e);
    }
}
