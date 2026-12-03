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
        }

        public Form2(Form1 register) : this()
        {
            this.register = register;
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            Movie movie = new Movie();
            movie.Title = tbxTitle.Text;
            int.TryParse(tbxTotalCopies.Text, out int totalCopies);
            movie.TotalCopies = totalCopies;
            DbAccess.AddMovie(movie);
        }

        private void btnAddShow_Click(object sender, EventArgs e)
        {
            BoxSet boxset = new BoxSet();
            boxset.Title = tbxTitle.Text;
            int.TryParse(tbxTotalCopies.Text, out int totalCopies);
            boxset.TotalCopies = totalCopies;
            DbAccess.AddBoxSet(boxset);
        }

        private void btnAddGame_Click(object sender, EventArgs e)
        {
            VideoGame game = new VideoGame();
            game.Title = tbxTitle.Text;
            int.TryParse(tbxTotalCopies.Text, out int totalCopies);
            game.TotalCopies = totalCopies;
            DbAccess.AddVideoGame(game);
        }

        private void tbxTitle_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
