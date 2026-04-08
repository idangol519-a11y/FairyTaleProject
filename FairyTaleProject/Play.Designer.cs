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
            components = new System.ComponentModel.Container();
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
            btnEndTurn = new Button();
            Card2 = new PictureBox();
            Card3 = new PictureBox();
            Card4 = new PictureBox();
            Card5 = new PictureBox();
            lblPlayerATT = new Label();
            pictureBox3 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox4 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Card5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // PlayIndicator
            // 
            PlayIndicator.AutoSize = true;
            PlayIndicator.Location = new Point(9, 6);
            PlayIndicator.Margin = new Padding(2, 0, 2, 0);
            PlayIndicator.Name = "PlayIndicator";
            PlayIndicator.Size = new Size(133, 15);
            PlayIndicator.TabIndex = 0;
            PlayIndicator.Text = "You are inside the game";
            // 
            // Player
            // 
            Player.BackColor = Color.Transparent;
            Player.BackgroundImage = Properties.Resources.MitheralKnight1;
            Player.BackgroundImageLayout = ImageLayout.Stretch;
            Player.Location = new Point(225, 152);
            Player.Margin = new Padding(2);
            Player.Name = "Player";
            Player.Size = new Size(264, 219);
            Player.TabIndex = 1;
            Player.TabStop = false;
            Player.Click += Player_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.minotaurus_spritesheet_earth_originalChar;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(870, 128);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(352, 243);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = Properties.Resources.Gemini_Generated_Image_vgmuqsvgmuqsvgmu1;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Location = new Point(9, 440);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(215, 238);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // PlayerName
            // 
            PlayerName.AutoSize = true;
            PlayerName.Location = new Point(225, 380);
            PlayerName.Margin = new Padding(2, 0, 2, 0);
            PlayerName.Name = "PlayerName";
            PlayerName.Size = new Size(33, 15);
            PlayerName.TabIndex = 4;
            PlayerName.Text = "Hero";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(870, 380);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(26, 15);
            label1.TabIndex = 5;
            label1.Text = "NIR";
            // 
            // lblPlayerHP
            // 
            lblPlayerHP.AutoSize = true;
            lblPlayerHP.ForeColor = Color.OrangeRed;
            lblPlayerHP.Location = new Point(297, 380);
            lblPlayerHP.Margin = new Padding(2, 0, 2, 0);
            lblPlayerHP.Name = "lblPlayerHP";
            lblPlayerHP.Size = new Size(13, 15);
            lblPlayerHP.TabIndex = 6;
            lblPlayerHP.Text = "0";
            // 
            // lblPlayerDEF
            // 
            lblPlayerDEF.AutoSize = true;
            lblPlayerDEF.ForeColor = Color.Blue;
            lblPlayerDEF.Location = new Point(328, 380);
            lblPlayerDEF.Margin = new Padding(2, 0, 2, 0);
            lblPlayerDEF.Name = "lblPlayerDEF";
            lblPlayerDEF.Size = new Size(13, 15);
            lblPlayerDEF.TabIndex = 7;
            lblPlayerDEF.Text = "0";
            // 
            // lblBossHP
            // 
            lblBossHP.AutoSize = true;
            lblBossHP.ForeColor = Color.OrangeRed;
            lblBossHP.Location = new Point(916, 381);
            lblBossHP.Margin = new Padding(2, 0, 2, 0);
            lblBossHP.Name = "lblBossHP";
            lblBossHP.Size = new Size(13, 15);
            lblBossHP.TabIndex = 8;
            lblBossHP.Text = "0";
            // 
            // Card1
            // 
            Card1.BackColor = Color.Transparent;
            Card1.BackgroundImageLayout = ImageLayout.Stretch;
            Card1.Cursor = Cursors.Hand;
            Card1.Image = Properties.Resources.Gemini_Generated_Image_e8cnpge8cnpge8cn;
            Card1.Location = new Point(264, 440);
            Card1.Margin = new Padding(2);
            Card1.Name = "Card1";
            Card1.Size = new Size(198, 237);
            Card1.SizeMode = PictureBoxSizeMode.StretchImage;
            Card1.TabIndex = 9;
            Card1.TabStop = false;
            Card1.Click += Card1_Click;
            // 
            // btnEndTurn
            // 
            btnEndTurn.BackColor = Color.DarkGoldenrod;
            btnEndTurn.Cursor = Cursors.Hand;
            btnEndTurn.Location = new Point(1406, 381);
            btnEndTurn.Name = "btnEndTurn";
            btnEndTurn.Size = new Size(75, 23);
            btnEndTurn.TabIndex = 10;
            btnEndTurn.Text = "EndTurn";
            btnEndTurn.UseVisualStyleBackColor = false;
            btnEndTurn.Click += btnEndTurn_Click;
            // 
            // Card2
            // 
            Card2.BackColor = Color.Transparent;
            Card2.BackgroundImage = Properties.Resources.Gemini_Generated_Image_aobaajaobaajaoba;
            Card2.BackgroundImageLayout = ImageLayout.Stretch;
            Card2.Cursor = Cursors.Hand;
            Card2.Location = new Point(481, 440);
            Card2.Name = "Card2";
            Card2.Size = new Size(198, 233);
            Card2.SizeMode = PictureBoxSizeMode.StretchImage;
            Card2.TabIndex = 11;
            Card2.TabStop = false;
            Card2.Click += Card2_Click;
            // 
            // Card3
            // 
            Card3.BackColor = Color.Transparent;
            Card3.BackgroundImage = Properties.Resources.Gemini_Generated_Image_e8cnpge8cnpge8cn;
            Card3.BackgroundImageLayout = ImageLayout.Stretch;
            Card3.Cursor = Cursors.Hand;
            Card3.Location = new Point(698, 440);
            Card3.Name = "Card3";
            Card3.Size = new Size(198, 233);
            Card3.SizeMode = PictureBoxSizeMode.StretchImage;
            Card3.TabIndex = 12;
            Card3.TabStop = false;
            Card3.Click += Card3_Click;
            // 
            // Card4
            // 
            Card4.BackColor = Color.Transparent;
            Card4.BackgroundImage = Properties.Resources.Gemini_Generated_Image_kyk53skyk53skyk5;
            Card4.BackgroundImageLayout = ImageLayout.Stretch;
            Card4.Cursor = Cursors.Hand;
            Card4.Location = new Point(916, 440);
            Card4.Name = "Card4";
            Card4.Size = new Size(198, 233);
            Card4.SizeMode = PictureBoxSizeMode.StretchImage;
            Card4.TabIndex = 13;
            Card4.TabStop = false;
            Card4.Click += Card4_Click;
            // 
            // Card5
            // 
            Card5.BackColor = Color.Transparent;
            Card5.BackgroundImage = Properties.Resources.Gemini_Generated_Image_k3vobnk3vobnk3vo;
            Card5.BackgroundImageLayout = ImageLayout.Stretch;
            Card5.Cursor = Cursors.Hand;
            Card5.Location = new Point(1133, 440);
            Card5.Name = "Card5";
            Card5.Size = new Size(198, 233);
            Card5.SizeMode = PictureBoxSizeMode.StretchImage;
            Card5.TabIndex = 14;
            Card5.TabStop = false;
            Card5.Click += Card5_Click;
            // 
            // lblPlayerATT
            // 
            lblPlayerATT.AutoSize = true;
            lblPlayerATT.ForeColor = Color.Crimson;
            lblPlayerATT.Location = new Point(384, 380);
            lblPlayerATT.Margin = new Padding(2, 0, 2, 0);
            lblPlayerATT.Name = "lblPlayerATT";
            lblPlayerATT.Size = new Size(13, 15);
            lblPlayerATT.TabIndex = 15;
            lblPlayerATT.Text = "0";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.BackgroundImage = Properties.Resources.pixil_frame_0_15;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(263, 376);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(29, 21);
            pictureBox3.TabIndex = 16;
            pictureBox3.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.BackgroundImage = Properties.Resources.small_shield;
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(351, 380);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(20, 17);
            pictureBox5.TabIndex = 18;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.BackgroundImage = Properties.Resources.small_sword;
            pictureBox6.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox6.Location = new Point(405, 380);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(20, 17);
            pictureBox6.TabIndex = 19;
            pictureBox6.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.BackgroundImage = Properties.Resources.pixil_frame_0_15;
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(939, 376);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(29, 21);
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 19;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.464481F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.464481F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.464481F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.464481F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.464481F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.191257F));
            tableLayoutPanel1.Location = new Point(911, 40);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(203, 31);
            tableLayoutPanel1.TabIndex = 21;
            // 
            // Play
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.battleback10;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1493, 685);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox3);
            Controls.Add(lblPlayerATT);
            Controls.Add(Card5);
            Controls.Add(Card4);
            Controls.Add(Card3);
            Controls.Add(Card2);
            Controls.Add(btnEndTurn);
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
            Margin = new Padding(2);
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
            ((System.ComponentModel.ISupportInitialize)Card2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card3).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card4).EndInit();
            ((System.ComponentModel.ISupportInitialize)Card5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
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
        private Button btnEndTurn;
        private PictureBox Card2;
        private PictureBox Card3;
        private PictureBox Card4;
        private PictureBox Card5;
        private Label lblPlayerATT;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox4;
        private System.Windows.Forms.Timer timer1;
        private TableLayoutPanel tableLayoutPanel1;
    }
}