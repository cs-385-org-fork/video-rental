using System;
using System.Collections.Generic;
using System.Text;

namespace video_rental {
    internal class User {

        public int ID { get; set; }
        public string UserName { get; set; }
        public string Pword { get; set; }
        public bool Admin { get; set; }

        public User() { // default constructor
            ID = -1;
            Admin = false;
        }
        public User(string uname, string pass, bool ad) {
            ID = -1;
            UserName = uname;
            Pword = pass;
            Admin = ad;
        }

    }
}
