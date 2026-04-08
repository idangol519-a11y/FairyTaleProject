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
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // תיקון: משתמשים ב-Owner במקום ב-MdiParent
            Manu myParent = (Manu)this.Owner;

            // בדיקה ליתר ביטחון שהקשר קיים
            if (myParent == null)
            {
                MessageBox.Show("Error: Owner not found");
                return;
            }

            String testID = textBoxID.Text;
            bool found = false;

            // רצים על המערך של האבא
            for (int i = 0; i < myParent.UsersID.Length; i++)
            {
                if (myParent.UsersID[i] != null && myParent.UsersID[i] == testID)
                {
                    found = true;
                    // כאן תפתח את חלון המשחק בהמשך
                    SignUpPopUp.Text = "Opening game...";
                    myParent.currentUser = i;
                    Play PlayF = new Play();
                    PlayF.Owner = this.Owner;
                    PlayF.Show();
                    this.Hide();
                    break;
                }
            }

            if (!found)
            {
                SignUpPopUp.Text = "ID not found. Try and sign up instead (=";
            }
        }

        private void textBoxID_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SignUp SignUpF = new SignUp();
            SignUpF.Owner = this.Owner;
            SignUpF.Show();
            this.Hide();
        }
    }
}
