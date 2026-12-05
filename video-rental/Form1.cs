namespace video_rental {
    public partial class Form1 : Form {
        DatabaseAccess dbAccess = new DatabaseAccess();
        int currentUser = -1; // ID of the current user, -1 means user isn't logged in

        public Form1() {
            dbAccess.InitializeDatabase();
            List<Movie> movieList = dbAccess.ListMovies();
            List<Movie> showList = dbAccess.ListMovies();
            List<Movie> gameList = dbAccess.ListMovies();


            foreach (var item in movieList) {
                lbxMovies.Items.Add(item);
            }
            foreach (var item in showList) {
                lbxBoxSets.Items.Add(item);
            }
            foreach (var item in gameList) {
                lbxVideoGames.Items.Add(item);
            }

            InitializeComponent();
        }


        private void button2_Click(object sender, EventArgs e) {
            new Form2(this).Show();
            this.Hide();
        }

        private void tabAccount_Enter(object sender, EventArgs e) {
            if (currentUser == -1) {
                (new Login()).Show();
            }
        }

        private void lbxMovies_SelectedIndexChanged(object sender, EventArgs e) {

        }
    }
}
