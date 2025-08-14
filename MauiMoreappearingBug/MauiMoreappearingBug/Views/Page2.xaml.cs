namespace MauiMoreappearingBug.Views;

public partial class Page2 : ContentPage
{
	public Page2()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}