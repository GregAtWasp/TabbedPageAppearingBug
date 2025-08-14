namespace MauiMoreappearingBug.Views;

public partial class Page3 : ContentPage
{
	public Page3()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}