using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

/*
 Options for movies, tv shows, and video games

TV Series
	Season (int)
	Episodes (int)
	Episode Length (double)
	Year (int)
	MPA Rating (Char, E, T, M)
	Format (DVD, Blu-Ray) (String)
	Discs Included (Int)
	Available Copies (Int)
	Total Copies (int)
Video Games
	ESRB Rating (Char, E, T, M)
	Year (Int)
	Platform (String)
	Multiplayer Information (String)
	Available Copies (Int)
	Total Copies (int)

Movies
	Length (Double)
	Year (Int)
	MPA Rating (Char, E, T, M)
	Format (DVD, Blu-Ray) (String)
	Available Copies (Int)
	Total Copies (int)

For database:
Date checked out

 */

namespace video_rental {
    internal class DatabaseAccess {
        private const string ConnectionString = "Data Source=StoreDB.db";


        public DatabaseAccess() {
            InitializeDatabase();
        }
        public void InitializeDatabase() {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = (" CREATE TABLE IF NOT EXISTS Inventory( ID INTEGER PRIMARY KEY AUTOINCREMENT, MediaType INTEGER NOT NULL, MediaID INTEGER NOT NULL, Title TEXT NOT NULL ); "); // MediaType: 0 = Movie, 1 = BoxSet, 2 = VideoGame. MediaID is the ID for the item in the Movies/BoxSets/VideoGames table
                    command.ExecuteNonQuery();

                    command.CommandText = (" CREATE TABLE IF NOT EXISTS Movies( ID INTEGER PRIMARY KEY AUTOINCREMENT, ItemID INTEGER, Title TEXT NOT NULL, Length DOUBLE, Year INTEGER, MPARating CHAR, Format TEXT, AvailableCopies INTEGER NOT NULL, TotalCopies INTEGER NOT NULL ); ");
                    command.ExecuteNonQuery();

                    command.CommandText = (" CREATE TABLE IF NOT EXISTS BoxSets( ID INTEGER PRIMARY KEY AUTOINCREMENT, ItemID INTEGER, Title TEXT NOT NULL, Seasons TEXT, Year INTEGER, MPARating CHAR, Format TEXT, DiscsIncluded INTEGER NOT NULL, AvailableCopies INTEGER NOT NULL, TotalCopies INTEGER NOT NULL ); ");
                    command.ExecuteNonQuery();

                    command.CommandText = (" CREATE TABLE IF NOT EXISTS VideoGames( ID INTEGER PRIMARY KEY AUTOINCREMENT, ItemID INTEGER, Title TEXT NOT NULL, Year INTEGER, ESRBRating CHAR, Platform TEXT, MultiplayerInfo TEXT, AvailableCopies INTEGER NOT NULL, TotalCopies INTEGER NOT NULL ); ");
                    command.ExecuteNonQuery();

                    command.CommandText = (" CREATE TABLE IF NOT EXISTS Users( ID INTEGER PRIMARY KEY AUTOINCREMENT, UserName TEXT UNIQUE NOT NULL, Pword TEXT, Administrator BOOL NOT NULL ); "); // may need to add more stuff later
                    command.ExecuteNonQuery();

                    command.CommandText = (" CREATE TABLE IF NOT EXISTS Transactions( ID INTEGER PRIMARY KEY AUTOINCREMENT, Date TEXT, DueDate TEXT, Total DOUBLE NOT NULL, ItemID INTEGER NOT NULL, CustomerID INTEGER NOT NULL, Returned BOOLEAN NOT NULL ); ");
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) {
                // THIS IS BAD, DO NOT DO THIS:
                MessageBox.Show("Error initializing database.\t" + ex.Message);
            }
        }


        public MediaType GetItemType(int id) {
            int typeInt = 0;

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT MediaType FROM Inventory WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            typeInt = reader.GetInt32(0);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve item from database.\t" + ex.Message);
            }

