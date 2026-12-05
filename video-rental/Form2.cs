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
    }
}
