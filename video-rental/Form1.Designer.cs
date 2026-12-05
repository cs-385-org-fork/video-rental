namespace video_rental {
    partial class Form1 {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            lblTitle1 = new Label();
            lblTitle2 = new Label();
            gbxMovies = new GroupBox();
            lbxMovies = new ListBox();
            gbxBoxSets = new GroupBox();
            lbxBoxSets = new ListBox();
            gbxVideoGames = new GroupBox();
            lbxVideoGames = new ListBox();
            button1 = new Button();
            tabControl1 = new TabControl();
            tabBrowse = new TabPage();
            tabCart = new TabPage();
            tabAccount = new TabPage();
            lblPrevCheckedOut = new Label();
            lbxPrevCheckedOut = new ListBox();
            lbxCurrentlyCheckedOut = new ListBox();
            lblCurrentlyCheckedOut = new Label();
            lblUserFullName = new Label();
            lblUsername = new Label();
            button2 = new Button();
            PlaceholderButton = new Button();
            btnCheckout = new Button();
            lblItemInfoTitle = new Label();
            lblItemInfo1 = new Label();
            lblItemInfo2 = new Label();
            lblItemInfo3 = new Label();
            lblItemInfo4 = new Label();
            lblItemInfo5 = new Label();
            lblItemInfo6 = new Label();
            lblItemInfo7 = new Label();
            lblItemInfo8 = new Label();
            gbxMovies.SuspendLayout();
            gbxBoxSets.SuspendLayout();
            gbxVideoGames.SuspendLayout();
            tabControl1.SuspendLayout();
            tabBrowse.SuspendLayout();
            tabCart.SuspendLayout();
            tabAccount.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle1
            // 
            lblTitle1.AutoSize = true;
            lblTitle1.Font = new Font("Impact", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle1.ForeColor = Color.Yellow;
            lblTitle1.Location = new Point(12, 9);
            lblTitle1.Name = "lblTitle1";
            lblTitle1.Size = new Size(202, 39);
            lblTitle1.TabIndex = 0;
            lblTitle1.Text = "BluckBoster™";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle2.ForeColor = Color.Yellow;
            lblTitle2.Location = new Point(204, 20);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(238, 25);
            lblTitle2.TabIndex = 1;
            lblTitle2.Text = "Video Rental Portal";
            // 
            // gbxMovies
            // 
            gbxMovies.BackColor = Color.CornflowerBlue;
            gbxMovies.Controls.Add(lbxMovies);
            gbxMovies.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbxMovies.ForeColor = SystemColors.WindowText;
            gbxMovies.Location = new Point(3, 6);
            gbxMovies.Name = "gbxMovies";
            gbxMovies.Size = new Size(175, 400);
            gbxMovies.TabIndex = 2;
            gbxMovies.TabStop = false;
            gbxMovies.Text = "Movies";
            // 
            // lbxMovies
            // 
            lbxMovies.BackColor = Color.CornflowerBlue;
            lbxMovies.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbxMovies.FormattingEnabled = true;
            lbxMovies.Location = new Point(6, 28);
            lbxMovies.Name = "lbxMovies";
            lbxMovies.Size = new Size(163, 361);
            lbxMovies.TabIndex = 0;
            lbxMovies.SelectedIndexChanged += lbxMovies_SelectedIndexChanged;
            // 
            // gbxBoxSets
            // 
            gbxBoxSets.BackColor = Color.LightCoral;
            gbxBoxSets.Controls.Add(lbxBoxSets);
            gbxBoxSets.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbxBoxSets.ForeColor = SystemColors.WindowText;
            gbxBoxSets.Location = new Point(188, 6);
            gbxBoxSets.Name = "gbxBoxSets";
            gbxBoxSets.Size = new Size(175, 400);
            gbxBoxSets.TabIndex = 3;
            gbxBoxSets.TabStop = false;
            gbxBoxSets.Text = "TV";
            // 
            // lbxBoxSets
            // 
            lbxBoxSets.BackColor = Color.LightCoral;
            lbxBoxSets.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbxBoxSets.FormattingEnabled = true;
            lbxBoxSets.Location = new Point(6, 28);
            lbxBoxSets.Name = "lbxBoxSets";
            lbxBoxSets.Size = new Size(163, 361);
            lbxBoxSets.TabIndex = 1;
            // 
            // gbxVideoGames
            // 
            gbxVideoGames.BackColor = Color.LightGreen;
            gbxVideoGames.Controls.Add(lbxVideoGames);
            gbxVideoGames.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbxVideoGames.ForeColor = SystemColors.ControlText;
            gbxVideoGames.Location = new Point(369, 6);
            gbxVideoGames.Name = "gbxVideoGames";
            gbxVideoGames.Size = new Size(175, 400);
            gbxVideoGames.TabIndex = 4;
            gbxVideoGames.TabStop = false;
            gbxVideoGames.Text = "Video Games";
            // 
            // lbxVideoGames
            // 
            lbxVideoGames.BackColor = Color.LightGreen;
            lbxVideoGames.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbxVideoGames.FormattingEnabled = true;
            lbxVideoGames.Location = new Point(6, 28);
            lbxVideoGames.Name = "lbxVideoGames";
            lbxVideoGames.Size = new Size(163, 361);
            lbxVideoGames.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(25, 186);
            button1.Name = "button1";
            button1.Size = new Size(0, 0);
            button1.TabIndex = 5;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabBrowse);
            tabControl1.Controls.Add(tabCart);
            tabControl1.Controls.Add(tabAccount);
            tabControl1.Font = new Font("Verdana", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabControl1.Location = new Point(12, 51);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(782, 448);
            tabControl1.TabIndex = 6;
            // 
            // tabBrowse
            // 
            tabBrowse.BackColor = SystemColors.HotTrack;
            tabBrowse.Controls.Add(lblItemInfo8);
            tabBrowse.Controls.Add(lblItemInfo7);
            tabBrowse.Controls.Add(lblItemInfo6);
            tabBrowse.Controls.Add(lblItemInfo5);
            tabBrowse.Controls.Add(lblItemInfo4);
            tabBrowse.Controls.Add(lblItemInfo3);
            tabBrowse.Controls.Add(lblItemInfo2);
            tabBrowse.Controls.Add(lblItemInfo1);
            tabBrowse.Controls.Add(lblItemInfoTitle);
            tabBrowse.Controls.Add(gbxMovies);
            tabBrowse.Controls.Add(gbxBoxSets);
            tabBrowse.Controls.Add(gbxVideoGames);
            tabBrowse.Location = new Point(4, 32);
            tabBrowse.Name = "tabBrowse";
            tabBrowse.Padding = new Padding(3);
            tabBrowse.Size = new Size(774, 412);
            tabBrowse.TabIndex = 0;
            tabBrowse.Text = "Browse";
            // 
            // tabCart
            // 
            tabCart.BackColor = SystemColors.HotTrack;
            tabCart.Controls.Add(btnCheckout);
            tabCart.Location = new Point(4, 32);
            tabCart.Name = "tabCart";
            tabCart.Padding = new Padding(3);
            tabCart.Size = new Size(774, 412);
            tabCart.TabIndex = 1;
            tabCart.Text = "My Cart (0)";
            // 
            // tabAccount
            // 
            tabAccount.BackColor = SystemColors.HotTrack;
            tabAccount.Controls.Add(lblPrevCheckedOut);
            tabAccount.Controls.Add(lbxPrevCheckedOut);
            tabAccount.Controls.Add(lbxCurrentlyCheckedOut);
            tabAccount.Controls.Add(lblCurrentlyCheckedOut);
            tabAccount.Controls.Add(lblUserFullName);
            tabAccount.Controls.Add(lblUsername);
            tabAccount.Controls.Add(button2);
            tabAccount.Location = new Point(4, 32);
            tabAccount.Name = "tabAccount";
            tabAccount.Padding = new Padding(3);
            tabAccount.Size = new Size(774, 412);
            tabAccount.TabIndex = 2;
            tabAccount.Text = "My Account";
            tabAccount.Enter += tabAccount_Enter;
            // 
            // lblPrevCheckedOut
            // 
            lblPrevCheckedOut.AutoSize = true;
            lblPrevCheckedOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrevCheckedOut.ForeColor = SystemColors.ControlLightLight;
            lblPrevCheckedOut.Location = new Point(226, 71);
            lblPrevCheckedOut.Name = "lblPrevCheckedOut";
            lblPrevCheckedOut.Size = new Size(191, 21);
            lblPrevCheckedOut.TabIndex = 6;
            lblPrevCheckedOut.Text = "Previously Checked Out";
            // 
            // lbxPrevCheckedOut
            // 
            lbxPrevCheckedOut.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbxPrevCheckedOut.FormattingEnabled = true;
            lbxPrevCheckedOut.Location = new Point(226, 95);
            lbxPrevCheckedOut.Name = "lbxPrevCheckedOut";
            lbxPrevCheckedOut.Size = new Size(200, 298);
            lbxPrevCheckedOut.TabIndex = 5;
            // 
            // lbxCurrentlyCheckedOut
            // 
            lbxCurrentlyCheckedOut.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbxCurrentlyCheckedOut.FormattingEnabled = true;
            lbxCurrentlyCheckedOut.Location = new Point(9, 95);
            lbxCurrentlyCheckedOut.Name = "lbxCurrentlyCheckedOut";
            lbxCurrentlyCheckedOut.Size = new Size(200, 298);
            lbxCurrentlyCheckedOut.TabIndex = 4;
            // 
            // lblCurrentlyCheckedOut
            // 
            lblCurrentlyCheckedOut.AutoSize = true;
            lblCurrentlyCheckedOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentlyCheckedOut.ForeColor = SystemColors.ControlLightLight;
            lblCurrentlyCheckedOut.Location = new Point(9, 71);
            lblCurrentlyCheckedOut.Name = "lblCurrentlyCheckedOut";
            lblCurrentlyCheckedOut.Size = new Size(182, 21);
            lblCurrentlyCheckedOut.TabIndex = 3;
            lblCurrentlyCheckedOut.Text = "Currently Checked Out";
            // 
            // lblUserFullName
            // 
            lblUserFullName.AutoSize = true;
            lblUserFullName.Font = new Font("Verdana", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserFullName.ForeColor = SystemColors.ControlLightLight;
            lblUserFullName.Location = new Point(9, 34);
            lblUserFullName.Name = "lblUserFullName";
            lblUserFullName.Size = new Size(110, 25);
            lblUserFullName.TabIndex = 2;
            lblUserFullName.Text = "John Doe";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = SystemColors.ControlLightLight;
            lblUsername.Location = new Point(9, 10);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(59, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "username";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(652, 6);
            button2.Name = "button2";
            button2.Size = new Size(116, 23);
            button2.TabIndex = 0;
            button2.Text = "Log Out";
            button2.UseVisualStyleBackColor = true;
            // 
            // PlaceholderButton
            // 
            PlaceholderButton.Location = new Point(668, 33);
            PlaceholderButton.Name = "PlaceholderButton";
            PlaceholderButton.Size = new Size(119, 23);
            PlaceholderButton.TabIndex = 7;
            PlaceholderButton.Text = "Open Admin";
            PlaceholderButton.UseVisualStyleBackColor = true;
            PlaceholderButton.Click += button2_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCheckout.Location = new Point(649, 371);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(119, 35);
            btnCheckout.TabIndex = 8;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = true;
            // 
            // lblItemInfoTitle
            // 
            lblItemInfoTitle.AutoSize = true;
            lblItemInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblItemInfoTitle.ForeColor = SystemColors.ControlLightLight;
            lblItemInfoTitle.Location = new Point(550, 6);
            lblItemInfoTitle.Name = "lblItemInfoTitle";
            lblItemInfoTitle.Size = new Size(141, 21);
            lblItemInfoTitle.TabIndex = 5;
            lblItemInfoTitle.Text = "Item Information";
            // 
            // lblItemInfo1
            // 
            lblItemInfo1.AutoSize = true;
            lblItemInfo1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblItemInfo1.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo1.Location = new Point(550, 34);
            lblItemInfo1.Name = "lblItemInfo1";
            lblItemInfo1.Size = new Size(93, 21);
            lblItemInfo1.TabIndex = 6;
            lblItemInfo1.Text = "Line 1 (title)";
            // 
            // lblItemInfo2
            // 
            lblItemInfo2.AutoSize = true;
            lblItemInfo2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo2.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo2.Location = new Point(550, 55);
            lblItemInfo2.Name = "lblItemInfo2";
            lblItemInfo2.Size = new Size(52, 21);
            lblItemInfo2.TabIndex = 7;
            lblItemInfo2.Text = "Line 2";
            // 
            // lblItemInfo3
            // 
            lblItemInfo3.AutoSize = true;
            lblItemInfo3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo3.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo3.Location = new Point(550, 76);
            lblItemInfo3.Name = "lblItemInfo3";
            lblItemInfo3.Size = new Size(52, 21);
            lblItemInfo3.TabIndex = 8;
            lblItemInfo3.Text = "Line 3";
            // 
            // lblItemInfo4
            // 
            lblItemInfo4.AutoSize = true;
            lblItemInfo4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo4.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo4.Location = new Point(550, 97);
            lblItemInfo4.Name = "lblItemInfo4";
            lblItemInfo4.Size = new Size(52, 21);
            lblItemInfo4.TabIndex = 9;
            lblItemInfo4.Text = "Line 4";
            // 
            // lblItemInfo5
            // 
            lblItemInfo5.AutoSize = true;
            lblItemInfo5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo5.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo5.Location = new Point(550, 118);
            lblItemInfo5.Name = "lblItemInfo5";
            lblItemInfo5.Size = new Size(52, 21);
            lblItemInfo5.TabIndex = 10;
            lblItemInfo5.Text = "Line 5";
            // 
            // lblItemInfo6
            // 
            lblItemInfo6.AutoSize = true;
            lblItemInfo6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo6.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo6.Location = new Point(550, 139);
            lblItemInfo6.Name = "lblItemInfo6";
            lblItemInfo6.Size = new Size(52, 21);
            lblItemInfo6.TabIndex = 11;
            lblItemInfo6.Text = "Line 6";
            // 
            // lblItemInfo7
            // 
            lblItemInfo7.AutoSize = true;
            lblItemInfo7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo7.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo7.Location = new Point(550, 160);
            lblItemInfo7.Name = "lblItemInfo7";
            lblItemInfo7.Size = new Size(52, 21);
            lblItemInfo7.TabIndex = 12;
            lblItemInfo7.Text = "Line 7";
            // 
            // lblItemInfo8
            // 
            lblItemInfo8.AutoSize = true;
            lblItemInfo8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblItemInfo8.ForeColor = SystemColors.ControlLightLight;
            lblItemInfo8.Location = new Point(550, 181);
            lblItemInfo8.Name = "lblItemInfo8";
            lblItemInfo8.Size = new Size(52, 21);
            lblItemInfo8.TabIndex = 13;
            lblItemInfo8.Text = "Line 8";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HotTrack;
            ClientSize = new Size(806, 511);
            Controls.Add(PlaceholderButton);
            Controls.Add(tabControl1);
            Controls.Add(button1);
            Controls.Add(lblTitle2);
            Controls.Add(lblTitle1);
            Name = "Form1";
            Text = "BluckBosterTM Video Rental Portal";
            gbxMovies.ResumeLayout(false);
            gbxBoxSets.ResumeLayout(false);
            gbxVideoGames.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabBrowse.ResumeLayout(false);
            tabBrowse.PerformLayout();
            tabCart.ResumeLayout(false);
            tabAccount.ResumeLayout(false);
            tabAccount.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle1;
        private Label lblTitle2;
        private GroupBox gbxMovies;
        private GroupBox gbxBoxSets;
        private GroupBox gbxVideoGames;
        private Button button1;
        private TabControl tabControl1;
        private TabPage tabBrowse;
        private TabPage tabCart;
        private TabPage tabAccount;
        private ListBox lbxMovies;
        private ListBox lbxBoxSets;
        private ListBox lbxVideoGames;
        private Button PlaceholderButton;
        private Label lblUsername;
        private Button button2;
        private Label lblUserFullName;
        private Label lblCurrentlyCheckedOut;
        private ListBox lbxPrevCheckedOut;
        private ListBox lbxCurrentlyCheckedOut;
        private Label lblPrevCheckedOut;
        private Button btnCheckout;
        private Label lblItemInfo1;
        private Label lblItemInfoTitle;
        private Label lblItemInfo2;
        private Label lblItemInfo8;
        private Label lblItemInfo7;
        private Label lblItemInfo6;
        private Label lblItemInfo5;
        private Label lblItemInfo4;
        private Label lblItemInfo3;
    }
}
