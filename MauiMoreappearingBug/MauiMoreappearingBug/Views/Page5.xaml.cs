namespace MauiMoreappearingBug.Views;

public partial class Page5 : ContentPage
{
	public Page5()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}