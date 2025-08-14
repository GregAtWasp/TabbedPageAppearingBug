namespace MauiMoreappearingBug.Views;

public partial class Page6 : ContentPage
{
	public Page6()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}