using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FairyTaleProject
{
    public partial class Play : Form
    {
        public Play()
        {
            InitializeComponent();
        }
        public int PlayerHP = 100;
        public int EnemyHP = 100;
        public int PlayerATK = 0;
        public int EnemyATK = 0;
        public int PlayerDEF = 0;
        public int TurnCount = 1;
        // Idan

        //

        private void Play_Load(object sender, EventArgs e)
        {
            Manu myParent = (Manu)this.Owner;
            PlayIndicator.Text = "hello " + myParent.usersName[myParent.currentUser];
            PlayerName.Text = myParent.usersName[myParent.currentUser];
            lblBossHP.Text = EnemyHP.ToString();
        }

        private void Player_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void DECK_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Card1_Click(object sender, EventArgs e)
        {
            Card1.Image = Properties.Resources.Gemini_Generated_Image_k3vobnk3vobnk3vo;

        }
    }
}
