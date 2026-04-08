namespace FairyTaleProject
{
    partial class SignIn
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
            textBoxID = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SignUpPopUp = new Label();
            SuspendLayout();
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(279, 12);
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(231, 30);
            textBoxID.TabIndex = 0;
            textBoxID.Text = "ID";
            textBoxID.TextChanged += textBoxID_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(516, 13);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "ENTER";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(516, 48);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Sign up";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // SignUpPopUp
            // 
            SignUpPopUp.AutoSize = true;
            SignUpPopUp.Location = new Point(516, 91);
            SignUpPopUp.Name = "SignUpPopUp";
            SignUpPopUp.Size = new Size(0, 23);
            SignUpPopUp.TabIndex = 4;
            // 
            // SignIn
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(SignUpPopUp);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxID);
            IsMdiContainer = true;
            Name = "SignIn";
            Text = "SignIn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxID;
        private Button button1;
        private Button button2;
        private Label SignUpPopUp;
    }
}