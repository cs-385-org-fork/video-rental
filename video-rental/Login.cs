using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace video_rental {
    public partial class Login : Form {
        private const string SaltStr = "2566e148 - 2216 - 48ce-81c0-bc5aeca5f8b1";

        public Login() {
            InitializeComponent();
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
        }

        private void btnLogin_Click(object sender, EventArgs e) {
            MessageBox.Show(Salt(tbxPassword.Text)); // debug purposes
        }


        public string Salt(string word) {
            Stream wordAndSalt = new MemoryStream(Encoding.UTF8.GetBytes(word + SaltStr));

            SHA256 hash = SHA256.Create();
            byte[] hashValue = hash.ComputeHash(wordAndSalt);

            return (BitConverter.ToString(hashValue));
        }

    }
}
