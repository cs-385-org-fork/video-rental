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
            UpdateMovieDetails();
            RefreshMovieList();
            RefreshBoxSetList();
            RefreshVideoGameList();
        }

        public Form2(Form1 register) : this()
        {
            this.register = register;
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
            boxset.rating = comboBox3.SelectedItem?.ToString().FirstOrDefault() ?? ' ';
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
    }
}
