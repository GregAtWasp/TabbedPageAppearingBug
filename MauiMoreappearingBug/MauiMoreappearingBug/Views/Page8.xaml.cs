namespace MauiMoreappearingBug.Views;

public partial class Page8 : ContentPage
{
	public Page8()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("Appearing triggered on " + Title);
    }
}