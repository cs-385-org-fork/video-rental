using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace video_rental {
    enum MediaType
    {
        Movie,
        BoxSet,
        VideoGame,
    }
    abstract class InventoryItem {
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

		In common
			ID
			Title
			Year
			Rating?
			Format/Platform?
			AvailableCopies
			TotalCopies

		 */

        private int id = -1;
		private string title = "";
		private int mediaID = -1;
        private int year = -1;
        private int availableCopies = -1;
		private int totalCopies = -1;
        private MediaType type = MediaType.Movie;



        public int ID { get { return id; } set { id = value; } }
		public string Title { get { return title; } set { title = value; } }
		public int MediaID { get { return mediaID; } set { mediaID = value; } } // ID for the item in the Movies/BoxSets/VideoGames table
        public int Year { get { return year; } set { year = value; } }
        public int AvailableCopies { get { return availableCopies; } set { availableCopies = value; } }
        public int TotalCopies { get { return totalCopies; } set { totalCopies = value; } }
        public MediaType Type { get { return type; } set { type = value; } }


    }
}
