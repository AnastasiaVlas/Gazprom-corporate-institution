
namespace Gazprom_corporate_institution
{
    partial class DobNapr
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DobNapr));
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonDob = new System.Windows.Forms.Button();
            this.textBoxTreb = new System.Windows.Forms.TextBox();
            this.labelTreb = new System.Windows.Forms.Label();
            this.textBoxNaz = new System.Windows.Forms.TextBox();
            this.labelNazvanie = new System.Windows.Forms.Label();
            this.textBoxCodeNapr = new System.Windows.Forms.TextBox();
            this.labelCodeNapr = new System.Windows.Forms.Label();
            this.buttonVihod = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.buttonVihod);
            this.panel1.Controls.Add(this.buttonDob);
            this.panel1.Controls.Add(this.textBoxTreb);
            this.panel1.Controls.Add(this.labelTreb);
            this.panel1.Controls.Add(this.textBoxNaz);
            this.panel1.Controls.Add(this.labelNazvanie);
            this.panel1.Controls.Add(this.textBoxCodeNapr);
            this.panel1.Controls.Add(this.labelCodeNapr);
            this.panel1.Location = new System.Drawing.Point(3, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(575, 812);
            this.panel1.TabIndex = 6;
            // 
            // buttonDob
            // 
            this.buttonDob.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.buttonDob.Location = new System.Drawing.Point(77, 703);
            this.buttonDob.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonDob.Name = "buttonDob";
            this.buttonDob.Size = new System.Drawing.Size(423, 47);
            this.buttonDob.TabIndex = 15;
            this.buttonDob.Text = "Добавить";
            this.buttonDob.UseVisualStyleBackColor = true;
            this.buttonDob.Click += new System.EventHandler(this.buttonDob_Click_1);
            // 
            // textBoxTreb
            // 
            this.textBoxTreb.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.textBoxTreb.Location = new System.Drawing.Point(77, 225);
            this.textBoxTreb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxTreb.Multiline = true;
            this.textBoxTreb.Name = "textBoxTreb";
            this.textBoxTreb.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxTreb.Size = new System.Drawing.Size(421, 454);
            this.textBoxTreb.TabIndex = 14;
            // 
            // labelTreb
            // 
            this.labelTreb.AutoSize = true;
            this.labelTreb.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.labelTreb.Location = new System.Drawing.Point(73, 199);
            this.labelTreb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTreb.Name = "labelTreb";
            this.labelTreb.Size = new System.Drawing.Size(104, 23);
            this.labelTreb.TabIndex = 13;
            this.labelTreb.Text = "Требования";
            // 
            // textBoxNaz
            // 
            this.textBoxNaz.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.textBoxNaz.Location = new System.Drawing.Point(76, 127);
            this.textBoxNaz.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxNaz.Multiline = true;
            this.textBoxNaz.Name = "textBoxNaz";
            this.textBoxNaz.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxNaz.Size = new System.Drawing.Size(423, 53);
            this.textBoxNaz.TabIndex = 12;
            // 
            // labelNazvanie
            // 
            this.labelNazvanie.AutoSize = true;
            this.labelNazvanie.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.labelNazvanie.Location = new System.Drawing.Point(73, 87);
            this.labelNazvanie.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNazvanie.Name = "labelNazvanie";
            this.labelNazvanie.Size = new System.Drawing.Size(86, 23);
            this.labelNazvanie.TabIndex = 11;
            this.labelNazvanie.Text = "Название";
            // 
            // textBoxCodeNapr
            // 
            this.textBoxCodeNapr.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.textBoxCodeNapr.Location = new System.Drawing.Point(443, 48);
            this.textBoxCodeNapr.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxCodeNapr.Name = "textBoxCodeNapr";
            this.textBoxCodeNapr.Size = new System.Drawing.Size(56, 29);
            this.textBoxCodeNapr.TabIndex = 10;
            this.textBoxCodeNapr.Visible = false;
            // 
            // labelCodeNapr
            // 
            this.labelCodeNapr.AutoSize = true;
            this.labelCodeNapr.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.labelCodeNapr.Location = new System.Drawing.Point(392, 57);
            this.labelCodeNapr.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCodeNapr.Name = "labelCodeNapr";
            this.labelCodeNapr.Size = new System.Drawing.Size(40, 23);
            this.labelCodeNapr.TabIndex = 9;
            this.labelCodeNapr.Text = "Код";
            this.labelCodeNapr.Visible = false;
            // 
            // buttonVihod
            // 
            this.buttonVihod.BackColor = System.Drawing.Color.Transparent;
            this.buttonVihod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonVihod.Font = new System.Drawing.Font("Calibri", 10.8F);
            this.buttonVihod.ForeColor = System.Drawing.Color.White;
            this.buttonVihod.Location = new System.Drawing.Point(484, 2);
            this.buttonVihod.Margin = new System.Windows.Forms.Padding(4);
            this.buttonVihod.Name = "buttonVihod";
            this.buttonVihod.Size = new System.Drawing.Size(88, 33);
            this.buttonVihod.TabIndex = 16;
            this.buttonVihod.Text = "Назад";
            this.buttonVihod.UseVisualStyleBackColor = false;
            this.buttonVihod.Click += new System.EventHandler(this.buttonVihod_Click);
            // 
            // DobNapr
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(577, 816);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DobNapr";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавить направление стажировки";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button buttonDob;
        private System.Windows.Forms.TextBox textBoxTreb;
        private System.Windows.Forms.Label labelTreb;
        private System.Windows.Forms.TextBox textBoxNaz;
        private System.Windows.Forms.Label labelNazvanie;
        private System.Windows.Forms.TextBox textBoxCodeNapr;
        private System.Windows.Forms.Label labelCodeNapr;
        private System.Windows.Forms.Button buttonVihod;
    }
}