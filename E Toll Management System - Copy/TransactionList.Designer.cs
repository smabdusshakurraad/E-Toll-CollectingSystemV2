namespace E_Toll_Management_System
{
    partial class TransactionList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridTransaction = new System.Windows.Forms.DataGridView();
            this.dgvTID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonSearchTransaction = new System.Windows.Forms.Button();
            this.labelTransactionList = new System.Windows.Forms.Label();
            this.txtTransaction = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTransaction)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridTransaction
            // 
            this.dataGridTransaction.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridTransaction.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridTransaction.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridTransaction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTransaction.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTID,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dataGridTransaction.Location = new System.Drawing.Point(16, 116);
            this.dataGridTransaction.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridTransaction.Name = "dataGridTransaction";
            this.dataGridTransaction.RowHeadersWidth = 51;
            this.dataGridTransaction.RowTemplate.Height = 24;
            this.dataGridTransaction.Size = new System.Drawing.Size(435, 361);
            this.dataGridTransaction.TabIndex = 6;
            // 
            // dgvTID
            // 
            this.dgvTID.HeaderText = "TID";
            this.dgvTID.Name = "dgvTID";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "User Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Place Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Vehicle Number";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Fee";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Date";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            // 
            // buttonSearchTransaction
            // 
            this.buttonSearchTransaction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonSearchTransaction.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearchTransaction.Location = new System.Drawing.Point(331, 64);
            this.buttonSearchTransaction.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSearchTransaction.Name = "buttonSearchTransaction";
            this.buttonSearchTransaction.Size = new System.Drawing.Size(73, 29);
            this.buttonSearchTransaction.TabIndex = 5;
            this.buttonSearchTransaction.Text = "Search";
            this.buttonSearchTransaction.UseVisualStyleBackColor = false;
            this.buttonSearchTransaction.Click += new System.EventHandler(this.buttonSearchTransaction_Click);
            // 
            // labelTransactionList
            // 
            this.labelTransactionList.AutoSize = true;
            this.labelTransactionList.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTransactionList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelTransactionList.Location = new System.Drawing.Point(138, 17);
            this.labelTransactionList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTransactionList.Name = "labelTransactionList";
            this.labelTransactionList.Size = new System.Drawing.Size(191, 30);
            this.labelTransactionList.TabIndex = 4;
            this.labelTransactionList.Text = "Transaction List";
            // 
            // txtTransaction
            // 
            this.txtTransaction.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransaction.Location = new System.Drawing.Point(100, 69);
            this.txtTransaction.Margin = new System.Windows.Forms.Padding(2);
            this.txtTransaction.Name = "txtTransaction";
            this.txtTransaction.Size = new System.Drawing.Size(222, 22);
            this.txtTransaction.TabIndex = 7;
            // 
            // TransactionList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtTransaction);
            this.Controls.Add(this.dataGridTransaction);
            this.Controls.Add(this.buttonSearchTransaction);
            this.Controls.Add(this.labelTransactionList);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "TransactionList";
            this.Size = new System.Drawing.Size(470, 545);
            this.Load += new System.EventHandler(this.TransactionList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTransaction)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridTransaction;
        private System.Windows.Forms.Button buttonSearchTransaction;
        private System.Windows.Forms.Label labelTransactionList;
        private System.Windows.Forms.TextBox txtTransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}
