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
    public partial class Manu : Form
    {
        public Manu()
        {
            InitializeComponent();

        }

        public string[] UsersID = new string[10];
        public String[] usersName = new String[10];
        public int emptyUserSlot = 0;
        public int currentUser = 0;             
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label1.Text = comboBox1.SelectedItem.ToString();
            if (comboBox1.SelectedItem.ToString() == "About")
                new About().Show();
            else
                Application.Exit();
        }

        private void bSignIn_Click(object sender, EventArgs e)
        {

            SignIn SignInF = new SignIn();
            SignInF.Show(this);
            
        }
    }
}
