using Microsoft.Maui.Storage;
using Newtonsoft.Json;

namespace Moviehub
{
    public partial class FertigGesehenAddMoviePage : ContentPage
    {
        private FertigGesehenViewModel _viewModel;

        public FertigGesehenAddMoviePage(FertigGesehenViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        private async void OnAddMovieClicked(object sender, EventArgs e)
        {
            // Eingaben auslesen
            string title = TitleEntry.Text;
            string comment = CommentEntry.Text;
            string rating = RatingEntry.Text;
            string provider = ProviderEntry.Text;

            // Fehler prüfen
            if (string.IsNullOrWhiteSpace(title))
            {
                await DisplayAlert("Fehler", "Der Filmtitel ist erforderlich.", "OK");
                return;
            }

            // Film hinzufügen (im ViewModel)
            _viewModel.Movies.Add(new Movie
            {
                Title = title,
                Comment = comment,
                Rating = rating,
                Provider = provider,
            });

            // Speichern der Filme in Preferences (als JSON)
            string jsonMovies = JsonConvert.SerializeObject(_viewModel.Movies);
            Preferences.Set("Movies", jsonMovies);

            // Popup schließen
            await Navigation.PopModalAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}
