namespace E_Toll_Management_System
{
    partial class UserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm));
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelStats = new System.Windows.Forms.Panel();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonToll = new System.Windows.Forms.Button();
            this.buttonVehicle = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMiddle = new System.Windows.Forms.Panel();
            this.vehicle1 = new E_Toll_Management_System.Vehicle();
            this.toll1 = new E_Toll_Management_System.Toll();
            this.settings1 = new E_Toll_Management_System.Settings();
            this.pBoxLogOut = new System.Windows.Forms.PictureBox();
            this.pBoxHome = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.labelExit = new System.Windows.Forms.Label();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.panelLeft.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxLogOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxHome)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelLeft.Controls.Add(this.panelStats);
            this.panelLeft.Controls.Add(this.buttonSettings);
            this.panelLeft.Controls.Add(this.buttonToll);
            this.panelLeft.Controls.Add(this.buttonVehicle);
            this.panelLeft.Controls.Add(this.panelLogo);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(221, 750);
            this.panelLeft.TabIndex = 0;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.panelStats.Location = new System.Drawing.Point(3, 167);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(10, 60);
            this.panelStats.TabIndex = 4;
            // 
            // buttonSettings
            // 
            this.buttonSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonSettings.FlatAppearance.BorderSize = 0;
            this.buttonSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSettings.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSettings.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonSettings.Location = new System.Drawing.Point(15, 300);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(196, 60);
            this.buttonSettings.TabIndex = 3;
            this.buttonSettings.Text = "Settings";
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Click += new System.EventHandler(this.ButtonSettings_Click);
            // 
            // buttonToll
            // 
            this.buttonToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonToll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.buttonToll.FlatAppearance.BorderSize = 0;
            this.buttonToll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonToll.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonToll.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonToll.Location = new System.Drawing.Point(15, 234);
            this.buttonToll.Name = "buttonToll";
            this.buttonToll.Size = new System.Drawing.Size(196, 60);
            this.buttonToll.TabIndex = 2;
            this.buttonToll.Text = "Toll";
            this.buttonToll.UseVisualStyleBackColor = false;
            this.buttonToll.Click += new System.EventHandler(this.ButtonToll_Click);
            // 
            // buttonVehicle
            // 
            this.buttonVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonVehicle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonVehicle.FlatAppearance.BorderSize = 0;
            this.buttonVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonVehicle.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVehicle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonVehicle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonVehicle.Location = new System.Drawing.Point(15, 167);
            this.buttonVehicle.Name = "buttonVehicle";
            this.buttonVehicle.Size = new System.Drawing.Size(196, 60);
            this.buttonVehicle.TabIndex = 1;
            this.buttonVehicle.Text = "Vehicle";
            this.buttonVehicle.UseVisualStyleBackColor = false;
            this.buttonVehicle.Click += new System.EventHandler(this.ButtonVehicle_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(221, 161);
            this.panelLogo.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(21, 17);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(177, 123);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelMiddle
            // 
            this.panelMiddle.Controls.Add(this.buttonLogOut);
            this.panelMiddle.Controls.Add(this.vehicle1);
            this.panelMiddle.Controls.Add(this.toll1);
            this.panelMiddle.Controls.Add(this.settings1);
            this.panelMiddle.Controls.Add(this.pBoxLogOut);
            this.panelMiddle.Controls.Add(this.pBoxHome);
            this.panelMiddle.Controls.Add(this.label1);
            this.panelMiddle.Controls.Add(this.labelName);
            this.panelMiddle.Controls.Add(this.labelExit);
            this.panelMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMiddle.Location = new System.Drawing.Point(221, 0);
            this.panelMiddle.Name = "panelMiddle";
            this.panelMiddle.Size = new System.Drawing.Size(689, 750);
            this.panelMiddle.TabIndex = 6;
            // 
            // vehicle1
            // 
            this.vehicle1.Location = new System.Drawing.Point(0, 171);
            this.vehicle1.Name = "vehicle1";
            this.vehicle1.Size = new System.Drawing.Size(689, 583);
            this.vehicle1.TabIndex = 8;
            // 
            // toll1
            // 
            this.toll1.Location = new System.Drawing.Point(0, 170);
            this.toll1.Name = "toll1";
            this.toll1.Size = new System.Drawing.Size(689, 577);
            this.toll1.TabIndex = 7;
            // 
            // settings1
            // 
            this.settings1.Location = new System.Drawing.Point(0, 171);
            this.settings1.Name = "settings1";
            this.settings1.Size = new System.Drawing.Size(689, 576);
            this.settings1.TabIndex = 6;
            // 
            // pBoxLogOut
            // 
            this.pBoxLogOut.Image = ((System.Drawing.Image)(resources.GetObject("pBoxLogOut.Image")));
            this.pBoxLogOut.Location = new System.Drawing.Point(518, 110);
            this.pBoxLogOut.Name = "pBoxLogOut";
            this.pBoxLogOut.Size = new System.Drawing.Size(40, 30);
            this.pBoxLogOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBoxLogOut.TabIndex = 5;
            this.pBoxLogOut.TabStop = false;
            // 
            // pBoxHome
            // 
            this.pBoxHome.Image = ((System.Drawing.Image)(resources.GetObject("pBoxHome.Image")));
            this.pBoxHome.Location = new System.Drawing.Point(22, 110);
            this.pBoxHome.Name = "pBoxHome";
            this.pBoxHome.Size = new System.Drawing.Size(29, 28);
            this.pBoxHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBoxHome.TabIndex = 3;
            this.pBoxHome.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.label1.Location = new System.Drawing.Point(57, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "User Panel";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelName.Location = new System.Drawing.Point(15, 17);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(327, 74);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "E-Toll Collection\r\nManagement System";
            // 
            // labelExit
            // 
            this.labelExit.AutoSize = true;
            this.labelExit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelExit.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExit.Location = new System.Drawing.Point(650, 17);
            this.labelExit.Name = "labelExit";
            this.labelExit.Size = new System.Drawing.Size(23, 21);
            this.labelExit.TabIndex = 0;
            this.labelExit.Text = "X";
            this.labelExit.Click += new System.EventHandler(this.LabelExit_Click);
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(210)))), ((int)(((byte)(251)))));
            this.buttonLogOut.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLogOut.Location = new System.Drawing.Point(564, 110);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Size = new System.Drawing.Size(109, 30);
            this.buttonLogOut.TabIndex = 9;
            this.buttonLogOut.Text = "Log out";
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.ButtonLogOut_Click);
            // 
            // UserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 750);
            this.Controls.Add(this.panelMiddle);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UserForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserForm";
            this.panelLeft.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMiddle.ResumeLayout(false);
            this.panelMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxLogOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBoxHome)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonToll;
        private System.Windows.Forms.Button buttonVehicle;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel panelMiddle;
        private System.Windows.Forms.Label labelExit;
        private System.Windows.Forms.PictureBox pBoxLogOut;
        private System.Windows.Forms.PictureBox pBoxHome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelName;
        private Vehicle vehicle1;
        private Toll toll1;
        private Settings settings1;
        private System.Windows.Forms.Button buttonLogOut;
    }
}