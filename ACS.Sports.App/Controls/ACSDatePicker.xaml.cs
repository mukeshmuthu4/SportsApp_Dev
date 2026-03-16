using CommunityToolkit.Maui.Views;

namespace ACS.Sports.App.Controls;

public partial class ACSDatePicker : ContentPage
{
	public ACSDatePicker()
	{
        InitializeComponent();
        DateText = DateTime.Today.ToString("dd/MM/yyyy");
        BindingContext = this;
    }
    public static readonly BindableProperty SelectedDateProperty =
       BindableProperty.Create(nameof(SelectedDate), typeof(DateTime), typeof(ACSDatePicker),
           DateTime.Today, BindingMode.TwoWay, propertyChanged: OnDateChanged);

    public DateTime SelectedDate
    {
        get => (DateTime)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public static readonly BindableProperty DateTextProperty =
        BindableProperty.Create(nameof(DateText), typeof(string), typeof(ACSDatePicker),
            default(string), BindingMode.TwoWay);

    public string DateText
    {
        get => (string)GetValue(DateTextProperty);
        set => SetValue(DateTextProperty, value);
    }

    private static void OnDateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is ACSDatePicker control && newValue is DateTime dt)
        {
            control.DateText = dt.ToString("dd/MM/yyyy");
        }
    }

    private async void OpenPopup_Clicked(object sender, EventArgs e)
    {
        //var popup = new DateSelectionPopup();
        //popup.DateChosen += (selected) =>
        //{
        //    SelectedDate = selected;
        //    DateText = selected.ToString("dd/MM/yyyy");
        //};

        //var parent = GetParentPage(this);
        //if (parent != null)
        //{
        //    await parent.ShowPopupAsync(popup);
        //}
    }

    private Page GetParentPage(Element element)
    {
        while (element != null)
        {
            if (element is Page page)
                return page;

            element = element.Parent;
        }
        return null;
    }

    private void DateEntry_Completed(object sender, EventArgs e)
    {
        if (DateTime.TryParseExact(DateText, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime result))
        {
            SelectedDate = result;
        }
    }
}