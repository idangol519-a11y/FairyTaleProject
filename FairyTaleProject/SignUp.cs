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
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
          
            Manu myParent = (Manu)this.Owner;
            if (myParent.emptyUserSlot < myParent.UsersID.Length)
            {
                myParent.UsersID[myParent.emptyUserSlot] = SignUpID.Text;
                myParent.usersName[myParent.emptyUserSlot] = SignUpName.Text;
                myParent.emptyUserSlot++;
                this.Close();
            }
            else
            {
                SignUpID.Text = "error";
            }
            
            

        }
    }
}
