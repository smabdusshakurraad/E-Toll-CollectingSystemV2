namespace E_Toll_Management_System
{
    partial class AdminSettings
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSettings));
            this.txtAConfirmPass = new System.Windows.Forms.TextBox();
            this.txtANewPass = new System.Windows.Forms.TextBox();
            this.txtACurrentPass = new System.Windows.Forms.TextBox();
            this.buttonASubmit = new System.Windows.Forms.Button();
            this.labelAConfirmPass = new System.Windows.Forms.Label();
            this.labelANewPass = new System.Windows.Forms.Label();
            this.labelACurrentPass = new System.Windows.Forms.Label();
            this.labelAdminCngPass = new System.Windows.Forms.Label();
            this.pictureAdmin = new System.Windows.Forms.PictureBox();
            this.labelAdminText = new System.Windows.Forms.Label();
            this.lblPassMatch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAConfirmPass
            // 
            this.txtAConfirmPass.Location = new System.Drawing.Point(132, 228);
            this.txtAConfirmPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAConfirmPass.Name = "txtAConfirmPass";
            this.txtAConfirmPass.PasswordChar = '*';
            this.txtAConfirmPass.Size = new System.Drawing.Size(150, 20);
            this.txtAConfirmPass.TabIndex = 59;
            this.txtAConfirmPass.TextChanged += new System.EventHandler(this.txtAConfirmPass_TextChanged);
            // 
            // txtANewPass
            // 
            this.txtANewPass.Location = new System.Drawing.Point(131, 188);
            this.txtANewPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtANewPass.Name = "txtANewPass";
            this.txtANewPass.PasswordChar = '*';
            this.txtANewPass.Size = new System.Drawing.Size(150, 20);
            this.txtANewPass.TabIndex = 58;
            this.txtANewPass.TextChanged += new System.EventHandler(this.txtANewPass_TextChanged);
            // 
            // txtACurrentPass
            // 
            this.txtACurrentPass.Location = new System.Drawing.Point(131, 146);
            this.txtACurrentPass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtACurrentPass.Name = "txtACurrentPass";
            this.txtACurrentPass.PasswordChar = '*';
            this.txtACurrentPass.Size = new System.Drawing.Size(150, 20);
            this.txtACurrentPass.TabIndex = 57;
            // 
            // buttonASubmit
            // 
            this.buttonASubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(247)))), ((int)(((byte)(165)))));
            this.buttonASubmit.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonASubmit.Location = new System.Drawing.Point(190, 266);
            this.buttonASubmit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonASubmit.Name = "buttonASubmit";
            this.buttonASubmit.Size = new System.Drawing.Size(92, 41);
            this.buttonASubmit.TabIndex = 56;
            this.buttonASubmit.Text = "Submit";
            this.buttonASubmit.UseVisualStyleBackColor = false;
            this.buttonASubmit.Click += new System.EventHandler(this.buttonASubmit_Click);
            // 
            // labelAConfirmPass
            // 
            this.labelAConfirmPass.AutoSize = true;
            this.labelAConfirmPass.BackColor = System.Drawing.Color.Transparent;
            this.labelAConfirmPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAConfirmPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelAConfirmPass.Location = new System.Drawing.Point(15, 229);
            this.labelAConfirmPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAConfirmPass.Name = "labelAConfirmPass";
            this.labelAConfirmPass.Size = new System.Drawing.Size(111, 16);
            this.labelAConfirmPass.TabIndex = 55;
            this.labelAConfirmPass.Text = "Confirm Password";
            // 
            // labelANewPass
            // 
            this.labelANewPass.AutoSize = true;
            this.labelANewPass.BackColor = System.Drawing.Color.Transparent;
            this.labelANewPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelANewPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelANewPass.Location = new System.Drawing.Point(15, 188);
            this.labelANewPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelANewPass.Name = "labelANewPass";
            this.labelANewPass.Size = new System.Drawing.Size(93, 16);
            this.labelANewPass.TabIndex = 54;
            this.labelANewPass.Text = "New Password";
            // 
            // labelACurrentPass
            // 
            this.labelACurrentPass.AutoSize = true;
            this.labelACurrentPass.BackColor = System.Drawing.Color.Transparent;
            this.labelACurrentPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelACurrentPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelACurrentPass.Location = new System.Drawing.Point(15, 148);
            this.labelACurrentPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelACurrentPass.Name = "labelACurrentPass";
            this.labelACurrentPass.Size = new System.Drawing.Size(108, 16);
            this.labelACurrentPass.TabIndex = 53;
            this.labelACurrentPass.Text = "Current Password";
            // 
            // labelAdminCngPass
            // 
            this.labelAdminCngPass.AutoSize = true;
            this.labelAdminCngPass.BackColor = System.Drawing.Color.Transparent;
            this.labelAdminCngPass.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdminCngPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAdminCngPass.Location = new System.Drawing.Point(126, 58);
            this.labelAdminCngPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAdminCngPass.Name = "labelAdminCngPass";
            this.labelAdminCngPass.Size = new System.Drawing.Size(227, 30);
            this.labelAdminCngPass.TabIndex = 52;
            this.labelAdminCngPass.Text = "Change Password";
            // 
            // pictureAdmin
            // 
            this.pictureAdmin.Image = ((System.Drawing.Image)(resources.GetObject("pictureAdmin.Image")));
            this.pictureAdmin.Location = new System.Drawing.Point(302, 124);
            this.pictureAdmin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureAdmin.Name = "pictureAdmin";
            this.pictureAdmin.Size = new System.Drawing.Size(151, 158);
            this.pictureAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureAdmin.TabIndex = 51;
            this.pictureAdmin.TabStop = false;
            // 
            // labelAdminText
            // 
            this.labelAdminText.AutoSize = true;
            this.labelAdminText.BackColor = System.Drawing.Color.Transparent;
            this.labelAdminText.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdminText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAdminText.Location = new System.Drawing.Point(338, 292);
            this.labelAdminText.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAdminText.Name = "labelAdminText";
            this.labelAdminText.Size = new System.Drawing.Size(83, 25);
            this.labelAdminText.TabIndex = 50;
            this.labelAdminText.Text = "Admin";
            // 
            // lblPassMatch
            // 
            this.lblPassMatch.AutoSize = true;
            this.lblPassMatch.ForeColor = System.Drawing.Color.Crimson;
            this.lblPassMatch.Location = new System.Drawing.Point(138, 250);
            this.lblPassMatch.Name = "lblPassMatch";
            this.lblPassMatch.Size = new System.Drawing.Size(134, 13);
            this.lblPassMatch.TabIndex = 60;
            this.lblPassMatch.Text = "***Password doesn\'t match";
            this.lblPassMatch.Visible = false;
            // 
            // AdminSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblPassMatch);
            this.Controls.Add(this.txtAConfirmPass);
            this.Controls.Add(this.txtANewPass);
            this.Controls.Add(this.txtACurrentPass);
            this.Controls.Add(this.buttonASubmit);
            this.Controls.Add(this.labelAConfirmPass);
            this.Controls.Add(this.labelANewPass);
            this.Controls.Add(this.labelACurrentPass);
            this.Controls.Add(this.labelAdminCngPass);
            this.Controls.Add(this.pictureAdmin);
            this.Controls.Add(this.labelAdminText);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AdminSettings";
            this.Size = new System.Drawing.Size(470, 545);
            ((System.ComponentModel.ISupportInitialize)(this.pictureAdmin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAConfirmPass;
        private System.Windows.Forms.TextBox txtANewPass;
        private System.Windows.Forms.TextBox txtACurrentPass;
        private System.Windows.Forms.Button buttonASubmit;
        private System.Windows.Forms.Label labelAConfirmPass;
        private System.Windows.Forms.Label labelANewPass;
        private System.Windows.Forms.Label labelACurrentPass;
        private System.Windows.Forms.Label labelAdminCngPass;
        private System.Windows.Forms.PictureBox pictureAdmin;
        private System.Windows.Forms.Label labelAdminText;
        private System.Windows.Forms.Label lblPassMatch;
    }
}
