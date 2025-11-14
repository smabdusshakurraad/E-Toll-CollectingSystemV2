namespace E_Toll_Management_System
{
    partial class UserListAdmin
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridAdminUserList = new System.Windows.Forms.DataGridView();
            this.buttonAdminSearchUser = new System.Windows.Forms.Button();
            this.txtAdminUserSearch = new System.Windows.Forms.TextBox();
            this.labelAdminUserList = new System.Windows.Forms.Label();
            this.dgvUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdminUserList)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridAdminUserList
            // 
            this.dataGridAdminUserList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridAdminUserList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAdminUserList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridAdminUserList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAdminUserList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvUID,
            this.Column2,
            this.dgvDOB,
            this.dgvGender,
            this.dgvPN,
            this.Column1,
            this.dgvPass});
            this.dataGridAdminUserList.Location = new System.Drawing.Point(11, 112);
            this.dataGridAdminUserList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridAdminUserList.Name = "dataGridAdminUserList";
            this.dataGridAdminUserList.RowHeadersWidth = 51;
            this.dataGridAdminUserList.RowTemplate.Height = 24;
            this.dataGridAdminUserList.Size = new System.Drawing.Size(441, 311);
            this.dataGridAdminUserList.TabIndex = 7;
            // 
            // buttonAdminSearchUser
            // 
            this.buttonAdminSearchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonAdminSearchUser.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAdminSearchUser.Location = new System.Drawing.Point(331, 67);
            this.buttonAdminSearchUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonAdminSearchUser.Name = "buttonAdminSearchUser";
            this.buttonAdminSearchUser.Size = new System.Drawing.Size(73, 29);
            this.buttonAdminSearchUser.TabIndex = 6;
            this.buttonAdminSearchUser.Text = "Search";
            this.buttonAdminSearchUser.UseVisualStyleBackColor = false;
            this.buttonAdminSearchUser.Click += new System.EventHandler(this.buttonAdminSearchUser_Click);
            // 
            // txtAdminUserSearch
            // 
            this.txtAdminUserSearch.Location = new System.Drawing.Point(78, 73);
            this.txtAdminUserSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAdminUserSearch.Name = "txtAdminUserSearch";
            this.txtAdminUserSearch.Size = new System.Drawing.Size(240, 20);
            this.txtAdminUserSearch.TabIndex = 5;
            // 
            // labelAdminUserList
            // 
            this.labelAdminUserList.AutoSize = true;
            this.labelAdminUserList.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdminUserList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAdminUserList.Location = new System.Drawing.Point(170, 20);
            this.labelAdminUserList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAdminUserList.Name = "labelAdminUserList";
            this.labelAdminUserList.Size = new System.Drawing.Size(104, 30);
            this.labelAdminUserList.TabIndex = 4;
            this.labelAdminUserList.Text = "User List";
            // 
            // dgvUID
            // 
            this.dgvUID.FillWeight = 53.2995F;
            this.dgvUID.HeaderText = "User ID";
            this.dgvUID.Name = "dgvUID";
            // 
            // Column2
            // 
            this.Column2.FillWeight = 172.1754F;
            this.Column2.HeaderText = "Full Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // dgvDOB
            // 
            this.dgvDOB.FillWeight = 84.1994F;
            this.dgvDOB.HeaderText = "DOB";
            this.dgvDOB.Name = "dgvDOB";
            // 
            // dgvGender
            // 
            this.dgvGender.FillWeight = 73.65178F;
            this.dgvGender.HeaderText = "Gender";
            this.dgvGender.Name = "dgvGender";
            // 
            // dgvPN
            // 
            this.dgvPN.FillWeight = 127.5075F;
            this.dgvPN.HeaderText = "Phone Number";
            this.dgvPN.MinimumWidth = 6;
            this.dgvPN.Name = "dgvPN";
            // 
            // Column1
            // 
            this.Column1.FillWeight = 78.49094F;
            this.Column1.HeaderText = "User Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // dgvPass
            // 
            this.dgvPass.FillWeight = 110.6755F;
            this.dgvPass.HeaderText = "Password";
            this.dgvPass.Name = "dgvPass";
            // 
            // UserListAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridAdminUserList);
            this.Controls.Add(this.buttonAdminSearchUser);
            this.Controls.Add(this.txtAdminUserSearch);
            this.Controls.Add(this.labelAdminUserList);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "UserListAdmin";
            this.Size = new System.Drawing.Size(470, 545);
            this.Load += new System.EventHandler(this.UserListAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdminUserList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridAdminUserList;
        private System.Windows.Forms.Button buttonAdminSearchUser;
        private System.Windows.Forms.TextBox txtAdminUserSearch;
        private System.Windows.Forms.Label labelAdminUserList;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPN;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPass;
    }
}
