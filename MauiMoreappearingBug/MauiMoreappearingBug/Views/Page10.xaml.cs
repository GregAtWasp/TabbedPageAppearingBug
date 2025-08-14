namespace MauiMoreappearingBug.Views;

public partial class Page10 : ContentPage
{
	public Page10()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}