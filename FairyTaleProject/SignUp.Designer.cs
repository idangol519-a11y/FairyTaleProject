namespace FairyTaleProject
{
    partial class SignUp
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
            SignUpName = new TextBox();
            SignUpID = new TextBox();
            btnCreateAccount = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // SignUpName
            // 
            SignUpName.Location = new Point(297, 102);
            SignUpName.Name = "SignUpName";
            SignUpName.Size = new Size(186, 30);
            SignUpName.TabIndex = 0;
            // 
            // SignUpID
            // 
            SignUpID.Location = new Point(297, 181);
            SignUpID.Name = "SignUpID";
            SignUpID.Size = new Size(186, 30);
            SignUpID.TabIndex = 1;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Location = new Point(510, 130);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(94, 54);
            btnCreateAccount.TabIndex = 2;
            btnCreateAccount.Text = "Create account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(236, 109);
            label1.Name = "label1";
            label1.Size = new Size(60, 23);
            label1.TabIndex = 3;
            label1.Text = "Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(260, 184);
            label2.Name = "label2";
            label2.Size = new Size(31, 23);
            label2.TabIndex = 4;
            label2.Text = "ID:";
            label2.Click += label2_Click;
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCreateAccount);
            Controls.Add(SignUpID);
            Controls.Add(SignUpName);
            Name = "SignUp";
            Text = "SignUp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SignUpName;
        private TextBox SignUpID;
        private Button btnCreateAccount;
        private Label label1;
        private Label label2;
    }
}