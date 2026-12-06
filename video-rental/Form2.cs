using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace video_rental
{

    public partial class Form2 : Form
    {
        private DatabaseAccess? dbAccess;
        private DatabaseAccess DbAccess => dbAccess ??= new DatabaseAccess();
        Form1? register;

        public Form2()
        {
            InitializeComponent();
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            button3.Click += button3_Click_1;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox4.KeyDown += textBox4_KeyDown;
            listBox3.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            textBox3.KeyDown += textBox3_KeyDown;
            textBox5.KeyDown += textBox5_KeyDown;
            listBox2.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            button5.Click += button5_Click;
            textBox10.KeyDown += textBox10_KeyDown;
            textBox6.KeyDown += textBox6_KeyDown;
            UpdateMovieDetails();
            RefreshMovieList();
            RefreshBoxSetList();
            RefreshVideoGameList();
        }

        public Form2(Form1 register) : this()
        {
            this.register = register;

            this.FormClosed += (sender, e) =>
            {
                register.Show();
            };
        }

        private void RefreshMovieList()
        {
            listBox1.DisplayMember = nameof(Movie.Title);
            listBox1.DataSource = DbAccess.ListMovies();
        }

        private void listBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateMovieDetails();
        }

        private void textBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateSelectedMovieCopies(totalCopies: textBox1.Text);
            }
        }

        private void textBox4_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateSelectedMovieCopies(availableCopies: textBox4.Text);
            }
        }

        private void UpdateSelectedMovieCopies(string? totalCopies = null, string? availableCopies = null)
        {
            if (listBox1.SelectedItem is not Movie movie)
            {
                MessageBox.Show("Select a movie before updating its copies.");
                return;
            }

            int updatedTotalCopies = movie.TotalCopies;
            int updatedAvailableCopies = movie.AvailableCopies;

            if (totalCopies is not null && (!int.TryParse(totalCopies, out updatedTotalCopies) || updatedTotalCopies < 0))
            {
                MessageBox.Show("no negatives");
                return;
            }

            if (availableCopies is not null && (!int.TryParse(availableCopies, out updatedAvailableCopies) || updatedAvailableCopies < 0))
            {
                MessageBox.Show("u cant have negative copies bruh.");
                return;
            }

            if (updatedAvailableCopies > updatedTotalCopies)
            {
                MessageBox.Show("how u gon have more available than we own bruh.");
                return;
            }

            if (!DbAccess.UpdateMovieCopies(movie.ID, updatedAvailableCopies, updatedTotalCopies))
            {
                return;
            }

            movie.TotalCopies = updatedTotalCopies;
            movie.AvailableCopies = updatedAvailableCopies;
            UpdateMovieDetails();
        }

        private void UpdateMovieDetails()
        {
            if (listBox1.SelectedItem is Movie movie)
            {
                label34.Text = $"Title: {movie.Title}";
                label40.Text = $"Rating: {movie.Rating}";
                label38.Text = $"Release year: {movie.ReleaseYear}";
                label39.Text = $"Length: {movie.Length} minutes";
                label41.Text = $"Format: {movie.Format}";
                label37.Text = $"Available copies: {movie.AvailableCopies}";
                label42.Text = $"Total copies: {movie.TotalCopies}";
                label18.Text = $"{movie.TotalCopies}";
                label17.Text = $"{movie.AvailableCopies}";
                return;
            }

            label34.Text = "Title:";
            label40.Text = "Rating:";
            label38.Text = "Release year:";
            label39.Text = "Length:";
            label41.Text = "Format:";
            label37.Text = "Available copies:";
            label42.Text = "Total copies:";
        }

        private void RefreshBoxSetList()
        {
            listBox3.DisplayMember = nameof(BoxSet.Title);
            listBox3.DataSource = DbAccess.ListBoxSets();
        }

        private void RefreshVideoGameList()
        {
            listBox2.DisplayMember = nameof(VideoGame.Title);
            listBox2.DataSource = DbAccess.ListVideoGames();
        }

        private void listBox3_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateShowLabels();
        }

        private void listBox2_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateGameLabels();
        }

        private void textBox3_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateShowCopies(totalCopies: textBox3.Text);
            }
        }

        private void textBox5_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateShowCopies(availableCopies: textBox5.Text);
            }
        }

        private void textBox10_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateGameCopies(totalCopies: textBox10.Text);
            }
        }

        private void textBox6_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UpdateGameCopies(availableCopies: textBox6.Text);
            }
        }

        private void UpdateShowCopies(string? totalCopies = null, string? availableCopies = null)
        {
            if (listBox3.SelectedItem is not BoxSet show)
            {
                MessageBox.Show("Select a show before updating its copies.");
                return;
            }

            if (!TryUpdateCopyCounts(show.TotalCopies, show.AvailableCopies, totalCopies, availableCopies, out int updatedTotal, out int updatedAvailable))
            {
                return;
            }

            if (!DbAccess.UpdateBoxSetCopies(show.ID, updatedAvailable, updatedTotal))
            {
                return;
            }

            show.TotalCopies = updatedTotal;
            show.AvailableCopies = updatedAvailable;
            UpdateShowLabels();
        }

        private void UpdateGameCopies(string? totalCopies = null, string? availableCopies = null)
        {
            if (listBox2.SelectedItem is not VideoGame game)
            {
                MessageBox.Show("Select a game before updating its copies.");
                return;
            }

            if (!TryUpdateCopyCounts(game.TotalCopies, game.AvailableCopies, totalCopies, availableCopies, out int updatedTotal, out int updatedAvailable))
            {
                return;
            }

            if (!DbAccess.UpdateVideoGameCopies(game.ID, updatedAvailable, updatedTotal))
            {
                return;
            }

            game.TotalCopies = updatedTotal;
            game.AvailableCopies = updatedAvailable;
            UpdateGameLabels();
        }

        private static bool TryUpdateCopyCounts(int currentTotal, int currentAvailable, string? totalCopies, string? availableCopies, out int updatedTotal, out int updatedAvailable)
        {
            updatedTotal = currentTotal;
            updatedAvailable = currentAvailable;

            if (totalCopies is not null && (!int.TryParse(totalCopies, out updatedTotal) || updatedTotal < 0))
            {
                MessageBox.Show("cant have neg copies");
                return false;
            }

            if (availableCopies is not null && (!int.TryParse(availableCopies, out updatedAvailable) || updatedAvailable < 0))
            {
                MessageBox.Show("invalid number of copies");
                return false;
            }

            if (updatedAvailable > updatedTotal)
            {
                MessageBox.Show("according to you, we got more available copies than we own?");
                return false;
            }

            return true;
        }

        private void UpdateShowLabels()
        {
            if (listBox3.SelectedItem is BoxSet show)
            {
                label19.Text = $"{show.TotalCopies}";
                label20.Text = $"{show.AvailableCopies}";
                label43.Text = $"Title: {show.Title}";
                label49.Text = $"Rating: {show.Rating}";
                label48.Text = $"Release Year: {show.ReleaseYear}";
                label47.Text = $"Format: {show.Format}";
                label46.Text = $"Seasons: {show.Seasons}";
                label45.Text = $"Discs Included: {show.DiscsIncluded}";
                return;
            }

            label19.Text = string.Empty;
            label20.Text = string.Empty;
            label43.Text = "Title:";
            label49.Text = "Rating:";
            label48.Text = "Release Year:";
            label47.Text = "Format:";
            label46.Text = "Seasons:";
            label45.Text = "Discs Included:";
        }

        private void UpdateGameLabels()
        {
            if (listBox2.SelectedItem is VideoGame game)
            {
                label16.Text = $"{game.TotalCopies}";
                label15.Text = $"{game.AvailableCopies}";
                label51.Text = $"Title: {game.Title}";
                label52.Text = $"ESRB Rating: {game.Rating}";
                label53.Text = $"Release Year: {game.ReleaseYear}";
                label54.Text = $"Platform: {game.Platform}";
                label55.Text = $"Multiplayer Info: {game.MultiplayerInfo}";
                label56.Text = $"Available Copies: {game.AvailableCopies}";
                label57.Text = $"Total Copies: {game.TotalCopies}";
                return;
            }

            label16.Text = string.Empty;
            label15.Text = string.Empty;
            label51.Text = "Title:";
            label52.Text = "ESRB Rating:";
            label53.Text = "Release Year:";
            label54.Text = "Platform:";
            label55.Text = "Multiplayer Info:";
            label56.Text = "Available Copies:";
            label57.Text = "Total Copies:";
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            Movie movie = new Movie();
            movie.Title = tbxTitle.Text;
            int.TryParse(tbxAddedToInv.Text, out int totalCopies);
            movie.TotalCopies = totalCopies;
            movie.AvailableCopies = totalCopies;
            movie.Rating = comboBox5.SelectedItem?.ToString() ?? string.Empty;
            movie.releaseYear = int.TryParse(textBox13.Text, out int releaseYear) ? releaseYear : 0;
            movie.format = comboBox6.SelectedItem?.ToString() ?? string.Empty;
            movie.length = double.TryParse(textBox17.Text, out double length) ? length : 0.0;
            DbAccess.AddMovie(movie);
            RefreshMovieList();
        }

        private void btnAddShow_Click(object sender, EventArgs e)
        {
            BoxSet boxset = new BoxSet();
            boxset.Title = tbxTitle.Text;
            int.TryParse(tbxAddedToInv.Text, out int totalCopies);
            boxset.TotalCopies = totalCopies;
            DbAccess.AddBoxSet(boxset);
            RefreshBoxSetList();
        }

        private void btnAddGame_Click(object sender, EventArgs e)
        {
            VideoGame game = new VideoGame();
            game.Title = tbxTitle.Text;
            int.TryParse(tbxAddedToInv.Text, out int totalCopies);
            game.TotalCopies = totalCopies;
            DbAccess.AddVideoGame(game);
            RefreshVideoGameList();
        }

        private void tbxTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCopies_Click(object sender, EventArgs e)
        {

        }

        private void tbxTitle_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            BoxSet boxset = new BoxSet();
            boxset.Title = textBox7.Text;
            int.TryParse(textBox9.Text, out int totalCopies);
            boxset.TotalCopies = totalCopies;
            boxset.AvailableCopies = totalCopies;
            boxset.Rating = comboBox3.SelectedItem?.ToString() ?? string.Empty;
            boxset.releaseYear = int.TryParse(textBox15.Text, out int releaseYear) ? releaseYear : 0;
            boxset.format = comboBox4.SelectedItem?.ToString() ?? string.Empty;
            boxset.seasons = textBox12.Text ?? string.Empty;
            boxset.discsIncluded = int.TryParse(textBox16.Text, out int discsIncluded) ? discsIncluded : 0;
            DbAccess.AddBoxSet(boxset);
            RefreshBoxSetList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VideoGame game = new VideoGame();
            game.Title = textBox2.Text;
            int.TryParse(textBox8.Text, out int totalCopies);
            game.TotalCopies = totalCopies;
            game.AvailableCopies = totalCopies;
            game.rating = comboBox1.SelectedItem?.ToString();
            game.releaseYear = int.TryParse(textBox11.Text, out int releaseYear) ? releaseYear : 0;
            game.platform = textBox14.Text ?? string.Empty;
            game.multiplayerInfo = comboBox2.SelectedItem?.ToString() ?? string.Empty;//multiplayer info
            DbAccess.AddVideoGame(game);
            RefreshVideoGameList();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not Movie movie)
            {
                MessageBox.Show("Select a movie to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{movie.Title}'?",
                "Delete Movie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            if (DbAccess.DeleteMovie(movie.ID))
            {
                RefreshMovieList();
                UpdateMovieDetails();
            }
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            if (listBox2.SelectedItem is not VideoGame game)
            {
                MessageBox.Show("Select a game to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{game.Title}'?",
                "Delete Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            if (DbAccess.DeleteVideoGame(game.ID))
            {
                RefreshVideoGameList();
                UpdateGameLabels();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox3.SelectedItem is not BoxSet show)
            {
                MessageBox.Show("Select a box set to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{show.Title}'?",
                "Delete Box Set",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
            {
                return;
            }

            if (DbAccess.DeleteBoxSet(show.ID))
            {
                RefreshBoxSetList();
                UpdateShowLabels();
            }
        }
    }
}
