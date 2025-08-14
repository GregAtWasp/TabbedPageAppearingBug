namespace MauiMoreappearingBug.Views;

public partial class Page9 : ContentPage
{
	public Page9()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}