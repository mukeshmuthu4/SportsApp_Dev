namespace ACS.Sports.App.Controls;

public partial class HomeButtonPopup : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(HomeButtonPopup), "--",
               propertyChanged: (bindable, oldValue, newValue) => { TextChanged(bindable, (string)oldValue, (string)newValue); });
    public static readonly BindableProperty SourceProperty = BindableProperty.Create(nameof(Source), typeof(ImageSource), typeof(HomeButtonPopup), null,
        propertyChanged: (bindable, oldValue, newValue) => { SourceChanged(bindable, (ImageSource)oldValue, (ImageSource)newValue); });

    private static void TextChanged(BindableObject bindable, string oldValue, string newValue)
    {
        var ctrl = (HomeButtonPopup)bindable;
        ctrl.buttonText.Text = newValue;
    }

    private static void SourceChanged(BindableObject bindable, ImageSource oldValue, ImageSource newValue)
    {
        var ctrl = (HomeButtonPopup)bindable;

        ctrl.buttonImage.Source = newValue;
    }

    public event EventHandler Clicked;

    public HomeButtonPopup()
    {
        InitializeComponent();

        var tapGestureRecognizer = new TapGestureRecognizer();
        tapGestureRecognizer.Tapped += async (s, e) =>
        {
            if (Clicked != null)
                Clicked(this, EventArgs.Empty);
        };
        this.GestureRecognizers.Add(tapGestureRecognizer);
    }

    public ImageSource Source
    {
        get => buttonImage.Source;
        set => buttonImage.Source = value;
    }

    //public ImageSource Source
    //{
    //    get => buttonImage.Source;
    //    set => buttonImage.Source = value;
    //}

    public string Text
    {
        get => buttonText.Text;
        set => buttonText.Text = value;
    }
}