using Newtonsoft.Json;
using System.Collections.ObjectModel;
using Microsoft.Maui.Storage;

namespace Moviehub
{
    public partial class FertigGesehenViewModel
    {
        public ObservableCollection<Movie> Movies { get; set; } = new ObservableCollection<Movie>();

        public FertigGesehenViewModel()
        {
            // Filme aus Preferences laden, wenn vorhanden
            LoadMoviesFromPreferences();
        }

        // Filme aus Preferences laden
        private void LoadMoviesFromPreferences()
        {
            string jsonMovies = Preferences.Get("Movies", "[]");
            var savedMovies = JsonConvert.DeserializeObject<ObservableCollection<Movie>>(jsonMovies);
            foreach (var movie in savedMovies)
            {
                Movies.Add(movie);
            }
        }

        // Film löschen
        public void RemoveMovie(Movie movie)
        {
            Movies.Remove(movie);

            // Aktualisiere die gespeicherten Filme in Preferences
            SaveMoviesToPreferences();
        }

        // Filme in Preferences speichern
        private void SaveMoviesToPreferences()
        {
            string jsonMovies = JsonConvert.SerializeObject(Movies);
            Preferences.Set("Movies", jsonMovies);
        }
    }

    public class Movie
    {
        public string Title { get; set; }
        public string Comment { get; set; }
        public string Rating { get; set; }
        public string Provider { get; set; }
        public string Image { get; set; }
    }
}
