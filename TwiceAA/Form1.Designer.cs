namespace TwiceAA
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCad = new Label();
            btnEntra = new Button();
            txtLogin = new TextBox();
            label1 = new Label();
            txtSenha = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // lblCad
            // 
            lblCad.AutoSize = true;
            lblCad.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCad.Location = new Point(216, 52);
            lblCad.Name = "lblCad";
            lblCad.Size = new Size(326, 41);
            lblCad.TabIndex = 0;
            lblCad.Text = "Acesso ao sistema";
            // 
            // btnEntra
            // 
            btnEntra.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntra.Location = new Point(331, 339);
            btnEntra.Name = "btnEntra";
            btnEntra.Size = new Size(97, 32);
            btnEntra.TabIndex = 1;
            btnEntra.Text = "Entrar";
            btnEntra.UseVisualStyleBackColor = true;
            btnEntra.Click += btnEntra_Click;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(274, 171);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(240, 23);
            txtLogin.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(180, 174);
            label1.Name = "label1";
            label1.Size = new Size(49, 21);
            label1.TabIndex = 3;
            label1.Text = "Login";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(274, 241);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(240, 23);
            txtSenha.TabIndex = 4;
            txtSenha.TextChanged += txtSenha_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(180, 243);
            label2.Name = "label2";
            label2.Size = new Size(53, 21);
            label2.TabIndex = 5;
            label2.Text = "Senha";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.twice_grupo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(842, 496);
            Controls.Add(label2);
            Controls.Add(txtSenha);
            Controls.Add(label1);
            Controls.Add(txtLogin);
            Controls.Add(btnEntra);
            Controls.Add(lblCad);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCad;
        private Button btnEntra;
        private TextBox txtLogin;
        private Label label1;
        private TextBox txtSenha;
        private Label label2;
    }
}
