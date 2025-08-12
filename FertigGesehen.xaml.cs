namespace Moviehub
{
    public partial class FertigGesehen : ContentPage
    {
        private FertigGesehenViewModel _viewModel;

        public FertigGesehen()
        {
            InitializeComponent();
            _viewModel = new FertigGesehenViewModel();
            BindingContext = _viewModel;
        }

        // Methode zum Löschen eines Films
        private void OnDeleteMovieClicked(object sender, EventArgs e)
        {
            // Der Film, der gelöscht werden soll, wird durch das CommandParameter erhalten
            if (sender is Button button && button.CommandParameter is Movie movie)
            {
                _viewModel.RemoveMovie(movie); // Film aus der Liste entfernen
            }
        }

        private async void OnAddMovieButtonClicked(object sender, EventArgs e)
        {
            // AddMoviePage als Modal öffnen
            await Navigation.PushModalAsync(new FertigGesehenAddMoviePage(_viewModel));
        }

        private async void Watchplan_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Watchplan");
        }

        private async void MomentanAmSchauen_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("MomentanAmSchauen");
        }

        private async void Homepage_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Homepage");
        }
    }
}
