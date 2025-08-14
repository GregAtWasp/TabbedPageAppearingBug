namespace MauiMoreappearingBug.Views;

public partial class Page7 : ContentPage
{
	public Page7()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}