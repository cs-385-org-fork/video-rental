using System.Reflection.Emit;

namespace video_rental {
    public partial class Form1 : Form
    {
        DatabaseAccess dbAccess = new DatabaseAccess();
        int currentUser = -1; // ID of the current user, -1 means user isn't logged in

        public Form1()
        {
            InitializeComponent();

            this.VisibleChanged += Form1_VisibleChanged;

            dbAccess.InitializeDatabase();

            refreshLists();

            lbxCart.DisplayMember = "Title";
            lbxMovies.DisplayMember = "Title";

            //Adds Text wrapping to the tab
            lblItemInfo1.MaximumSize = new Size(200, 0);
            lblItemInfoCart.MaximumSize = new Size(250, 0);
            lblItemInfoCart.Text = "";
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

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (lbxVideoGames.SelectedIndex != -1)
            {
                if (!lbxCart.Items.Contains(lbxVideoGames.SelectedItem))
                {
                    lbxCart.Items.Add(lbxVideoGames.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
            else if (lbxBoxSets.SelectedIndex != -1)
            {
                if (!lbxCart.Items.Contains(lbxBoxSets.SelectedItem))
                {
                    lbxCart.Items.Add(lbxBoxSets.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
            else if (lbxMovies.SelectedIndex != -1)
            {
                if (!lbxCart.Items.Contains(lbxMovies.SelectedItem))
                {
                    lbxCart.Items.Add(lbxMovies.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
        }

        private void lbxCart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxCart.SelectedIndex != -1)
            {
                if (lbxCart.SelectedItem is VideoGame selectedVideoGame)
                {
                    lblItemInfoCart.Text = "Type: Video Game \nTitle: " + selectedVideoGame.Title + "\nESRB Rating: " + selectedVideoGame.Rating.ToString() + "\nRelease Year: " + selectedVideoGame.ReleaseYear + "\nPlatform: " + selectedVideoGame.platform + "\nMultiplayer: " + selectedVideoGame.multiplayerInfo + "\nAvailable Copies: " + selectedVideoGame.availableCopies;
                }
                else if (lbxCart.SelectedItem is BoxSet selectedBoxSet)
                {
                    lblItemInfoCart.Text = "Type: Show \nTitle: " + selectedBoxSet.Title + "\nRating: " + selectedBoxSet.Rating.ToString() + "\nRelease Year: " + selectedBoxSet.ReleaseYear + "\nSeasons: " + selectedBoxSet.seasons + "\nDiscs: " + selectedBoxSet.discsIncluded + "\nFormat: " + selectedBoxSet.format + "\nAvailable Copies: " + selectedBoxSet.availableCopies;
                }
                else if (lbxCart.SelectedItem is Movie selectedMovie)
                {
                    lblItemInfoCart.Text = "Type: Movie \nTitle: " + selectedMovie.Title + "\nRating: " + selectedMovie.Rating + "\nRelease Year: " + selectedMovie.ReleaseYear + "\nLength: " + selectedMovie.Length + " minutes. \nFormat: " + selectedMovie.format + "\nAvailable Copies: " + selectedMovie.availableCopies;
                }
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (lbxCart.Items.Count != 0)
            {
                foreach (var item in lbxCart.Items)
                {
                    if (item is BoxSet currentBoxSet)
                    {
                        currentBoxSet.availableCopies--;
                        dbAccess.UpdateVideoGameCopies(currentBoxSet.ID, currentBoxSet.availableCopies, currentBoxSet.totalCopies);
                    }
                    else if (item is Movie currentMovie)
                    {
                        currentMovie.availableCopies--;
                        dbAccess.UpdateVideoGameCopies(currentMovie.ID, currentMovie.availableCopies, currentMovie.totalCopies);
                    }
                    else if (item is VideoGame currentVideoGame)
                    {
                        currentVideoGame.availableCopies--;
                        dbAccess.UpdateVideoGameCopies(currentVideoGame.ID, currentVideoGame.availableCopies, currentVideoGame.totalCopies);
                    }
                }
            }
            lbxCart.Items.Clear();
            //Refresh the lists
            refreshLists();
        }

        private void refreshLists()
        {
            lbxMovies.Items.Clear();
            lbxBoxSets.Items.Clear();
            lbxVideoGames.Items.Clear();

            List<Movie> movieList = dbAccess.ListMovies();
            List<VideoGame> gameList = dbAccess.ListVideoGames();
            List<BoxSet> showList = dbAccess.ListBoxSets();

            foreach (var item in movieList.OrderBy(x => x.Title))
            {
                if (item.availableCopies > 0) { lbxMovies.Items.Add(item); }
            }
            lbxBoxSets.DisplayMember = "Title";
            foreach (var item in showList.OrderBy(x => x.Title))
            {
                if (item.availableCopies > 0) { lbxBoxSets.Items.Add(item); }
            }
            lbxVideoGames.DisplayMember = "Title";
            foreach (var item in gameList.OrderBy(x => x.Title))
            {
                if (item.availableCopies > 0) { lbxVideoGames.Items.Add(item); }
            }
        }

        private void Form1_VisibleChanged(object sender, EventArgs e)
        {
               refreshLists();
        }
    }
}
