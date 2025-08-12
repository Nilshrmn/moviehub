namespace Moviehub;

public partial class Homepage : ContentPage
{
	public Homepage()
	{
		InitializeComponent();
	}


    private async void MomentanAmSchauen_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("MomentanAmSchauen");
    }

    private async void FertigGesehen_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("FertigGesehen");
    }

    private async void Watchplan_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Watchplan");
    }
}