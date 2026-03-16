namespace ACS.Sports.App.Controls;

public partial class ACSImageTextButton : ContentView
{
    public event EventHandler Clicked;

    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(ACSImageTextButton), "--",
        propertyChanged: (bindable, oldValue, newValue) => { TextChanged(bindable, (string)oldValue, (string)newValue); });
    public static readonly BindableProperty SourceProperty = BindableProperty.Create(nameof(Source), typeof(ImageSource), typeof(ACSImageTextButton), null,
        propertyChanged: (bindable, oldValue, newValue) => { SourceChanged(bindable, (ImageSource)oldValue, (ImageSource)newValue); });

    private static void TextChanged(BindableObject bindable, string oldValue, string newValue)
    {
        var ctrl = (ACSImageTextButton)bindable;
        ctrl.buttonText.Text = newValue;
    }

    private static void SourceChanged(BindableObject bindable, ImageSource oldValue, ImageSource newValue)
    {
        var ctrl = (ACSImageTextButton)bindable;

        ctrl.buttonImage.Source = newValue;
    }

    public ACSImageTextButton()
    {
        InitializeComponent();

        var tapGestureRecognizer = new TapGestureRecognizer();
        tapGestureRecognizer.Tapped += (s, e) =>
        {
            Clicked?.Invoke(this, EventArgs.Empty);
        };
 
        this.GestureRecognizers.Add(tapGestureRecognizer);
    }

    public ImageSource Source
    {
        get => buttonImage.Source;
        set => buttonImage.Source = value;
    }

    public string Text
    {
        get => buttonText.Text;
        set => buttonText.Text = value;
    }
    public string Left
    {
        get;
        set;
    }

    public string ActionText
    {
        get => buttonText.Text;
        set => buttonText.Text = value;
    }
    private void buttonImage_Clicked(object sender, EventArgs e)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}