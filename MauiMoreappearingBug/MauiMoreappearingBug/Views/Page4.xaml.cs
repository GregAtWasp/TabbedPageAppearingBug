namespace MauiMoreappearingBug.Views;

public partial class Page4 : ContentPage
{
	public Page4()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}