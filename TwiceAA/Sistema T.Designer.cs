namespace TwiceAA
{
    partial class Sistema_T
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
            lbldata = new Label();
            lblDData = new Label();
            SuspendLayout();
            // 
            // lbldata
            // 
            lbldata.AutoSize = true;
            lbldata.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbldata.Location = new Point(280, 80);
            lbldata.Name = "lbldata";
            lbldata.Size = new Size(0, 40);
            lbldata.TabIndex = 0;
            lbldata.Click += lbldata_Click;
            // 
            // lblDData
            // 
            lblDData.AutoSize = true;
            lblDData.Location = new Point(323, 130);
            lblDData.Name = "lblDData";
            lblDData.Size = new Size(38, 15);
            lblDData.TabIndex = 1;
            lblDData.Text = "label1";
            // 
            // Sistema_T
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.twice_this_is_for_capa;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(742, 450);
            Controls.Add(lblDData);
            Controls.Add(lbldata);
            Name = "Sistema_T";
            Text = "Sistema_T";
            Load += Sistema_T_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbldata;
        private Label lblDData;
    }
}