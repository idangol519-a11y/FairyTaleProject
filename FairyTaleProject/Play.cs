using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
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
          //  this.StartPosition = FormStartPosition.CenterScreen; // הגדרה למרכז המסך
            string[] options = { "Attack", "Defense", "AttackX2", "Upgrade" };
            for (int i = 0; i < 5; i++)
            {
                int randomIndex = rnd.Next(options.Length);
                string randomCard = options[randomIndex];
                hand.Add(randomCard);
            }
            RefreshHandUI();

        }
        public int PlayerHP = 100;// החיים של השחקן 
        public int EnemyHP = 200;// החיים של האויב
        public int PlayerATK = 0;// הנזק שהשחקן יכול לגרום
        public int EnemyATK = 0;// הנזק שהאויב יכול לגרום
        public int PlayerDEF = 0;// ההגנה של השחקן
        public int bonusDEF = 0;// המקדם של ההגנה
        public int TurnCount = 1;// מספר התורות שעברו
        int actionsLeft = 3; // כמה פעולות נותרו בתור הנוכחי
        List<string> hand = new List<string>(); // היד של השחקן (עד 5 קלפים)
        Random rnd = new Random();

        private void RefreshHandUI()
        {
            PictureBox[] pictureBoxes = { Card1, Card2, Card3, Card4, Card5 };
            for (int i = 0; i < 5; i++)
            {
                if (i < hand.Count)
                {
                    pictureBoxes[i].Visible = true;

                    switch (hand[i])
                    {
                        case "Attack":
                            pictureBoxes[i].Image = Properties.Resources.Gemini_Generated_Image_e8cnpge8cnpge8cn;
                            break;
                        case "Defense":
                            pictureBoxes[i].Image = Properties.Resources.Gemini_Generated_Image_k3vobnk3vobnk3vo;
                            break;
                        case "AttackX2":
                            pictureBoxes[i].Image = Properties.Resources.Gemini_Generated_Image_aobaajaobaajaoba;
                            break;
                        case "Upgrade":
                            pictureBoxes[i].Image = Properties.Resources.Gemini_Generated_Image_kyk53skyk53skyk5;
                            break;
                    }
                }
                else
                {
                    pictureBoxes[i].Visible = false;
                }
            }
        }

        private void Play_Load(object sender, EventArgs e)
        {
            Manu myParent = (Manu)this.Owner;
            PlayIndicator.Text = "hello " + myParent.usersName[myParent.currentUser];
            PlayerName.Text = myParent.usersName[myParent.currentUser];
            lblBossHP.Text = EnemyHP.ToString();
            lblPlayerHP.Text = PlayerHP.ToString();
            lblPlayerDEF.Text = PlayerDEF.ToString();
            lblPlayerATT.Text = PlayerATK.ToString();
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (actionsLeft <= 0)
            {
                MessageBox.Show("אין לך מספיק פעולות כדי לשלוף קלף!");
                return;
            }
            if (hand.Count < 5)
            {
                string[] cardTypes = { "Attack", "Defense", "AttackX2", "Upgrade" };
                string newCard = cardTypes[rnd.Next(cardTypes.Length)];
                hand.Add(newCard);
                actionsLeft--;
                RefreshHandUI();
                MessageBox.Show("שלפת קלף: " + newCard + ". נגמר לך התורות.");

            }
            else
            {
                MessageBox.Show("היד מלאה! אי אפשר לשלוף יותר מ-5 קלפים.");
            }
        }

        private void btnEndTurn_Click(object sender, EventArgs e)
        {

            TurnCount++;
            MessageBox.Show("סיימת את התור. תור " + TurnCount);
            EnemyTurn();
            actionsLeft = 3; // איפוס הפעולות לתור הבא
            MessageBox.Show("תור חדש התחיל. יש לך " + actionsLeft + " שניות עד שהוא תוקף שוב.");


        }
        private void EnemyTurn()
        {
            int action = 0;
            int DefenseUsed = 0;

            for (int i = 0; i < 2; i++)
            {
                action = rnd.Next(3);
                if (action == 0)
                {
                    
                    MessageBox.Show("האויב תוקף!");
                    DefenseUsed = Math.Min(PlayerDEF, 10 + EnemyATK);
                    PlayerDEF -= DefenseUsed;
                    PlayerHP -= Math.Max(10 + EnemyATK - PlayerDEF-DefenseUsed,0);

                   

                    lblPlayerHP.Text = PlayerHP.ToString();
                    if (PlayerHP <= 0)
                    {
                        MessageBox.Show("הפסדת!");
                        this.Close(); // סוגר את חלון המשחק
                        break;
                    }

                }
                else if (action == 1)
                {
                    EnemyATK += 2;
                    MessageBox.Show("האויב מתחזק!");
                }
                else
                {
                    MessageBox.Show("האויב פספס את המכה שלו ...");
                }
            }

        }

        private void Card1_Click(object sender, EventArgs e)// כשלוחצים על קלף ביד
        {
            UseCard(0);

        }

        private void Card2_Click(object sender, EventArgs e)
        {
            UseCard(1);

        }

        private void Card3_Click(object sender, EventArgs e)
        {
            UseCard(2);

        }

        private void Card4_Click(object sender, EventArgs e)
        {
            UseCard(3);

        }

        private void Card5_Click(object sender, EventArgs e)
        {
            UseCard(4);
        }
        private void UseCard(int cardIndex)
        {
            // בדיקה שיש קלף במיקום הזה ושיש פעולות
            if (hand.Count > cardIndex && actionsLeft > 0)
            {
                string cardType = hand[cardIndex];

                switch (cardType)
                {
                    case "Attack":
                        EnemyHP -= (10 + PlayerATK);
                        break;
                    case "Defense":
                        PlayerDEF += 10 + bonusDEF;
                        break;
                    case "AttackX2":
                        EnemyHP -= ((10+PlayerATK )* 2);
                        break;
                    case "Upgrade":
                        DialogResult result = MessageBox.Show("במה תרצה להתחזק? \n Yes - התקפה  \n No - הגנה", "בחירת שדרוג", MessageBoxButtons.YesNo);
                        if (result == DialogResult.Yes)
                        {
                            PlayerATK += 5;
                            MessageBox.Show("ההתקפה שלך התחזקה!");
                        }
                        else
                        {
                            bonusDEF += 5;
                            MessageBox.Show("ההגנה שלך התחזקה!");
                        }
                        break;
                }

                // הסרה מהרשימה לפי המיקום שנלחץ
                hand.RemoveAt(cardIndex);
                actionsLeft--;

                RefreshHandUI();
                lblBossHP.Text = EnemyHP.ToString();
                lblPlayerDEF.Text = PlayerDEF.ToString();
                lblPlayerATT.Text = PlayerATK.ToString();

                // כאן אפשר להוסיף בדיקה אם האויב מת
                if (EnemyHP <= 0) MessageBox.Show("ניצחת!");
            }
            else if (actionsLeft <= 0)
            {
                MessageBox.Show("נגמרו הפעולות!");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int countdown = 20; // זמן ההמתנה בין תורות האויב
            if (countdown > 0)
            {
                countdown--;
                MessageBox.Show("האויב תוקף בעוד " + countdown + " שניות!");

            }
            else
            {
                MessageBox.Show("סיימת את התור. תור " + TurnCount);

                
                EnemyTurn();
            }


            TurnCount++;
            
           
            actionsLeft = 2; // איפוס הפעולות לתור הבא
            MessageBox.Show("תור חדש התחיל. יש לך " + actionsLeft + " שניות עד שהוא תוקף שוב.");

        }
    }
}
