namespace video_rental {
    partial class Login {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            lblUsername = new Label();
            lblPassword = new Label();
            tbxUsername = new TextBox();
            tbxPassword = new TextBox();
            btnCreateUser = new Button();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(92, 9);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(90, 18);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(95, 71);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 18);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // tbxUsername
            // 
            tbxUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbxUsername.Location = new Point(12, 30);
            tbxUsername.Name = "tbxUsername";
            tbxUsername.Size = new Size(250, 29);
            tbxUsername.TabIndex = 2;
            // 
            // tbxPassword
            // 
            tbxPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbxPassword.Location = new Point(12, 92);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.Size = new Size(250, 29);
            tbxPassword.TabIndex = 3;
            // 
            // btnCreateUser
            // 
            btnCreateUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateUser.Location = new Point(77, 172);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Size = new Size(120, 30);
            btnCreateUser.TabIndex = 4;
            btnCreateUser.Text = "Create User";
            btnCreateUser.UseVisualStyleBackColor = true;
            btnCreateUser.Click += btnCreateUser_Click;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(77, 136);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(120, 30);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(274, 213);
            Controls.Add(btnLogin);
            Controls.Add(btnCreateUser);
            Controls.Add(tbxPassword);
            Controls.Add(tbxUsername);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Name = "Login";
            Text = "Log In";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsername;
        private Label lblPassword;
        private TextBox tbxUsername;
        private TextBox tbxPassword;
        private Button btnCreateUser;
        private Button btnLogin;
    }
}