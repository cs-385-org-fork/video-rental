using Microsoft.VisualBasic;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;

namespace video_rental {
    public partial class Form1 : Form {
        DatabaseAccess dbAccess = new DatabaseAccess();
        private const string SaltStr = "2566e148 - 2216 - 48ce-81c0-bc5aeca5f8b1";
        int currentUser = -1; // ID of the current user, -1 means user isn't logged in

        public Form1() {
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


        private void button2_Click(object sender, EventArgs e) {
            new Form2(this).Show();
            this.Hide();
        }

        private void tabAccount_Enter(object sender, EventArgs e) {
            if (currentUser == -1) { // if no user is logged in,
                lblUserName.Visible = false;
                btnLogOut.Visible = false;
                btnOpenAdmin.Visible = false;
                lblCurrentlyCheckedOut.Visible = false;
                lbxCurrentlyCheckedOut.Visible = false;
                lblPrevCheckedOut.Visible = false;
                lbxPrevCheckedOut.Visible = false;
                lblAccItemInfo.Visible = false;
                lblAccItemInfoTitle.Visible = false;
                btnReturnItem.Visible = false;

                lblLoginUsername.Visible = true;
                tbxUsername.Visible = true;
                lblPassword.Visible = true;
                tbxPassword.Visible = true;
                btnLogin.Visible = true;
                btnCreateUser.Visible = true;
            }
            else {
                lblLoginUsername.Visible = false;
                tbxUsername.Visible = false;
                lblPassword.Visible = false;
                tbxPassword.Visible = false;
                btnLogin.Visible = false;
                btnCreateUser.Visible = false;

                lblUserName.Visible = true;
                btnLogOut.Visible = true;
                btnOpenAdmin.Visible = false;
                lblCurrentlyCheckedOut.Visible = true;
                lbxCurrentlyCheckedOut.Visible = true;
                lblPrevCheckedOut.Visible = true;
                lbxPrevCheckedOut.Visible = true;
                lblAccItemInfo.Visible = true;
                lblAccItemInfoTitle.Visible = true;
                btnReturnItem.Visible = true;

                lblUserName.Text = dbAccess.GetUser(currentUser).UserName;
                if (dbAccess.GetUser(currentUser).Admin) { // if the user is an admin,
                    btnOpenAdmin.Visible = true; // show admin panel button
                }

                // refresh lbxCurrentlyCheckedOut
                List<Transaction> currentlyCheckedOut = dbAccess.GetCustomerCurrentTransactions(currentUser);
                if (currentlyCheckedOut.Count != 0) {
                    lbxCurrentlyCheckedOut.Items.Clear();
                    foreach (var trans in currentlyCheckedOut) {
                        switch (dbAccess.GetItemType(trans.InventoryItemID)) {
                            case (MediaType.Movie):
                                Movie mov = dbAccess.GetMovieByItem(trans.InventoryItemID);
                                lbxCurrentlyCheckedOut.Items.Add(mov.Title + "    Due: " + trans.DateDue.ToShortDateString());
                                break;
                            case (MediaType.BoxSet):
                                BoxSet box = dbAccess.GetBoxSetByItem(trans.InventoryItemID);
                                lbxCurrentlyCheckedOut.Items.Add(box.Title + "    Due: " + trans.DateDue.ToShortDateString());
                                break;
                            case (MediaType.VideoGame):
                                VideoGame game = dbAccess.GetVideoGameByItem(trans.InventoryItemID);
                                lbxCurrentlyCheckedOut.Items.Add(game.Title + "    Due: " + trans.DateDue.ToShortDateString());
                                break;
                        }
                    }
                }

                // refresh lbxPrevCheckedOut
                List<Transaction> prevCheckedOut = dbAccess.GetCustomerReturnedTransactions(currentUser);
                if (prevCheckedOut.Count != 0) {
                    lbxPrevCheckedOut.Items.Clear();
                    foreach (var trans in prevCheckedOut) {
                        switch (dbAccess.GetItemType(trans.InventoryItemID)) {
                            case (MediaType.Movie):
                                Movie mov = dbAccess.GetMovieByItem(trans.InventoryItemID);
                                lbxPrevCheckedOut.Items.Add(mov.Title + "    " + trans.DateCheckedOut.ToShortDateString());
                                break;
                            case (MediaType.BoxSet):
                                BoxSet box = dbAccess.GetBoxSetByItem(trans.InventoryItemID);
                                lbxPrevCheckedOut.Items.Add(box.Title + "    " + trans.DateCheckedOut.ToShortDateString());
                                break;
                            case (MediaType.VideoGame):
                                VideoGame game = dbAccess.GetVideoGameByItem(trans.InventoryItemID);
                                lbxPrevCheckedOut.Items.Add(game.Title + "    " + trans.DateCheckedOut.ToShortDateString());
                                break;
                        }
                    }
                }
            }
        }

        private void lbxCurrentlyCheckedOut_Click(object sender, EventArgs e) {
            List<Transaction> currentlyCheckedOut = dbAccess.GetCustomerCurrentTransactions(currentUser);
            if (lbxCurrentlyCheckedOut.SelectedIndex != -1) {
                int itemID = currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].InventoryItemID;
                if ( dbAccess.GetItemType(itemID) == MediaType.VideoGame ) {
                    VideoGame game = dbAccess.GetVideoGameByItem(itemID);
                    lblAccItemInfo.Text = "Type: Video Game \nTitle: " + game.Title + "\nESRB Rating: " + game.Rating.ToString() + "\nRelease Year: " + game.ReleaseYear + "\nPlatform: " + game.platform + "\nMultiplayer: " + game.multiplayerInfo + "\n\nDate Checked Out: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
                else if ( dbAccess.GetItemType(itemID) == MediaType.BoxSet ) {
                    BoxSet box = dbAccess.GetBoxSetByItem(itemID);
                    lblAccItemInfo.Text = "Type: Show \nTitle: " + box.Title + "\nRating: " + box.Rating.ToString() + "\nRelease Year: " + box.ReleaseYear + "\nSeasons: " + box.seasons + "\nDiscs: " + box.discsIncluded + "\nFormat: " + box.format + "\n\nDate Checked Out: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
                else if ( dbAccess.GetItemType(itemID) == MediaType.Movie ) {
                    Movie mov = dbAccess.GetMovieByItem(itemID);
                    lblAccItemInfo.Text = "Type: Movie \nTitle: " + mov.Title + "\nRating: " + mov.Rating + "\nRelease Year: " + mov.ReleaseYear + "\nLength: " + mov.Length + " minutes. \nFormat: " + mov.format + "\n\nDate Checked Out: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
            }
        }

        private void lbxPrevCheckedOut_Click(object sender, EventArgs e) {
            List<Transaction> prevCheckedOut = dbAccess.GetCustomerReturnedTransactions(currentUser);
            if (lbxPrevCheckedOut.SelectedIndex != -1) {
                int itemID = prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].InventoryItemID;
                if (dbAccess.GetItemType(itemID) == MediaType.VideoGame) {
                    VideoGame game = dbAccess.GetVideoGameByItem(itemID);
                    lblAccItemInfo.Text = "Type: Video Game \nTitle: " + game.Title + "\nESRB Rating: " + game.Rating.ToString() + "\nRelease Year: " + game.ReleaseYear + "\nPlatform: " + game.platform + "\nMultiplayer: " + game.multiplayerInfo + "\n\nDate Checked Out: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
                else if (dbAccess.GetItemType(itemID) == MediaType.BoxSet) {
                    BoxSet box = dbAccess.GetBoxSetByItem(itemID);
                    lblAccItemInfo.Text = "Type: Show \nTitle: " + box.Title + "\nRating: " + box.Rating.ToString() + "\nRelease Year: " + box.ReleaseYear + "\nSeasons: " + box.seasons + "\nDiscs: " + box.discsIncluded + "\nFormat: " + box.format + "\n\nDate Checked Out: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
                else if (dbAccess.GetItemType(itemID) == MediaType.Movie) {
                    Movie mov = dbAccess.GetMovieByItem(itemID);
                    lblAccItemInfo.Text = "Type: Movie \nTitle: " + mov.Title + "\nRating: " + mov.Rating + "\nRelease Year: " + mov.ReleaseYear + "\nLength: " + mov.Length + " minutes. \nFormat: " + mov.format + "\n\nDate Checked Out: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateCheckedOut.ToShortDateString() + "\nDate Due: " + prevCheckedOut[lbxPrevCheckedOut.SelectedIndex].DateDue.ToShortDateString();
                }
            }
        }

        private void btnReturnItem_Click(object sender, EventArgs e) {
            List<Transaction> currentlyCheckedOut = dbAccess.GetCustomerCurrentTransactions(currentUser);
            if (lbxCurrentlyCheckedOut.SelectedIndex != -1) {
                int itemID = currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].InventoryItemID;
                int transID = currentlyCheckedOut[lbxCurrentlyCheckedOut.SelectedIndex].TransactionID;

                if(dbAccess.GetItemType(itemID) == MediaType.VideoGame) {
                    VideoGame game = dbAccess.GetVideoGameByItem(itemID);
                    dbAccess.UpdateVideoGameCopies(game.ID, (game.AvailableCopies + 1), game.TotalCopies);
                }
                else if (dbAccess.GetItemType(itemID) == MediaType.BoxSet) {
                    BoxSet box = dbAccess.GetBoxSetByItem(itemID);
                    dbAccess.UpdateBoxSetCopies(box.ID, (box.AvailableCopies + 1), box.TotalCopies);
                }
                else if (dbAccess.GetItemType(itemID) == MediaType.Movie) {
                    Movie mov = dbAccess.GetMovieByItem(itemID);
                    dbAccess.UpdateMovieCopies(mov.ID, (mov.AvailableCopies + 1), mov.TotalCopies);
                }

                dbAccess.ReturnItem(transID);
                tabAccount_Enter(sender, e); // refresh My Account tab
            }
            else {
                MessageBox.Show("Please select an item to return.");
            }
        }

        public string Salt(string word) {
            Stream wordAndSalt = new MemoryStream(Encoding.UTF8.GetBytes(word + SaltStr));

            SHA256 hash = SHA256.Create();
            byte[] hashValue = hash.ComputeHash(wordAndSalt);

            return (BitConverter.ToString(hashValue));
        }

        private void btnCreateUser_Click(object sender, EventArgs e) {
            bool isAdmin;
            DialogResult result;
            result = MessageBox.Show("Is the new user an administrator?", "Administrator", MessageBoxButtons.YesNo);
            if (result == System.Windows.Forms.DialogResult.Yes) {
                isAdmin = true;
            }
            else {
                isAdmin = false;
            }

            string pword = Salt(tbxPassword.Text + SaltStr);
            dbAccess.CreateUser(tbxUsername.Text, pword, isAdmin);
        }

        private void btnLogin_Click(object sender, EventArgs e) {
            if (dbAccess.LogIn(tbxUsername.Text) == Salt(tbxPassword.Text + SaltStr)) {
                MessageBox.Show("Login Successful!");

                currentUser = dbAccess.GetUserByName(tbxUsername.Text).ID;
                tabAccount_Enter(sender, e); // refresh My Account tab
            }
            else {
                MessageBox.Show("Failed to log in. Incorrect Username or Password?");
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e) {
            currentUser = -1;
            tabAccount_Enter(sender, e); // refresh My Account tab
        }

        private void lbxMovies_SelectedIndexChanged(object sender, EventArgs e) {

            if (lbxMovies.SelectedIndex != -1) {
                lbxBoxSets.ClearSelected();
                lbxVideoGames.ClearSelected();
                if (lbxMovies.SelectedItem is Movie selectedMovie) {
                    lblItemInfo1.Text = "Title: " + selectedMovie.Title + "\nRating: " + selectedMovie.Rating + "\nRelease Year: " + selectedMovie.ReleaseYear + "\nLength: " + selectedMovie.Length + " minutes. \nFormat: " + selectedMovie.format + "\nAvailable Copies: " + selectedMovie.availableCopies;
                }
            }
        }

        private void lbxBoxSets_SelectedIndexChanged(object sender, EventArgs e) {
            if (lbxBoxSets.SelectedIndex != -1) {
                lbxMovies.ClearSelected();
                lbxVideoGames.ClearSelected();
                if (lbxBoxSets.SelectedItem is BoxSet selectedBoxSet) {
                    lblItemInfo1.Text = "Title: " + selectedBoxSet.Title + "\nRating: " + selectedBoxSet.Rating.ToString() + "\nRelease Year: " + selectedBoxSet.ReleaseYear + "\nSeasons: " + selectedBoxSet.seasons + "\nDiscs: " + selectedBoxSet.discsIncluded + "\nFormat: " + selectedBoxSet.format + "\nAvailable Copies: " + selectedBoxSet.availableCopies;
                }
            }
        }

        private void lbxVideoGames_SelectedIndexChanged(object sender, EventArgs e) {
            if (lbxVideoGames.SelectedIndex != -1) {
                lbxMovies.ClearSelected();
                lbxBoxSets.ClearSelected();
                if (lbxVideoGames.SelectedItem is VideoGame selectedVideoGame) {
                    lblItemInfo1.Text = "Title: " + selectedVideoGame.Title + "\nESRB Rating: " + selectedVideoGame.Rating.ToString() + "\nRelease Year: " + selectedVideoGame.ReleaseYear + "\nPlatform: " + selectedVideoGame.platform + "\nMultiplayer: " + selectedVideoGame.multiplayerInfo + "\nAvailable Copies: " + selectedVideoGame.availableCopies;
                }
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e) {
            if (lbxVideoGames.SelectedIndex != -1) {
                if (!lbxCart.Items.Contains(lbxVideoGames.SelectedItem)) {
                    lbxCart.Items.Add(lbxVideoGames.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
            else if (lbxBoxSets.SelectedIndex != -1) {
                if (!lbxCart.Items.Contains(lbxBoxSets.SelectedItem)) {
                    lbxCart.Items.Add(lbxBoxSets.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
            else if (lbxMovies.SelectedIndex != -1) {
                if (!lbxCart.Items.Contains(lbxMovies.SelectedItem)) {
                    lbxCart.Items.Add(lbxMovies.SelectedItem);
                    tabControl1.TabPages[1].Text = $"My Cart ({lbxCart.Items.Count})";
                }
            }
        }

        private void lbxCart_SelectedIndexChanged(object sender, EventArgs e) {
            if (lbxCart.SelectedIndex != -1) {
                if (lbxCart.SelectedItem is VideoGame selectedVideoGame) {
                    lblItemInfoCart.Text = "Type: Video Game \nTitle: " + selectedVideoGame.Title + "\nESRB Rating: " + selectedVideoGame.Rating.ToString() + "\nRelease Year: " + selectedVideoGame.ReleaseYear + "\nPlatform: " + selectedVideoGame.platform + "\nMultiplayer: " + selectedVideoGame.multiplayerInfo + "\nAvailable Copies: " + selectedVideoGame.availableCopies;
                }
                else if (lbxCart.SelectedItem is BoxSet selectedBoxSet) {
                    lblItemInfoCart.Text = "Type: Show \nTitle: " + selectedBoxSet.Title + "\nRating: " + selectedBoxSet.Rating.ToString() + "\nRelease Year: " + selectedBoxSet.ReleaseYear + "\nSeasons: " + selectedBoxSet.seasons + "\nDiscs: " + selectedBoxSet.discsIncluded + "\nFormat: " + selectedBoxSet.format + "\nAvailable Copies: " + selectedBoxSet.availableCopies;
                }
                else if (lbxCart.SelectedItem is Movie selectedMovie) {
                    lblItemInfoCart.Text = "Type: Movie \nTitle: " + selectedMovie.Title + "\nRating: " + selectedMovie.Rating + "\nRelease Year: " + selectedMovie.ReleaseYear + "\nLength: " + selectedMovie.Length + " minutes. \nFormat: " + selectedMovie.format + "\nAvailable Copies: " + selectedMovie.availableCopies;
                }
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e) {
            if (lbxCart.Items.Count != 0) {
                foreach (var item in lbxCart.Items) {
                    int currentItemID = -1;
                    double total = -1.0;
                    if (item is BoxSet currentBoxSet) {
                        currentBoxSet.availableCopies--;
                        dbAccess.UpdateBoxSetCopies(currentBoxSet.ID, currentBoxSet.availableCopies, currentBoxSet.totalCopies);
                        currentItemID = currentBoxSet.ID;
                        total = 2.00;
                    }
                    else if (item is Movie currentMovie) {
                        currentMovie.availableCopies--;
                        dbAccess.UpdateMovieCopies(currentMovie.ID, currentMovie.availableCopies, currentMovie.totalCopies);
                        currentItemID = currentMovie.ID;
                        total = 3.00;
                    }
                    else if (item is VideoGame currentVideoGame) {
                        currentVideoGame.availableCopies--;
                        dbAccess.UpdateVideoGameCopies(currentVideoGame.ID, currentVideoGame.availableCopies, currentVideoGame.totalCopies);
                        currentItemID = currentVideoGame.ID;
                        total = 1.50;
                    }

                    dbAccess.AddTransaction(DateTime.Now, (DateTime.Now + (new System.TimeSpan(7, 0, 0, 0))), total, currentItemID, currentUser, false);
                }
                tabCart.Text = "My Cart (0)";
            }
            lbxCart.Items.Clear();
            //Refresh the lists
            refreshLists();
        }

        private void refreshLists() {
            lbxMovies.Items.Clear();
            lbxBoxSets.Items.Clear();
            lbxVideoGames.Items.Clear();

            List<Movie> movieList = dbAccess.ListMovies();
            List<VideoGame> gameList = dbAccess.ListVideoGames();
            List<BoxSet> showList = dbAccess.ListBoxSets();

            foreach (var item in movieList.OrderBy(x => x.Title)) {
                if (item.availableCopies > 0) { lbxMovies.Items.Add(item); }
            }
            lbxBoxSets.DisplayMember = "Title";
            foreach (var item in showList.OrderBy(x => x.Title)) {
                if (item.availableCopies > 0) { lbxBoxSets.Items.Add(item); }
            }
            lbxVideoGames.DisplayMember = "Title";
            foreach (var item in gameList.OrderBy(x => x.Title)) {
                if (item.availableCopies > 0) { lbxVideoGames.Items.Add(item); }
            }
        }

        private void Form1_VisibleChanged(object sender, EventArgs e) {
            refreshLists();
        }

        
    }
}
