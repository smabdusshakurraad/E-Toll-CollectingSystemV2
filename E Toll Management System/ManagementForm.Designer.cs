namespace E_Toll_Management_System
{
    partial class ManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManagementForm));
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelStats = new System.Windows.Forms.Panel();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonTransaction = new System.Windows.Forms.Button();
            this.buttonUser = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.panelUp = new System.Windows.Forms.Panel();
            this.pictureLogOut = new System.Windows.Forms.PictureBox();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.pictureManagement = new System.Windows.Forms.PictureBox();
            this.labelManagementName = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.labelExit = new System.Windows.Forms.Label();
            this.buttonToll = new System.Windows.Forms.Button();
            this.tollManagement11 = new E_Toll_Management_System.TollManagement1();
            this.userList1 = new E_Toll_Management_System.UserList();
            this.transactionList1 = new E_Toll_Management_System.TransactionList();
            this.managementSettings1 = new E_Toll_Management_System.ManagementSettings();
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
            this.panelLeft.Controls.Add(this.panelStats);
            this.panelLeft.Controls.Add(this.buttonSettings);
            this.panelLeft.Controls.Add(this.buttonTransaction);
            this.panelLeft.Controls.Add(this.buttonUser);
            this.panelLeft.Controls.Add(this.buttonToll);
            this.panelLeft.Controls.Add(this.panelLogo);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(148, 640);
            this.panelLeft.TabIndex = 0;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.panelStats.Location = new System.Drawing.Point(2, 124);
            this.panelStats.Margin = new System.Windows.Forms.Padding(2);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(8, 49);
            this.panelStats.TabIndex = 5;
            // 
            // buttonSettings
            // 
            this.buttonSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonSettings.FlatAppearance.BorderSize = 0;
            this.buttonSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSettings.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSettings.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonSettings.Location = new System.Drawing.Point(10, 284);
            this.buttonSettings.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(139, 49);
            this.buttonSettings.TabIndex = 4;
            this.buttonSettings.Text = "Settings";
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Click += new System.EventHandler(this.ButtonSettings_Click);
            // 
            // buttonTransaction
            // 
            this.buttonTransaction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonTransaction.FlatAppearance.BorderSize = 0;
            this.buttonTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTransaction.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTransaction.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonTransaction.Location = new System.Drawing.Point(10, 231);
            this.buttonTransaction.Margin = new System.Windows.Forms.Padding(2);
            this.buttonTransaction.Name = "buttonTransaction";
            this.buttonTransaction.Size = new System.Drawing.Size(139, 49);
            this.buttonTransaction.TabIndex = 3;
            this.buttonTransaction.Text = "Transaction";
            this.buttonTransaction.UseVisualStyleBackColor = false;
            this.buttonTransaction.Click += new System.EventHandler(this.ButtonTransaction_Click);
            // 
            // buttonUser
            // 
            this.buttonUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonUser.FlatAppearance.BorderSize = 0;
            this.buttonUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUser.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUser.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonUser.Location = new System.Drawing.Point(8, 177);
            this.buttonUser.Margin = new System.Windows.Forms.Padding(2);
            this.buttonUser.Name = "buttonUser";
            this.buttonUser.Size = new System.Drawing.Size(139, 49);
            this.buttonUser.TabIndex = 2;
            this.buttonUser.Text = "User";
            this.buttonUser.UseVisualStyleBackColor = false;
            this.buttonUser.Click += new System.EventHandler(this.ButtonUser_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.panelLogo.Controls.Add(this.pictureLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Margin = new System.Windows.Forms.Padding(2);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(148, 119);
            this.panelLogo.TabIndex = 0;
            // 
            // pictureLogo
            // 
            this.pictureLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureLogo.Image")));
            this.pictureLogo.Location = new System.Drawing.Point(9, 13);
            this.pictureLogo.Margin = new System.Windows.Forms.Padding(2);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(129, 93);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogo.TabIndex = 1;
            this.pictureLogo.TabStop = false;
            // 
            // panelUp
            // 
            this.panelUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.panelUp.Controls.Add(this.pictureLogOut);
            this.panelUp.Controls.Add(this.buttonLogOut);
            this.panelUp.Controls.Add(this.pictureManagement);
            this.panelUp.Controls.Add(this.labelManagementName);
            this.panelUp.Controls.Add(this.labelName);
            this.panelUp.Controls.Add(this.labelExit);
            this.panelUp.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUp.Location = new System.Drawing.Point(148, 0);
            this.panelUp.Margin = new System.Windows.Forms.Padding(2);
            this.panelUp.Name = "panelUp";
            this.panelUp.Size = new System.Drawing.Size(490, 119);
            this.panelUp.TabIndex = 1;
            // 
            // pictureLogOut
            // 
            this.pictureLogOut.Image = ((System.Drawing.Image)(resources.GetObject("pictureLogOut.Image")));
            this.pictureLogOut.Location = new System.Drawing.Point(368, 74);
            this.pictureLogOut.Margin = new System.Windows.Forms.Padding(2);
            this.pictureLogOut.Name = "pictureLogOut";
            this.pictureLogOut.Size = new System.Drawing.Size(27, 24);
            this.pictureLogOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogOut.TabIndex = 5;
            this.pictureLogOut.TabStop = false;
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonLogOut.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLogOut.Location = new System.Drawing.Point(403, 72);
            this.buttonLogOut.Margin = new System.Windows.Forms.Padding(2);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Size = new System.Drawing.Size(77, 30);
            this.buttonLogOut.TabIndex = 4;
            this.buttonLogOut.Text = "Log out";
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.ButtonLogOut_Click);
            // 
            // pictureManagement
            // 
            this.pictureManagement.Image = ((System.Drawing.Image)(resources.GetObject("pictureManagement.Image")));
            this.pictureManagement.Location = new System.Drawing.Point(333, 38);
            this.pictureManagement.Margin = new System.Windows.Forms.Padding(2);
            this.pictureManagement.Name = "pictureManagement";
            this.pictureManagement.Size = new System.Drawing.Size(27, 24);
            this.pictureManagement.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureManagement.TabIndex = 3;
            this.pictureManagement.TabStop = false;
            // 
            // labelManagementName
            // 
            this.labelManagementName.AutoSize = true;
            this.labelManagementName.BackColor = System.Drawing.Color.Transparent;
            this.labelManagementName.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelManagementName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelManagementName.Location = new System.Drawing.Point(365, 47);
            this.labelManagementName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelManagementName.Name = "labelManagementName";
            this.labelManagementName.Size = new System.Drawing.Size(123, 16);
            this.labelManagementName.TabIndex = 2;
            this.labelManagementName.Text = "Management Panel";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.BackColor = System.Drawing.Color.Transparent;
            this.labelName.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelName.Location = new System.Drawing.Point(13, 17);
            this.labelName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(185, 75);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "E-Toll Collection\r\nManagement\r\nSystem ";
            // 
            // labelExit
            // 
            this.labelExit.AutoSize = true;
            this.labelExit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelExit.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExit.Location = new System.Drawing.Point(465, 7);
            this.labelExit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelExit.Name = "labelExit";
            this.labelExit.Size = new System.Drawing.Size(20, 19);
            this.labelExit.TabIndex = 0;
            this.labelExit.Text = "X";
            this.labelExit.Click += new System.EventHandler(this.LabelExit_Click);
            // 
            // buttonToll
            // 
            this.buttonToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.buttonToll.FlatAppearance.BorderSize = 0;
            this.buttonToll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonToll.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonToll.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonToll.Location = new System.Drawing.Point(10, 124);
            this.buttonToll.Margin = new System.Windows.Forms.Padding(2);
            this.buttonToll.Name = "buttonToll";
            this.buttonToll.Size = new System.Drawing.Size(139, 49);
            this.buttonToll.TabIndex = 1;
            this.buttonToll.Text = "Toll Management";
            this.buttonToll.UseVisualStyleBackColor = false;
            this.buttonToll.Click += new System.EventHandler(this.ButtonToll_Click);
            // 
            // tollManagement11
            // 
            this.tollManagement11.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tollManagement11.Location = new System.Drawing.Point(148, 124);
            this.tollManagement11.Name = "tollManagement11";
            this.tollManagement11.Size = new System.Drawing.Size(488, 513);
            this.tollManagement11.TabIndex = 5;
            this.tollManagement11.Load += new System.EventHandler(this.tollManagement11_Load);
            // 
            // userList1
            // 
            this.userList1.Location = new System.Drawing.Point(159, 136);
            this.userList1.Margin = new System.Windows.Forms.Padding(2);
            this.userList1.Name = "userList1";
            this.userList1.Size = new System.Drawing.Size(470, 545);
            this.userList1.TabIndex = 4;
            // 
            // transactionList1
            // 
            this.transactionList1.Location = new System.Drawing.Point(161, 136);
            this.transactionList1.Margin = new System.Windows.Forms.Padding(2);
            this.transactionList1.Name = "transactionList1";
            this.transactionList1.Size = new System.Drawing.Size(470, 545);
            this.transactionList1.TabIndex = 3;
            // 
            // managementSettings1
            // 
            this.managementSettings1.Location = new System.Drawing.Point(161, 136);
            this.managementSettings1.Margin = new System.Windows.Forms.Padding(2);
            this.managementSettings1.Name = "managementSettings1";
            this.managementSettings1.Size = new System.Drawing.Size(470, 545);
            this.managementSettings1.TabIndex = 2;
            // 
            // ManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 640);
            this.Controls.Add(this.tollManagement11);
            this.Controls.Add(this.userList1);
            this.Controls.Add(this.transactionList1);
            this.Controls.Add(this.managementSettings1);
            this.Controls.Add(this.panelUp);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManagementForm";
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
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonTransaction;
        private System.Windows.Forms.Button buttonUser;
        private System.Windows.Forms.Panel panelUp;
        private System.Windows.Forms.PictureBox pictureLogOut;
        private System.Windows.Forms.Button buttonLogOut;
        private System.Windows.Forms.PictureBox pictureManagement;
        private System.Windows.Forms.Label labelManagementName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelExit;
        private ManagementSettings managementSettings1;
        private TransactionList transactionList1;
        private UserList userList1;
        private System.Windows.Forms.Button buttonToll;
        private TollManagement1 tollManagement11;
    }
}