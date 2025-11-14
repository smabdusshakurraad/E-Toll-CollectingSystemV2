namespace E_Toll_Management_System
{
    partial class ManagementSettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManagementSettings));
            this.buttonMSubmit = new System.Windows.Forms.Button();
            this.labelMConfirmPass = new System.Windows.Forms.Label();
            this.labelMNewPass = new System.Windows.Forms.Label();
            this.labelMCurrentPass = new System.Windows.Forms.Label();
            this.labelCngPass = new System.Windows.Forms.Label();
            this.pictureManagement = new System.Windows.Forms.PictureBox();
            this.labelManagementText = new System.Windows.Forms.Label();
            this.txtMCurrentPass = new System.Windows.Forms.TextBox();
            this.txtMNewPass = new System.Windows.Forms.TextBox();
            this.txtMConfirmPass = new System.Windows.Forms.TextBox();
            this.lblPassMatch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureManagement)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonMSubmit
            // 
            this.buttonMSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(247)))), ((int)(((byte)(165)))));
            this.buttonMSubmit.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMSubmit.Location = new System.Drawing.Point(196, 239);
            this.buttonMSubmit.Margin = new System.Windows.Forms.Padding(2);
            this.buttonMSubmit.Name = "buttonMSubmit";
            this.buttonMSubmit.Size = new System.Drawing.Size(92, 41);
            this.buttonMSubmit.TabIndex = 46;
            this.buttonMSubmit.Text = "Submit";
            this.buttonMSubmit.UseVisualStyleBackColor = false;
            this.buttonMSubmit.Click += new System.EventHandler(this.buttonMSubmit_Click);
            // 
            // labelMConfirmPass
            // 
            this.labelMConfirmPass.AutoSize = true;
            this.labelMConfirmPass.BackColor = System.Drawing.Color.Transparent;
            this.labelMConfirmPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMConfirmPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelMConfirmPass.Location = new System.Drawing.Point(21, 202);
            this.labelMConfirmPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMConfirmPass.Name = "labelMConfirmPass";
            this.labelMConfirmPass.Size = new System.Drawing.Size(111, 16);
            this.labelMConfirmPass.TabIndex = 45;
            this.labelMConfirmPass.Text = "Confirm Password";
            // 
            // labelMNewPass
            // 
            this.labelMNewPass.AutoSize = true;
            this.labelMNewPass.BackColor = System.Drawing.Color.Transparent;
            this.labelMNewPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMNewPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelMNewPass.Location = new System.Drawing.Point(21, 161);
            this.labelMNewPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMNewPass.Name = "labelMNewPass";
            this.labelMNewPass.Size = new System.Drawing.Size(93, 16);
            this.labelMNewPass.TabIndex = 44;
            this.labelMNewPass.Text = "New Password";
            // 
            // labelMCurrentPass
            // 
            this.labelMCurrentPass.AutoSize = true;
            this.labelMCurrentPass.BackColor = System.Drawing.Color.Transparent;
            this.labelMCurrentPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMCurrentPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelMCurrentPass.Location = new System.Drawing.Point(21, 120);
            this.labelMCurrentPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMCurrentPass.Name = "labelMCurrentPass";
            this.labelMCurrentPass.Size = new System.Drawing.Size(108, 16);
            this.labelMCurrentPass.TabIndex = 43;
            this.labelMCurrentPass.Text = "Current Password";
            // 
            // labelCngPass
            // 
            this.labelCngPass.AutoSize = true;
            this.labelCngPass.BackColor = System.Drawing.Color.Transparent;
            this.labelCngPass.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCngPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelCngPass.Location = new System.Drawing.Point(144, 36);
            this.labelCngPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCngPass.Name = "labelCngPass";
            this.labelCngPass.Size = new System.Drawing.Size(177, 22);
            this.labelCngPass.TabIndex = 42;
            this.labelCngPass.Text = "Change Password";
            // 
            // pictureManagement
            // 
            this.pictureManagement.Image = ((System.Drawing.Image)(resources.GetObject("pictureManagement.Image")));
            this.pictureManagement.Location = new System.Drawing.Point(308, 96);
            this.pictureManagement.Margin = new System.Windows.Forms.Padding(2);
            this.pictureManagement.Name = "pictureManagement";
            this.pictureManagement.Size = new System.Drawing.Size(151, 158);
            this.pictureManagement.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureManagement.TabIndex = 41;
            this.pictureManagement.TabStop = false;
            // 
            // labelManagementText
            // 
            this.labelManagementText.AutoSize = true;
            this.labelManagementText.BackColor = System.Drawing.Color.Transparent;
            this.labelManagementText.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelManagementText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelManagementText.Location = new System.Drawing.Point(307, 264);
            this.labelManagementText.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelManagementText.Name = "labelManagementText";
            this.labelManagementText.Size = new System.Drawing.Size(164, 25);
            this.labelManagementText.TabIndex = 40;
            this.labelManagementText.Text = "Management";
            // 
            // txtMCurrentPass
            // 
            this.txtMCurrentPass.Location = new System.Drawing.Point(137, 119);
            this.txtMCurrentPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtMCurrentPass.Name = "txtMCurrentPass";
            this.txtMCurrentPass.PasswordChar = '*';
            this.txtMCurrentPass.Size = new System.Drawing.Size(150, 20);
            this.txtMCurrentPass.TabIndex = 47;
            // 
            // txtMNewPass
            // 
            this.txtMNewPass.Location = new System.Drawing.Point(137, 160);
            this.txtMNewPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtMNewPass.Name = "txtMNewPass";
            this.txtMNewPass.PasswordChar = '*';
            this.txtMNewPass.Size = new System.Drawing.Size(150, 20);
            this.txtMNewPass.TabIndex = 48;
            this.txtMNewPass.TextChanged += new System.EventHandler(this.txtMNewPass_TextChanged);
            // 
            // txtMConfirmPass
            // 
            this.txtMConfirmPass.Location = new System.Drawing.Point(138, 201);
            this.txtMConfirmPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtMConfirmPass.Name = "txtMConfirmPass";
            this.txtMConfirmPass.PasswordChar = '*';
            this.txtMConfirmPass.Size = new System.Drawing.Size(150, 20);
            this.txtMConfirmPass.TabIndex = 49;
            this.txtMConfirmPass.TextChanged += new System.EventHandler(this.txtConfirmPass_TextChanged);
            // 
            // lblPassMatch
            // 
            this.lblPassMatch.AutoSize = true;
            this.lblPassMatch.ForeColor = System.Drawing.Color.Crimson;
            this.lblPassMatch.Location = new System.Drawing.Point(145, 223);
            this.lblPassMatch.Name = "lblPassMatch";
            this.lblPassMatch.Size = new System.Drawing.Size(134, 13);
            this.lblPassMatch.TabIndex = 50;
            this.lblPassMatch.Text = "***Password doesn\'t match";
            this.lblPassMatch.Visible = false;
            // 
            // ManagementSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblPassMatch);
            this.Controls.Add(this.txtMConfirmPass);
            this.Controls.Add(this.txtMNewPass);
            this.Controls.Add(this.txtMCurrentPass);
            this.Controls.Add(this.buttonMSubmit);
            this.Controls.Add(this.labelMConfirmPass);
            this.Controls.Add(this.labelMNewPass);
            this.Controls.Add(this.labelMCurrentPass);
            this.Controls.Add(this.labelCngPass);
            this.Controls.Add(this.pictureManagement);
            this.Controls.Add(this.labelManagementText);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ManagementSettings";
            this.Size = new System.Drawing.Size(470, 545);
            ((System.ComponentModel.ISupportInitialize)(this.pictureManagement)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonMSubmit;
        private System.Windows.Forms.Label labelMConfirmPass;
        private System.Windows.Forms.Label labelMNewPass;
        private System.Windows.Forms.Label labelMCurrentPass;
        private System.Windows.Forms.Label labelCngPass;
        private System.Windows.Forms.PictureBox pictureManagement;
        private System.Windows.Forms.Label labelManagementText;
        private System.Windows.Forms.TextBox txtMCurrentPass;
        private System.Windows.Forms.TextBox txtMNewPass;
        private System.Windows.Forms.TextBox txtMConfirmPass;
        private System.Windows.Forms.Label lblPassMatch;
    }
}
