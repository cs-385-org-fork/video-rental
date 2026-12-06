using System.Reflection.Emit;

namespace video_rental {
    public partial class Form1 : Form
    {
        DatabaseAccess dbAccess = new DatabaseAccess();
        int currentUser = -1; // ID of the current user, -1 means user isn't logged in

        public Form1()
        {
            InitializeComponent();

            dbAccess.InitializeDatabase();
            List<Movie> movieList = dbAccess.ListMovies();
            List<VideoGame> gameList = dbAccess.ListVideoGames();
            List<BoxSet> showList = dbAccess.ListBoxSets();

            lbxMovies.DisplayMember = "Title";
            foreach (var item in movieList)
            {
                lbxMovies.Items.Add(item);
            }
            lbxBoxSets.DisplayMember = "Title";
            foreach (var item in showList)
            {
                lbxBoxSets.Items.Add(item);
            }
            lbxVideoGames.DisplayMember = "Title";
            foreach (var item in gameList)
            {
                lbxVideoGames.Items.Add(item);
            }
            //Adds Text wrapping to the tab
            lblItemInfo1.MaximumSize = new Size(200, 0);
        }


        private void button2_Click(object sender, EventArgs e)
        {
            new Form2(this).Show();
            this.Hide();
        }

        private void tabAccount_Enter(object sender, EventArgs e)
        {
            if (currentUser == -1)
            {
                (new Login()).Show();
            }
        }

        private void lbxMovies_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lbxMovies.SelectedIndex != -1)
            {
                lbxBoxSets.ClearSelected();
                lbxVideoGames.ClearSelected();
                if (lbxMovies.SelectedItem is Movie selectedMovie)
                {
                    lblItemInfo1.Text = "Title: " + selectedMovie.Title + "\nRating: " + selectedMovie.Rating + "\nRelease Year: " + selectedMovie.ReleaseYear + "\nLength: " + selectedMovie.Length + " minutes. \nFormat: " + selectedMovie.format + "\nAvailable Copies: " + selectedMovie.availableCopies;
                }
            }
        }

        private void lbxBoxSets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxBoxSets.SelectedIndex != -1)
            {
                lbxMovies.ClearSelected();
                lbxVideoGames.ClearSelected();
                if (lbxBoxSets.SelectedItem is BoxSet selectedBoxSet)
                {
                    lblItemInfo1.Text = "Title: " + selectedBoxSet.Title + "\nRating: " + selectedBoxSet.Rating.ToString() + "\nRelease Year: " + selectedBoxSet.ReleaseYear + "\nSeasons: " + selectedBoxSet.seasons + "\nDiscs: " + selectedBoxSet.discsIncluded + "\nFormat: " + selectedBoxSet.format + "\nAvailable Copies: " + selectedBoxSet.availableCopies;
                }
            }
        }

        private void lbxVideoGames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxVideoGames.SelectedIndex != -1)
            {
                lbxMovies.ClearSelected();
                lbxBoxSets.ClearSelected();
                if (lbxVideoGames.SelectedItem is VideoGame selectedVideoGame)
                {
                    lblItemInfo1.Text = "Title: " + selectedVideoGame.Title + "\nESRB Rating: " + selectedVideoGame.Rating.ToString() + "\nRelease Year: " + selectedVideoGame.ReleaseYear + "\nPlatform: " + selectedVideoGame.platform + "\nMultiplayer: " + selectedVideoGame.multiplayerInfo + "\nAvailable Copies: " + selectedVideoGame.availableCopies;
                }
            }
        }
    }
}
