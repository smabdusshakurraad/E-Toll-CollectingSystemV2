namespace E_Toll_Management_System
{
    partial class UserList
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
            this.labelUserList = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.buttonSearchUser = new System.Windows.Forms.Button();
            this.dataGridUserList = new System.Windows.Forms.DataGridView();
            this.dgvUID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvFN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridUserList)).BeginInit();
            this.SuspendLayout();
            // 
            // labelUserList
            // 
            this.labelUserList.AutoSize = true;
            this.labelUserList.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUserList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelUserList.Location = new System.Drawing.Point(176, 20);
            this.labelUserList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelUserList.Name = "labelUserList";
            this.labelUserList.Size = new System.Drawing.Size(104, 30);
            this.labelUserList.TabIndex = 0;
            this.labelUserList.Text = "User List";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(83, 73);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 20);
            this.txtSearch.TabIndex = 1;
            // 
            // buttonSearchUser
            // 
            this.buttonSearchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonSearchUser.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearchUser.Location = new System.Drawing.Point(336, 67);
            this.buttonSearchUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonSearchUser.Name = "buttonSearchUser";
            this.buttonSearchUser.Size = new System.Drawing.Size(73, 29);
            this.buttonSearchUser.TabIndex = 2;
            this.buttonSearchUser.Text = "Search";
            this.buttonSearchUser.UseVisualStyleBackColor = false;
            this.buttonSearchUser.Click += new System.EventHandler(this.buttonSearchUser_Click);
            // 
            // dataGridUserList
            // 
            this.dataGridUserList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridUserList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridUserList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridUserList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridUserList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvUID,
            this.dgvFN,
            this.dgvDOB,
            this.dgvGender,
            this.dgvPN,
            this.dgvUName,
            this.dgvPass});
            this.dataGridUserList.Location = new System.Drawing.Point(15, 119);
            this.dataGridUserList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridUserList.Name = "dataGridUserList";
            this.dataGridUserList.RowHeadersWidth = 51;
            this.dataGridUserList.RowTemplate.Height = 24;
            this.dataGridUserList.Size = new System.Drawing.Size(439, 311);
            this.dataGridUserList.TabIndex = 3;
            // 
            // dgvUID
            // 
            this.dgvUID.HeaderText = "User ID";
            this.dgvUID.Name = "dgvUID";
            // 
            // dgvFN
            // 
            this.dgvFN.HeaderText = "Full Name";
            this.dgvFN.MinimumWidth = 6;
            this.dgvFN.Name = "dgvFN";
            // 
            // dgvDOB
            // 
            this.dgvDOB.HeaderText = "DOB";
            this.dgvDOB.Name = "dgvDOB";
            // 
            // dgvGender
            // 
            this.dgvGender.HeaderText = "Gender";
            this.dgvGender.Name = "dgvGender";
            // 
            // dgvPN
            // 
            this.dgvPN.HeaderText = "Phone Number";
            this.dgvPN.MinimumWidth = 6;
            this.dgvPN.Name = "dgvPN";
            // 
            // dgvUName
            // 
            this.dgvUName.HeaderText = "User Name";
            this.dgvUName.MinimumWidth = 6;
            this.dgvUName.Name = "dgvUName";
            // 
            // dgvPass
            // 
            this.dgvPass.HeaderText = "Pass";
            this.dgvPass.Name = "dgvPass";
            // 
            // UserList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridUserList);
            this.Controls.Add(this.buttonSearchUser);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.labelUserList);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "UserList";
            this.Size = new System.Drawing.Size(470, 545);
            this.Load += new System.EventHandler(this.UserList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridUserList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelUserList;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button buttonSearchUser;
        private System.Windows.Forms.DataGridView dataGridUserList;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvFN;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvGender;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPN;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPass;
    }
}