            switch (typeInt) {
                case (0):
                    return MediaType.Movie;
                    break;
                case (1):
                    return MediaType.BoxSet;
                    break;

                case (2):
                    return MediaType.VideoGame;
                    break;
                default:
                    return MediaType.Movie; // just to make compiler shut up
            }
        } 


        public void AddMovie(Movie mov) {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    // create Inventory item
                    var command = connection.CreateCommand();
                    command.CommandText = @" INSERT INTO Inventory(MediaType, MediaID, Title) 
                                                                VALUES(@mediaType, @mediaID, @title); ";
                    command.Parameters.AddWithValue("@mediaType", 0); // 0 means Movie
                    command.Parameters.AddWithValue("@mediaID", -1); // temporary, will be updated once added to Movies table
                    command.Parameters.AddWithValue("@title", mov.Title);
                    command.ExecuteNonQuery();
                    
                    // get ID of Inventory item
                    int itemID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            itemID = reader.GetInt32(0); /* ID */
                        }
                    }

                    // create Movies item
                    command.CommandText = @" INSERT INTO Movies(ItemID, Title, Length, Year, MPARating, Format, AvailableCopies, TotalCopies) 
                                                                VALUES(@itemID, @title, @length, @year, @rating, @format, @availCopies, @totalCopies); ";
                    command.Parameters.AddWithValue("@itemID", itemID);
                    command.Parameters.AddWithValue("@title", mov.Title);
                    command.Parameters.AddWithValue("@length", mov.Length);
                    command.Parameters.AddWithValue("@year", mov.ReleaseYear);
                    command.Parameters.AddWithValue("@rating", mov.Rating);
                    command.Parameters.AddWithValue("@format", mov.Format);
                    command.Parameters.AddWithValue("@availCopies", mov.AvailableCopies);
                    command.Parameters.AddWithValue("@totalCopies", mov.TotalCopies);
                    command.ExecuteNonQuery();

                    // get ID of Movies item and update in Inventory item
                    int movieID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Movies ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            movieID = reader.GetInt32(0); /* ID */
                        }
                    }
                    command = connection.CreateCommand();
                    command.CommandText = (" UPDATE Inventory SET MediaID = " + movieID + " WHERE ID = " + itemID);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) {
                // THIS IS BAD, DO NOT DO THIS:
                MessageBox.Show("Failed to add movie to database.\t" + ex.Message);
            }
        }
        public bool UpdateMovieCopies(int movieID, int availableCopies, int totalCopies)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "UPDATE Movies SET AvailableCopies = @availableCopies, TotalCopies = @totalCopies WHERE ID = @movieID;";
                    command.Parameters.AddWithValue("@availableCopies", availableCopies);
                    command.Parameters.AddWithValue("@totalCopies", totalCopies);
                    command.Parameters.AddWithValue("@movieID", movieID);

                    if (command.ExecuteNonQuery() == 1)
                    {
                        return true;
                    }
                }

                MessageBox.Show("we dont own this jawn");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update movie copies.\t" + ex.Message);
            }

            return false;
        }

        public bool DeleteMovie(int movieID)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "SELECT ItemID FROM Movies WHERE ID = @movieID;";
                        command.Parameters.AddWithValue("@movieID", movieID);
                        object? itemID = command.ExecuteScalar();
                        if (itemID is null)
                        {
                            MessageBox.Show("The selected movie could not be found.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM Movies WHERE ID = @movieID;";
                        command.Parameters.AddWithValue("@movieID", movieID);
                        if (command.ExecuteNonQuery() != 1)
                        {
                            MessageBox.Show("The selected movie could not be deleted.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM Inventory WHERE ID = @itemID;";
                        command.Parameters.AddWithValue("@itemID", itemID);
                        command.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete movie from database.\t" + ex.Message);
                return false;
            }
        }

        public List<Movie> ListMovies()
        { // Return the entire list of movies
            List<Movie> movies = new List<Movie>();

            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = ("SELECT * FROM Movies;");
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Movie mov = new Movie();

                            mov.ID = reader.GetInt32(0);
                            mov.Title = reader.GetString(2);
                            mov.Length = reader.GetDouble(3);
                            mov.ReleaseYear = reader.GetInt32(4);
                            mov.Rating = reader.GetString(5);
                            mov.Format = reader.GetString(6);
                            mov.AvailableCopies = reader.GetInt32(7);
                            mov.TotalCopies = reader.GetInt32(8);

                            movies.Add(mov);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to retrieve movie from database.\t" + ex.Message);
            }

            return movies;
        }
        public Movie GetMovie(int id) { // get movie from its ID on the Movies table
            Movie mov = new Movie();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Movies WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            mov.ID = reader.GetInt32(0);
                            mov.Title = reader.GetString(2);
                            mov.Length = reader.GetDouble(3);
                            mov.ReleaseYear = reader.GetInt32(4);
                            mov.Rating = reader.GetString(5);
                            mov.Format = reader.GetString(6);
                            mov.AvailableCopies = reader.GetInt32(7);
                            mov.TotalCopies = reader.GetInt32(8);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve movie from database.\t" + ex.Message);
            }

            return mov;
        }
        public Movie GetMovieByItem(int itemID) { // get movie from its Inventory ID
            // get Movies ID from Inventory item
            int movieID = -1;
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory WHERE ID = " + itemID + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            movieID = reader.GetInt32(2);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve movie from database.\t" + ex.Message);
            }

            // call GetMovie using movieID
            return GetMovie(movieID);
        }

        public void AddBoxSet(BoxSet box) {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    // create Inventory item
                    var command = connection.CreateCommand();
                    command.CommandText = @" INSERT INTO Inventory(MediaType, MediaID, Title) 
                                                                VALUES(@mediaType, @mediaID, @title); ";
                    command.Parameters.AddWithValue("@mediaType", 1); // 0 means BoxSet
                    command.Parameters.AddWithValue("@mediaID", -1); // temporary, will be updated once added to BoxSets table
                    command.Parameters.AddWithValue("@title", box.Title);
                    command.ExecuteNonQuery();

                    // get ID of Inventory item
                    int itemID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            itemID = reader.GetInt32(0); /* ID */
                        }
                    }

                    // create BoxSets item
                    command.CommandText = @" INSERT INTO BoxSets(ItemID, Title, Seasons, Year, MPARating, Format, DiscsIncluded, AvailableCopies, TotalCopies) 
                                                                VALUES(@itemID, @title, @seasons, @year, @rating, @format, @discs, @availCopies, @totalCopies); ";
                    command.Parameters.AddWithValue("@itemID", itemID);
                    command.Parameters.AddWithValue("@title", box.Title);
                    command.Parameters.AddWithValue("@seasons", box.Seasons);
                    command.Parameters.AddWithValue("@year", box.ReleaseYear);
                    command.Parameters.AddWithValue("@rating", box.Rating);
                    command.Parameters.AddWithValue("@format", box.Format);
                    command.Parameters.AddWithValue("@discs", box.DiscsIncluded);
                    command.Parameters.AddWithValue("@availCopies", box.AvailableCopies);
                    command.Parameters.AddWithValue("@totalCopies", box.TotalCopies);
                    command.ExecuteNonQuery();

                    // get ID of BoxSets item and update in Inventory item
                    int boxsetID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Movies ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            boxsetID = reader.GetInt32(0); /* ID */
                        }
                    }
                    command = connection.CreateCommand();
                    command.CommandText = (" UPDATE Inventory SET MediaID = " + boxsetID + " WHERE ID = " + itemID);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to add box set to database.\t" + ex.Message);
            }
        }
        public BoxSet GetBoxSet(int id) { // get box set from its ID on the BoxSets table
            BoxSet box = new BoxSet();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM BoxSets WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            box.ID = reader.GetInt32(0);
                            box.Title = reader.GetString(1);
                            box.Seasons = reader.GetString(2);
                            box.ReleaseYear = reader.GetInt32(3);
                            box.Rating = reader.GetString(4);
                            box.Format = reader.GetString(5);
                            box.DiscsIncluded = reader.GetInt32(6);
                            box.AvailableCopies = reader.GetInt32(7);
                            box.TotalCopies = reader.GetInt32(8);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve box set from database.\t" + ex.Message);
            }

            return box;
        }
        public bool UpdateBoxSetCopies(int boxSetID, int availableCopies, int totalCopies)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "UPDATE BoxSets SET AvailableCopies = @availableCopies, TotalCopies = @totalCopies WHERE ID = @boxSetID;";
                    command.Parameters.AddWithValue("@availableCopies", availableCopies);
                    command.Parameters.AddWithValue("@totalCopies", totalCopies);
                    command.Parameters.AddWithValue("@boxSetID", boxSetID);

                    if (command.ExecuteNonQuery() == 1)
                    {
                        return true;
                    }
                }

                MessageBox.Show("we no have this");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update show copies.\t" + ex.Message);
            }

            return false;
        }

        public bool DeleteBoxSet(int boxSetID)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "SELECT ItemID FROM BoxSets WHERE ID = @boxSetID;";
                        command.Parameters.AddWithValue("@boxSetID", boxSetID);
                        object? itemID = command.ExecuteScalar();
                        if (itemID is null || itemID is DBNull)
                        {
                            MessageBox.Show("The selected box set could not be found.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM BoxSets WHERE ID = @boxSetID;";
                        command.Parameters.AddWithValue("@boxSetID", boxSetID);
                        if (command.ExecuteNonQuery() != 1)
                        {
                            MessageBox.Show("The selected box set could not be deleted.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM Inventory WHERE ID = @itemID;";
                        command.Parameters.AddWithValue("@itemID", itemID);
                        command.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete box set from database.\t" + ex.Message);
                return false;
            }
        }

        public List<BoxSet> ListBoxSets()
        {
            List<BoxSet> boxSets = new List<BoxSet>();

            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = ("SELECT * FROM BoxSets;");
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BoxSet box = new BoxSet();

                            box.ID = reader.GetInt32(0);
                            box.Title = reader.GetString(2);
                            box.seasons = reader.GetString(3);
                            box.releaseYear = reader.GetInt32(4);
                            box.rating = reader.GetString(5);
                            box.format = reader.GetString(6);
                            box.discsIncluded = reader.GetInt32(7);
                            box.availableCopies = reader.GetInt32(8);
                            box.totalCopies = reader.GetInt32(9);

                            boxSets.Add(box);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to retrieve movie from database.\t" + ex.Message);
            }

            return boxSets;
        }
        public BoxSet GetBoxSetByItem(int itemID) { // get box set from its Inventory ID
            // get BoxSets ID from Inventory item
            int boxsetID = -1;
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory WHERE ID = " + itemID + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            boxsetID = reader.GetInt32(2);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve box set from database.\t" + ex.Message);
            }

            // call GetBoxSet using boxsetID
            return GetBoxSet(boxsetID);
        }

        public void AddVideoGame(VideoGame game) {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    // create Inventory item
                    var command = connection.CreateCommand();
                    command.CommandText = @" INSERT INTO Inventory(MediaType, MediaID, Title) 
                                                                VALUES(@mediaType, @mediaID, @title); ";
                    command.Parameters.AddWithValue("@mediaType", 2); // 2 means VideoGame
                    command.Parameters.AddWithValue("@mediaID", -1); // temporary, will be updated once added to Movies table
                    command.Parameters.AddWithValue("@title", game.Title);
                    command.ExecuteNonQuery();

                    // get ID of Inventory item
                    int itemID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            itemID = reader.GetInt32(0); /* ID */
                        }
                    }

                    // create Movies item
                    command.CommandText = @" INSERT INTO VideoGames(ItemID, Title, Year, ESRBRating, Platform, MultiplayerInfo, AvailableCopies, TotalCopies) 
                                                                VALUES(@itemID, @title, @year, @rating, @platform, @multiplayer, @availCopies, @totalCopies); ";
                    command.Parameters.AddWithValue("@itemID", itemID);
                    command.Parameters.AddWithValue("@title", game.Title);
                    command.Parameters.AddWithValue("@year", game.ReleaseYear);
                    command.Parameters.AddWithValue("@rating", game.Rating);
                    command.Parameters.AddWithValue("@platform", game.Platform);
                    command.Parameters.AddWithValue("@multiplayer", game.MultiplayerInfo);
                    command.Parameters.AddWithValue("@availCopies", game.AvailableCopies);
                    command.Parameters.AddWithValue("@totalCopies", game.TotalCopies);
                    command.ExecuteNonQuery();

                    // get ID of VideoGame item and update in Inventory item
                    int videogameID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM VideoGames ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            videogameID = reader.GetInt32(0); /* ID */
                        }
                    }
                    command = connection.CreateCommand();
                    command.CommandText = (" UPDATE Inventory SET MediaID = " + videogameID + " WHERE ID = " + itemID);
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to add video game to database.\t" + ex.Message);
            }
        }
        public VideoGame GetVideoGame(int id) { // get video game from its ID on the VideoGames table
            VideoGame game = new VideoGame();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM VideoGames WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            game.ID = reader.GetInt32(0);
                            game.Title = reader.GetString(1);
                            game.ReleaseYear = reader.GetInt32(2);
                            game.Rating = reader.GetString(3);
                            game.Platform = reader.GetString(4);
                            game.MultiplayerInfo = reader.GetString(5);
                            game.AvailableCopies = reader.GetInt32(6);
                            game.TotalCopies = reader.GetInt32(7);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve video game from database.\t" + ex.Message);
            }

            return game;
        }
        public bool UpdateVideoGameCopies(int videoGameID, int availableCopies, int totalCopies)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "UPDATE VideoGames SET AvailableCopies = @availableCopies, TotalCopies = @totalCopies WHERE ID = @videoGameID;";
                    command.Parameters.AddWithValue("@availableCopies", availableCopies);
                    command.Parameters.AddWithValue("@totalCopies", totalCopies);
                    command.Parameters.AddWithValue("@videoGameID", videoGameID);

                    if (command.ExecuteNonQuery() == 1)
                    {
                        return true;
                    }
                }

                MessageBox.Show("aint got this game.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update game copies.\t" + ex.Message);
            }

            return false;
        }

        public bool DeleteVideoGame(int videoGameID)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "SELECT ItemID FROM VideoGames WHERE ID = @videoGameID;";
                        command.Parameters.AddWithValue("@videoGameID", videoGameID);
                        object? itemID = command.ExecuteScalar();
                        if (itemID is null || itemID is DBNull)
                        {
                            MessageBox.Show("The selected game could not be found.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM VideoGames WHERE ID = @videoGameID;";
                        command.Parameters.AddWithValue("@videoGameID", videoGameID);
                        if (command.ExecuteNonQuery() != 1)
                        {
                            MessageBox.Show("The selected game could not be deleted.");
                            return false;
                        }

                        command = connection.CreateCommand();
                        command.Transaction = transaction;
                        command.CommandText = "DELETE FROM Inventory WHERE ID = @itemID;";
                        command.Parameters.AddWithValue("@itemID", itemID);
                        command.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete game from database.\t" + ex.Message);
                return false;
            }
        }

        public List<VideoGame> ListVideoGames()
        {
            List<VideoGame> games = new List<VideoGame>();

            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT ID, Title, Year, ESRBRating, Platform, MultiplayerInfo, AvailableCopies, TotalCopies FROM VideoGames ORDER BY Title;";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            games.Add(new VideoGame
                            {
                                ID = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                ReleaseYear = reader.GetInt32(2),
                                Rating = reader.GetString(3),
                                Platform = reader.GetString(4),
                                MultiplayerInfo = reader.GetString(5),
                                AvailableCopies = reader.GetInt32(6),
                                TotalCopies = reader.GetInt32(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to retrieve video games from database.\t" + ex.Message);
            }

            return games;
        }
        public VideoGame GetVideoGameByItem(int itemID) { // get video game from its Inventory ID
            // get VideoGames ID from Inventory item
            int videogameID = -1;
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Inventory WHERE ID = " + itemID + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            videogameID = reader.GetInt32(2);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve video game from database.\t" + ex.Message);
            }

            // call GetVideoGame using videogameID
            return GetVideoGame(videogameID);
        }


        // user stuff
        public int CreateUser(string uname, string pass, bool admin) {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    // create user
                    var command = connection.CreateCommand();
                    command.CommandText = @" INSERT INTO Users(UserName, Pword, Administrator) 
                                                                VALUES(@uname, @pword, @admin); ";
                    command.Parameters.AddWithValue("@uname", uname);
                    command.Parameters.AddWithValue("@pword", pass);
                    command.Parameters.AddWithValue("@admin", admin);
                    command.ExecuteNonQuery();
                    MessageBox.Show("User \"" + uname + "\" has been created!");

                    // get user's ID
                    int uID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Users ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            uID = reader.GetInt32(0); /* ID */
                        }
                    }

                    return uID;
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to add user to database.\t" + ex.Message);
                return -1;
            }
        }
        public User GetUser(int id) {
            User user = new User();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Users WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            user.ID = reader.GetInt32(0);
                            user.UserName = reader.GetString(1);
                            user.Pword = reader.GetString(2);
                            user.Admin = reader.GetBoolean(3);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve user information from database.\t" + ex.Message);
            }

            return user;
        }
        public User GetUserByName(string uname) {
            User user = new User();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Users WHERE UserName = '" + uname + "'; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            user.ID = reader.GetInt32(0);
                            user.UserName = reader.GetString(1);
                            user.Pword = reader.GetString(2);
                            user.Admin = reader.GetBoolean(3);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve user information from database.\t" + ex.Message);
            }

            return user;
        }
        public string LogIn(string uname) {
            string pword = "";

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT Pword FROM Users WHERE UserName = '" + uname + "'; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            pword = reader.GetString(0);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve user information from database.\t" + ex.Message);
            }
            return pword;
        }


        // transaction stuff
        public int AddTransaction(DateTime date, DateTime dueDate, double total, int itemID, int custID, bool returned) {
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();

                    // create transaction
                    var command = connection.CreateCommand();
                    command.CommandText = @" INSERT INTO Transactions(Date, DueDate, Total, ItemID, CustomerID, Returned) 
                                                                VALUES(@date, @dueDate, @total, @itemID, @custID, @returned); ";
                    string dateStr = ( date.ToShortDateString() + " " + date.ToShortTimeString() );
                    string dueDateStr = ( dueDate.ToShortDateString() + " " + dueDate.ToShortTimeString() );
                    command.Parameters.AddWithValue("@date", dateStr);
                    command.Parameters.AddWithValue("@dueDate", dueDateStr);
                    command.Parameters.AddWithValue("@total", total);
                    command.Parameters.AddWithValue("@itemID", itemID);
                    command.Parameters.AddWithValue("@custID", custID);
                    command.Parameters.AddWithValue("@returned", returned);
                    command.ExecuteNonQuery();

                    // get transaction ID
                    int tID = -1;
                    command = connection.CreateCommand();
                    command.CommandText = (" SELECT ID FROM Transactions ORDER BY ID DESC LIMIT 1; "); // select the most recent entry
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            tID = reader.GetInt32(0); /* ID */
                        }
                    }

                    return tID;
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to add transaction to database.\t" + ex.Message);
                return -1;
            }
        }
        public Transaction GetTransaction(int id) {
            Transaction trans = new Transaction();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Transactions WHERE ID = " + id + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            trans.TransactionID = reader.GetInt32(0);
                            DateTime dateCheckedOut;
                            string dateCheckedOutStr = reader.GetString(1);
                            DateTime dateDue;
                            string dateDueStr = reader.GetString(2);
                            DateTime.TryParse(dateCheckedOutStr, out dateCheckedOut);
                            DateTime.TryParse(dateDueStr, out dateDue);
                            trans.DateCheckedOut = dateCheckedOut;
                            trans.DateDue = dateDue;
                            trans.InventoryItemID = reader.GetInt32(3);
                            trans.CustomerID = reader.GetInt32(4);
                            trans.Returned = reader.GetBoolean(5);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve transaction from database.\t" + ex.Message);
            }

            return trans;
        }
        public void ReturnItem(int transID) {
            bool returned = false;
            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT Returned FROM Transactions WHERE ID = " + transID + "; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            returned = reader.GetBoolean(0);
                        }
                    }

                    if (returned == false) {
                        command.CommandText = ("UPDATE Transactions SET Returned = " + true + ", WHERE ID = " + transID + "; ");
                        MessageBox.Show("The item has been returned!");
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve transaction from database.\t" + ex.Message);
            }
        }
        public List<Transaction> GetCustomerCurrentTransactions(int custID) {
            List<Transaction> transactions = new List<Transaction>();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Transactions WHERE CustomerID = " + custID + " AND Returned = false; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            Transaction trans = new Transaction();
                            trans.TransactionID = reader.GetInt32(0);
                            DateTime dateCheckedOut;
                            DateTime dateDue;
                            DateTime.TryParse(reader.GetString(1), out dateCheckedOut);
                            DateTime.TryParse(reader.GetString(2), out dateDue);
                            trans.DateCheckedOut = dateCheckedOut;
                            trans.DateDue = dateDue;
                            trans.InventoryItemID = reader.GetInt32(3);
                            trans.CustomerID = reader.GetInt32(4);
                            trans.Returned = reader.GetBoolean(5);
                            transactions.Add(trans);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve transaction from database.\t" + ex.Message);
            }

            return transactions;
        }
        public List<Transaction> GetCustomerReturnedTransactions(int custID) {
            List<Transaction> transactions = new List<Transaction>();

            try {
                using (var connection = new SqliteConnection(ConnectionString)) {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = (" SELECT * FROM Transactions WHERE CustomerID = " + custID + " AND Returned = true; ");
                    using (var reader = command.ExecuteReader()) {
                        while (reader.Read()) {
                            Transaction trans = new Transaction();
                            trans.TransactionID = reader.GetInt32(0);
                            DateTime dateCheckedOut;
                            DateTime dateDue;
                            DateTime.TryParse(reader.GetString(1), out dateCheckedOut);
                            DateTime.TryParse(reader.GetString(2), out dateDue);
                            trans.DateCheckedOut = dateCheckedOut;
                            trans.DateDue = dateDue;
                            trans.InventoryItemID = reader.GetInt32(3);
                            trans.CustomerID = reader.GetInt32(4);
                            trans.Returned = reader.GetBoolean(5);
                            transactions.Add(trans);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Failed to retrieve transaction from database.\t" + ex.Message);
            }

            return transactions;
        }
    }
}
