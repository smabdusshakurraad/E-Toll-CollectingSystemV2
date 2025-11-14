namespace E_Toll_Management_System
{
    partial class Toll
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridTransaction = new System.Windows.Forms.DataGridView();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTSearch = new System.Windows.Forms.Button();
            this.txtTransactionSearch = new System.Windows.Forms.TextBox();
            this.labelTransaction = new System.Windows.Forms.Label();
            this.buttonTollSearch = new System.Windows.Forms.Button();
            this.txtTollSearch = new System.Windows.Forms.TextBox();
            this.dataGridTollList = new System.Windows.Forms.DataGridView();
            this.labelTollList = new System.Windows.Forms.Label();
            this.buttonPay = new System.Windows.Forms.Button();
            this.txtTollVNumber = new System.Windows.Forms.TextBox();
            this.labelTollVNumber = new System.Windows.Forms.Label();
            this.txtPlace = new System.Windows.Forms.TextBox();
            this.labelPlaceName = new System.Windows.Forms.Label();
            this.labelTollPayment = new System.Windows.Forms.Label();
            this.dgvTID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTransaction)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTollList)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridTransaction
            // 
            this.dataGridTransaction.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridTransaction.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Century Gothic", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridTransaction.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridTransaction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTransaction.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11});
            this.dataGridTransaction.Location = new System.Drawing.Point(17, 287);
            this.dataGridTransaction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridTransaction.Name = "dataGridTransaction";
            this.dataGridTransaction.RowHeadersWidth = 51;
            this.dataGridTransaction.RowTemplate.Height = 24;
            this.dataGridTransaction.Size = new System.Drawing.Size(478, 171);
            this.dataGridTransaction.TabIndex = 33;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Place Name";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Vehicle Number";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            // 
            // Column10
            // 
            this.Column10.HeaderText = "Price";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            // 
            // Column11
            // 
            this.Column11.HeaderText = "Date";
            this.Column11.MinimumWidth = 6;
            this.Column11.Name = "Column11";
            // 
            // btnTSearch
            // 
            this.btnTSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnTSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTSearch.Location = new System.Drawing.Point(170, 252);
            this.btnTSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTSearch.Name = "btnTSearch";
            this.btnTSearch.Size = new System.Drawing.Size(82, 30);
            this.btnTSearch.TabIndex = 32;
            this.btnTSearch.Text = "Search";
            this.btnTSearch.UseVisualStyleBackColor = false;
            this.btnTSearch.Click += new System.EventHandler(this.btnTSearch_Click);
            // 
            // txtTransactionSearch
            // 
            this.txtTransactionSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransactionSearch.Location = new System.Drawing.Point(17, 257);
            this.txtTransactionSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTransactionSearch.Name = "txtTransactionSearch";
            this.txtTransactionSearch.Size = new System.Drawing.Size(143, 22);
            this.txtTransactionSearch.TabIndex = 31;
            // 
            // labelTransaction
            // 
            this.labelTransaction.AutoSize = true;
            this.labelTransaction.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTransaction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelTransaction.Location = new System.Drawing.Point(15, 232);
            this.labelTransaction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTransaction.Name = "labelTransaction";
            this.labelTransaction.Size = new System.Drawing.Size(101, 21);
            this.labelTransaction.TabIndex = 30;
            this.labelTransaction.Text = "Transaction";
            // 
            // buttonTollSearch
            // 
            this.buttonTollSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonTollSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTollSearch.Location = new System.Drawing.Point(412, 34);
            this.buttonTollSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonTollSearch.Name = "buttonTollSearch";
            this.buttonTollSearch.Size = new System.Drawing.Size(82, 30);
            this.buttonTollSearch.TabIndex = 29;
            this.buttonTollSearch.Text = "Search";
            this.buttonTollSearch.UseVisualStyleBackColor = false;
            this.buttonTollSearch.Click += new System.EventHandler(this.buttonTollSearch_Click);
            // 
            // txtTollSearch
            // 
            this.txtTollSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTollSearch.Location = new System.Drawing.Point(211, 38);
            this.txtTollSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTollSearch.Name = "txtTollSearch";
            this.txtTollSearch.Size = new System.Drawing.Size(198, 22);
            this.txtTollSearch.TabIndex = 28;
            // 
            // dataGridTollList
            // 
            this.dataGridTollList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridTollList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Century Gothic", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridTollList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridTollList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTollList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTID,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridTollList.Location = new System.Drawing.Point(211, 72);
            this.dataGridTollList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridTollList.Name = "dataGridTollList";
            this.dataGridTollList.RowHeadersWidth = 51;
            this.dataGridTollList.RowTemplate.Height = 24;
            this.dataGridTollList.Size = new System.Drawing.Size(284, 163);
            this.dataGridTollList.TabIndex = 27;
            // 
            // labelTollList
            // 
            this.labelTollList.AutoSize = true;
            this.labelTollList.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTollList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelTollList.Location = new System.Drawing.Point(208, 12);
            this.labelTollList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTollList.Name = "labelTollList";
            this.labelTollList.Size = new System.Drawing.Size(61, 21);
            this.labelTollList.TabIndex = 26;
            this.labelTollList.Text = "Toll List";
            // 
            // buttonPay
            // 
            this.buttonPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(247)))), ((int)(((byte)(165)))));
            this.buttonPay.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPay.Location = new System.Drawing.Point(77, 150);
            this.buttonPay.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonPay.Name = "buttonPay";
            this.buttonPay.Size = new System.Drawing.Size(82, 30);
            this.buttonPay.TabIndex = 25;
            this.buttonPay.Text = "Pay";
            this.buttonPay.UseVisualStyleBackColor = false;
            this.buttonPay.Click += new System.EventHandler(this.buttonPay_Click);
            // 
            // txtTollVNumber
            // 
            this.txtTollVNumber.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTollVNumber.Location = new System.Drawing.Point(18, 117);
            this.txtTollVNumber.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTollVNumber.Name = "txtTollVNumber";
            this.txtTollVNumber.Size = new System.Drawing.Size(143, 22);
            this.txtTollVNumber.TabIndex = 24;
            // 
            // labelTollVNumber
            // 
            this.labelTollVNumber.AutoSize = true;
            this.labelTollVNumber.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTollVNumber.ForeColor = System.Drawing.Color.Black;
            this.labelTollVNumber.Location = new System.Drawing.Point(15, 95);
            this.labelTollVNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTollVNumber.Name = "labelTollVNumber";
            this.labelTollVNumber.Size = new System.Drawing.Size(119, 17);
            this.labelTollVNumber.TabIndex = 23;
            this.labelTollVNumber.Text = "Vehicle Number";
            // 
            // txtPlace
            // 
            this.txtPlace.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlace.Location = new System.Drawing.Point(18, 69);
            this.txtPlace.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPlace.Name = "txtPlace";
            this.txtPlace.Size = new System.Drawing.Size(143, 22);
            this.txtPlace.TabIndex = 22;
            // 
            // labelPlaceName
            // 
            this.labelPlaceName.AutoSize = true;
            this.labelPlaceName.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlaceName.ForeColor = System.Drawing.Color.Black;
            this.labelPlaceName.Location = new System.Drawing.Point(15, 47);
            this.labelPlaceName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPlaceName.Name = "labelPlaceName";
            this.labelPlaceName.Size = new System.Drawing.Size(93, 17);
            this.labelPlaceName.TabIndex = 20;
            this.labelPlaceName.Text = "Place Name";
            // 
            // labelTollPayment
            // 
            this.labelTollPayment.AutoSize = true;
            this.labelTollPayment.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTollPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelTollPayment.Location = new System.Drawing.Point(14, 13);
            this.labelTollPayment.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTollPayment.Name = "labelTollPayment";
            this.labelTollPayment.Size = new System.Drawing.Size(108, 21);
            this.labelTollPayment.TabIndex = 21;
            this.labelTollPayment.Text = "Toll Payment";
            // 
            // dgvTID
            // 
            this.dgvTID.HeaderText = "Toll ID";
            this.dgvTID.Name = "dgvTID";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Place Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Toll Fee";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Vehicle Type";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Toll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridTransaction);
            this.Controls.Add(this.btnTSearch);
            this.Controls.Add(this.txtTransactionSearch);
            this.Controls.Add(this.labelTransaction);
            this.Controls.Add(this.buttonTollSearch);
            this.Controls.Add(this.txtTollSearch);
            this.Controls.Add(this.dataGridTollList);
            this.Controls.Add(this.labelTollList);
            this.Controls.Add(this.buttonPay);
            this.Controls.Add(this.txtTollVNumber);
            this.Controls.Add(this.labelTollVNumber);
            this.Controls.Add(this.txtPlace);
            this.Controls.Add(this.labelPlaceName);
            this.Controls.Add(this.labelTollPayment);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Toll";
            this.Size = new System.Drawing.Size(517, 469);
            this.Load += new System.EventHandler(this.Toll_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTransaction)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTollList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridTransaction;
        private System.Windows.Forms.Button btnTSearch;
        private System.Windows.Forms.TextBox txtTransactionSearch;
        private System.Windows.Forms.Label labelTransaction;
        private System.Windows.Forms.Button buttonTollSearch;
        private System.Windows.Forms.TextBox txtTollSearch;
        private System.Windows.Forms.DataGridView dataGridTollList;
        private System.Windows.Forms.Label labelTollList;
        private System.Windows.Forms.Button buttonPay;
        private System.Windows.Forms.TextBox txtTollVNumber;
        private System.Windows.Forms.Label labelTollVNumber;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.Label labelPlaceName;
        private System.Windows.Forms.Label labelTollPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    }
}
