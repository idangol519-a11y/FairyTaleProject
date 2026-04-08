namespace FairyTaleProject
{
    partial class Play
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PlayIndicator = new Label();
            Player = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            PlayerName = new Label();
            label1 = new Label();
            lblPlayerHP = new Label();
            lblPlayerDEF = new Label();
            lblBossHP = new Label();
            Card1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card1).BeginInit();
            SuspendLayout();
            // 
            // PlayIndicator
            // 
            PlayIndicator.AutoSize = true;
            PlayIndicator.Location = new Point(12, 9);
            PlayIndicator.Name = "PlayIndicator";
            PlayIndicator.Size = new Size(194, 23);
            PlayIndicator.TabIndex = 0;
            PlayIndicator.Text = "You are inside the game";
            // 
            // Player
            // 
            Player.BackColor = Color.Transparent;
            Player.BackgroundImage = Properties.Resources.MitheralKnight1;
            Player.BackgroundImageLayout = ImageLayout.Stretch;
            Player.Location = new Point(289, 233);
            Player.Name = "Player";
            Player.Size = new Size(340, 336);
            Player.TabIndex = 1;
            Player.TabStop = false;
            Player.Click += Player_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.minotaurus_spritesheet_earth_originalChar;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(1119, 197);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(453, 372);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = Properties.Resources.Gemini_Generated_Image_vgmuqsvgmuqsvgmu1;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(12, 674);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(277, 365);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // PlayerName
            // 
            PlayerName.AutoSize = true;
            PlayerName.Location = new Point(289, 583);
            PlayerName.Name = "PlayerName";
            PlayerName.Size = new Size(47, 23);
            PlayerName.TabIndex = 4;
            PlayerName.Text = "Hero";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1119, 583);
            label1.Name = "label1";
            label1.Size = new Size(38, 23);
            label1.TabIndex = 5;
            label1.Text = "NIR";
            // 
            // lblPlayerHP
            // 
            lblPlayerHP.AutoSize = true;
            lblPlayerHP.ForeColor = Color.OrangeRed;
            lblPlayerHP.Location = new Point(362, 583);
            lblPlayerHP.Name = "lblPlayerHP";
            lblPlayerHP.Size = new Size(19, 23);
            lblPlayerHP.TabIndex = 6;
            lblPlayerHP.Text = "0";
            // 
            // lblPlayerDEF
            // 
            lblPlayerDEF.AutoSize = true;
            lblPlayerDEF.ForeColor = Color.Blue;
            lblPlayerDEF.Location = new Point(412, 583);
            lblPlayerDEF.Name = "lblPlayerDEF";
            lblPlayerDEF.Size = new Size(19, 23);
            lblPlayerDEF.TabIndex = 7;
            lblPlayerDEF.Text = "0";
            // 
            // lblBossHP
            // 
            lblBossHP.AutoSize = true;
            lblBossHP.ForeColor = Color.OrangeRed;
            lblBossHP.Location = new Point(1178, 585);
            lblBossHP.Name = "lblBossHP";
            lblBossHP.Size = new Size(19, 23);
            lblBossHP.TabIndex = 8;
            lblBossHP.Text = "0";
            // 
            // Card1
            // 
            Card1.BackColor = Color.Transparent;
            Card1.BackgroundImageLayout = ImageLayout.Stretch;
            Card1.Image = Properties.Resources.Gemini_Generated_Image_e8cnpge8cnpge8cn;
            Card1.Location = new Point(339, 675);
            Card1.Name = "Card1";
            Card1.Size = new Size(254, 364);
            Card1.SizeMode = PictureBoxSizeMode.StretchImage;
            Card1.TabIndex = 9;
            Card1.TabStop = false;
            Card1.Click += Card1_Click;
            // 
            // Play
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.battleback10;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1920, 1051);
            Controls.Add(Card1);
            Controls.Add(lblBossHP);
            Controls.Add(lblPlayerDEF);
            Controls.Add(lblPlayerHP);
            Controls.Add(label1);
            Controls.Add(PlayerName);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(Player);
            Controls.Add(PlayIndicator);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Play";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            Text = "Play";
            WindowState = FormWindowState.Maximized;
            Load += Play_Load;
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label PlayIndicator;
        private PictureBox Player;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label PlayerName;
        private Label label1;
        private Label lblPlayerHP;
        private Label lblPlayerDEF;
        private Label lblBossHP;
        private PictureBox Card1;
    }
}