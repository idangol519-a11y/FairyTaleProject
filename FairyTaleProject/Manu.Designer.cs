namespace FairyTaleProject
{
    partial class Manu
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
            comboBox1 = new ComboBox();
            bSignIn = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Exit", "About" });
            comboBox1.Location = new Point(12, 12);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(204, 31);
            comboBox1.TabIndex = 0;
            comboBox1.Text = "File";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // bSignIn
            // 
            bSignIn.Location = new Point(222, 14);
            bSignIn.Name = "bSignIn";
            bSignIn.Size = new Size(204, 55);
            bSignIn.TabIndex = 1;
            bSignIn.Text = "Sign in";
            bSignIn.UseVisualStyleBackColor = true;
            bSignIn.Click += bSignIn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(274, 294);
            label1.Name = "label1";
            label1.Size = new Size(55, 23);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // Manu
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(bSignIn);
            Controls.Add(comboBox1);
            IsMdiContainer = true;
            Name = "Manu";
            Text = "Manu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Button bSignIn;
        private Label label1;
    }
}