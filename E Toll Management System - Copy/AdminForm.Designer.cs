namespace E_Toll_Management_System
{
    partial class AdminForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelStats = new System.Windows.Forms.Panel();
            this.buttonAdminSettings = new System.Windows.Forms.Button();
            this.buttonUserList = new System.Windows.Forms.Button();
            this.buttonTollList = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.labelName = new System.Windows.Forms.Label();
            this.panelUp = new System.Windows.Forms.Panel();
            this.pictureLogOut = new System.Windows.Forms.PictureBox();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.pictureManagement = new System.Windows.Forms.PictureBox();
            this.labelAdminPanel = new System.Windows.Forms.Label();
            this.labelExit = new System.Windows.Forms.Label();
            this.buttonEmployee = new System.Windows.Forms.Button();
            this.adminSettings1 = new E_Toll_Management_System.AdminSettings();
            this.userListAdmin1 = new E_Toll_Management_System.UserListAdmin();
            this.tollList1 = new E_Toll_Management_System.TollList();
            this.employee1 = new E_Toll_Management_System.Employee();
            this.panelLeft.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.panelUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureManagement)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelLeft.Controls.Add(this.buttonEmployee);
            this.panelLeft.Controls.Add(this.panelStats);
            this.panelLeft.Controls.Add(this.buttonAdminSettings);
            this.panelLeft.Controls.Add(this.buttonUserList);
            this.panelLeft.Controls.Add(this.buttonTollList);
            this.panelLeft.Controls.Add(this.panelLogo);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(198, 850);
            this.panelLeft.TabIndex = 1;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.panelStats.Location = new System.Drawing.Point(3, 152);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(10, 60);
            this.panelStats.TabIndex = 5;
            // 
            // buttonAdminSettings
            // 
            this.buttonAdminSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonAdminSettings.FlatAppearance.BorderSize = 0;
            this.buttonAdminSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAdminSettings.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAdminSettings.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonAdminSettings.Location = new System.Drawing.Point(13, 350);
            this.buttonAdminSettings.Name = "buttonAdminSettings";
            this.buttonAdminSettings.Size = new System.Drawing.Size(185, 60);
            this.buttonAdminSettings.TabIndex = 4;
            this.buttonAdminSettings.Text = "Settings";
            this.buttonAdminSettings.UseVisualStyleBackColor = false;
            this.buttonAdminSettings.Click += new System.EventHandler(this.ButtonAdminSettings_Click);
            // 
            // buttonUserList
            // 
            this.buttonUserList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonUserList.FlatAppearance.BorderSize = 0;
            this.buttonUserList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUserList.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUserList.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonUserList.Location = new System.Drawing.Point(13, 284);
            this.buttonUserList.Name = "buttonUserList";
            this.buttonUserList.Size = new System.Drawing.Size(185, 60);
            this.buttonUserList.TabIndex = 3;
            this.buttonUserList.Text = "User";
            this.buttonUserList.UseVisualStyleBackColor = false;
            this.buttonUserList.Click += new System.EventHandler(this.ButtonUserList_Click);
            // 
            // buttonTollList
            // 
            this.buttonTollList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonTollList.FlatAppearance.BorderSize = 0;
            this.buttonTollList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTollList.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTollList.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonTollList.Location = new System.Drawing.Point(10, 218);
            this.buttonTollList.Name = "buttonTollList";
            this.buttonTollList.Size = new System.Drawing.Size(185, 60);
            this.buttonTollList.TabIndex = 2;
            this.buttonTollList.Text = "Toll";
            this.buttonTollList.UseVisualStyleBackColor = false;
            this.buttonTollList.Click += new System.EventHandler(this.ButtonTollList_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelLogo.Controls.Add(this.pictureLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(198, 146);
            this.panelLogo.TabIndex = 0;
            // 
            // pictureLogo
            // 
            this.pictureLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureLogo.Image")));
            this.pictureLogo.Location = new System.Drawing.Point(12, 16);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(172, 114);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogo.TabIndex = 1;
            this.pictureLogo.TabStop = false;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.BackColor = System.Drawing.Color.Transparent;
            this.labelName.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelName.Location = new System.Drawing.Point(17, 21);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(229, 102);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "E-Toll Collection\r\nManagement\r\nSystem ";
            // 
            // panelUp
            // 
            this.panelUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.panelUp.Controls.Add(this.pictureLogOut);
            this.panelUp.Controls.Add(this.buttonLogOut);
            this.panelUp.Controls.Add(this.pictureManagement);
            this.panelUp.Controls.Add(this.labelAdminPanel);
            this.panelUp.Controls.Add(this.labelName);
            this.panelUp.Controls.Add(this.labelExit);
            this.panelUp.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUp.Location = new System.Drawing.Point(198, 0);
            this.panelUp.Name = "panelUp";
            this.panelUp.Size = new System.Drawing.Size(652, 146);
            this.panelUp.TabIndex = 2;
            // 
            // pictureLogOut
            // 
            this.pictureLogOut.Image = ((System.Drawing.Image)(resources.GetObject("pictureLogOut.Image")));
            this.pictureLogOut.Location = new System.Drawing.Point(490, 91);
            this.pictureLogOut.Name = "pictureLogOut";
            this.pictureLogOut.Size = new System.Drawing.Size(36, 30);
            this.pictureLogOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogOut.TabIndex = 5;
            this.pictureLogOut.TabStop = false;
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonLogOut.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLogOut.Location = new System.Drawing.Point(537, 88);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Size = new System.Drawing.Size(103, 37);
            this.buttonLogOut.TabIndex = 4;
            this.buttonLogOut.Text = "Log out";
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.ButtonLogOut_Click);
            // 
            // pictureManagement
            // 
            this.pictureManagement.Image = ((System.Drawing.Image)(resources.GetObject("pictureManagement.Image")));
            this.pictureManagement.Location = new System.Drawing.Point(491, 47);
            this.pictureManagement.Name = "pictureManagement";
            this.pictureManagement.Size = new System.Drawing.Size(36, 30);
            this.pictureManagement.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureManagement.TabIndex = 3;
            this.pictureManagement.TabStop = false;
            // 
            // labelAdminPanel
            // 
            this.labelAdminPanel.AutoSize = true;
            this.labelAdminPanel.BackColor = System.Drawing.Color.Transparent;
            this.labelAdminPanel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdminPanel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelAdminPanel.Location = new System.Drawing.Point(539, 58);
            this.labelAdminPanel.Name = "labelAdminPanel";
            this.labelAdminPanel.Size = new System.Drawing.Size(101, 18);
            this.labelAdminPanel.TabIndex = 2;
            this.labelAdminPanel.Text = "Admin Panel";
            // 
            // labelExit
            // 
            this.labelExit.AutoSize = true;
            this.labelExit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelExit.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExit.Location = new System.Drawing.Point(620, 9);
            this.labelExit.Name = "labelExit";
            this.labelExit.Size = new System.Drawing.Size(23, 21);
            this.labelExit.TabIndex = 0;
            this.labelExit.Text = "X";
            this.labelExit.Click += new System.EventHandler(this.LabelExit_Click);
            // 
            // buttonEmployee
            // 
            this.buttonEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonEmployee.FlatAppearance.BorderSize = 0;
            this.buttonEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonEmployee.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEmployee.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonEmployee.Location = new System.Drawing.Point(13, 152);
            this.buttonEmployee.Name = "buttonEmployee";
            this.buttonEmployee.Size = new System.Drawing.Size(185, 60);
            this.buttonEmployee.TabIndex = 6;
            this.buttonEmployee.Text = "Employee";
            this.buttonEmployee.UseVisualStyleBackColor = false;
            this.buttonEmployee.Click += new System.EventHandler(this.ButtonEmployee_Click);
            // 
            // adminSettings1
            // 
            this.adminSettings1.Location = new System.Drawing.Point(212, 157);
            this.adminSettings1.Name = "adminSettings1";
            this.adminSettings1.Size = new System.Drawing.Size(626, 671);
            this.adminSettings1.TabIndex = 3;
            // 
            // userListAdmin1
            // 
            this.userListAdmin1.Location = new System.Drawing.Point(212, 157);
            this.userListAdmin1.Name = "userListAdmin1";
            this.userListAdmin1.Size = new System.Drawing.Size(626, 671);
            this.userListAdmin1.TabIndex = 4;
            // 
            // tollList1
            // 
            this.tollList1.Location = new System.Drawing.Point(212, 157);
            this.tollList1.Name = "tollList1";
            this.tollList1.Size = new System.Drawing.Size(626, 671);
            this.tollList1.TabIndex = 5;
            // 
            // employee1
            // 
            this.employee1.Location = new System.Drawing.Point(212, 157);
            this.employee1.Name = "employee1";
            this.employee1.Size = new System.Drawing.Size(626, 671);
            this.employee1.TabIndex = 6;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 850);
            this.Controls.Add(this.employee1);
            this.Controls.Add(this.tollList1);
            this.Controls.Add(this.userListAdmin1);
            this.Controls.Add(this.adminSettings1);
            this.Controls.Add(this.panelUp);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminForm";
            this.panelLeft.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.panelUp.ResumeLayout(false);
            this.panelUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureManagement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Button buttonAdminSettings;
        private System.Windows.Forms.Button buttonUserList;
        private System.Windows.Forms.Button buttonTollList;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Panel panelUp;
        private System.Windows.Forms.PictureBox pictureLogOut;
        private System.Windows.Forms.Button buttonLogOut;
        private System.Windows.Forms.PictureBox pictureManagement;
        private System.Windows.Forms.Label labelAdminPanel;
        private System.Windows.Forms.Label labelExit;
        private System.Windows.Forms.Button buttonEmployee;
        private AdminSettings adminSettings1;
        private UserListAdmin userListAdmin1;
        private TollList tollList1;
        private Employee employee1;
    }
}