namespace E_Toll_Management_System
{
    partial class TollList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridAdminTollList = new System.Windows.Forms.DataGridView();
            this.buttonAdminSearchToll = new System.Windows.Forms.Button();
            this.txtAdminTollSearch = new System.Windows.Forms.TextBox();
            this.labelAdminTollList = new System.Windows.Forms.Label();
            this.dgvTollID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdminTollList)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridAdminTollList
            // 
            this.dataGridAdminTollList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridAdminTollList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridAdminTollList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridAdminTollList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAdminTollList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTollID,
            this.dgvPN,
            this.dgvTF,
            this.dgvVT});
            this.dataGridAdminTollList.Location = new System.Drawing.Point(30, 110);
            this.dataGridAdminTollList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridAdminTollList.Name = "dataGridAdminTollList";
            this.dataGridAdminTollList.RowHeadersWidth = 51;
            this.dataGridAdminTollList.RowTemplate.Height = 24;
            this.dataGridAdminTollList.Size = new System.Drawing.Size(408, 382);
            this.dataGridAdminTollList.TabIndex = 26;
            // 
            // buttonAdminSearchToll
            // 
            this.buttonAdminSearchToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonAdminSearchToll.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAdminSearchToll.Location = new System.Drawing.Point(347, 75);
            this.buttonAdminSearchToll.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonAdminSearchToll.Name = "buttonAdminSearchToll";
            this.buttonAdminSearchToll.Size = new System.Drawing.Size(61, 28);
            this.buttonAdminSearchToll.TabIndex = 25;
            this.buttonAdminSearchToll.Text = "Search";
            this.buttonAdminSearchToll.UseVisualStyleBackColor = false;
            this.buttonAdminSearchToll.Click += new System.EventHandler(this.buttonAdminSearchToll_Click);
            // 
            // txtAdminTollSearch
            // 
            this.txtAdminTollSearch.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdminTollSearch.Location = new System.Drawing.Point(61, 79);
            this.txtAdminTollSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAdminTollSearch.Name = "txtAdminTollSearch";
            this.txtAdminTollSearch.Size = new System.Drawing.Size(282, 20);
            this.txtAdminTollSearch.TabIndex = 24;
            // 
            // labelAdminTollList
            // 
            this.labelAdminTollList.AutoSize = true;
            this.labelAdminTollList.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAdminTollList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAdminTollList.Location = new System.Drawing.Point(184, 46);
            this.labelAdminTollList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAdminTollList.Name = "labelAdminTollList";
            this.labelAdminTollList.Size = new System.Drawing.Size(67, 22);
            this.labelAdminTollList.TabIndex = 23;
            this.labelAdminTollList.Text = "Toll List";
            // 
            // dgvTollID
            // 
            this.dgvTollID.HeaderText = "Toll ID";
            this.dgvTollID.Name = "dgvTollID";
            // 
            // dgvPN
            // 
            this.dgvPN.HeaderText = "Place Name";
            this.dgvPN.MinimumWidth = 6;
            this.dgvPN.Name = "dgvPN";
            // 
            // dgvTF
            // 
            this.dgvTF.HeaderText = "Toll Fee";
            this.dgvTF.MinimumWidth = 6;
            this.dgvTF.Name = "dgvTF";
            // 
            // dgvVT
            // 
            this.dgvVT.HeaderText = "Vehicle Type";
            this.dgvVT.MinimumWidth = 6;
            this.dgvVT.Name = "dgvVT";
            // 
            // TollList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridAdminTollList);
            this.Controls.Add(this.buttonAdminSearchToll);
            this.Controls.Add(this.txtAdminTollSearch);
            this.Controls.Add(this.labelAdminTollList);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TollList";
            this.Size = new System.Drawing.Size(470, 545);
            this.Load += new System.EventHandler(this.TollList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAdminTollList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridAdminTollList;
        private System.Windows.Forms.Button buttonAdminSearchToll;
        private System.Windows.Forms.TextBox txtAdminTollSearch;
        private System.Windows.Forms.Label labelAdminTollList;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTollID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPN;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTF;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvVT;
    }
}
