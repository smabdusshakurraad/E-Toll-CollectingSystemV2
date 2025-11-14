namespace E_Toll_Management_System
{
    partial class Vehicle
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.buttonDeleteVehicle = new System.Windows.Forms.Button();
            this.dataGridVehicleList = new System.Windows.Forms.DataGridView();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelVehicleList = new System.Windows.Forms.Label();
            this.buttonAddVehicle = new System.Windows.Forms.Button();
            this.comboVType = new System.Windows.Forms.ComboBox();
            this.comboVClass = new System.Windows.Forms.ComboBox();
            this.labelVehicleType = new System.Windows.Forms.Label();
            this.labelAddName = new System.Windows.Forms.Label();
            this.txtVehicleNumber = new System.Windows.Forms.TextBox();
            this.labelVehicleNumber = new System.Windows.Forms.Label();
            this.txtVehicleModel = new System.Windows.Forms.TextBox();
            this.labelVehicleModel = new System.Windows.Forms.Label();
            this.txtBrandName = new System.Windows.Forms.TextBox();
            this.labelBrandName = new System.Windows.Forms.Label();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridVehicleList)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonDeleteVehicle
            // 
            this.buttonDeleteVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.buttonDeleteVehicle.FlatAppearance.BorderSize = 0;
            this.buttonDeleteVehicle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDeleteVehicle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonDeleteVehicle.Location = new System.Drawing.Point(422, 249);
            this.buttonDeleteVehicle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonDeleteVehicle.Name = "buttonDeleteVehicle";
            this.buttonDeleteVehicle.Size = new System.Drawing.Size(80, 55);
            this.buttonDeleteVehicle.TabIndex = 32;
            this.buttonDeleteVehicle.Text = "Delete Vehicle";
            this.buttonDeleteVehicle.UseVisualStyleBackColor = false;
            this.buttonDeleteVehicle.Click += new System.EventHandler(this.buttonDeleteVehicle_Click);
            // 
            // dataGridVehicleList
            // 
            this.dataGridVehicleList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridVehicleList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridVehicleList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridVehicleList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridVehicleList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.dgvNum,
            this.Column4,
            this.Column5});
            this.dataGridVehicleList.Location = new System.Drawing.Point(16, 249);
            this.dataGridVehicleList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridVehicleList.Name = "dataGridVehicleList";
            this.dataGridVehicleList.RowHeadersWidth = 51;
            this.dataGridVehicleList.RowTemplate.Height = 24;
            this.dataGridVehicleList.Size = new System.Drawing.Size(397, 194);
            this.dataGridVehicleList.TabIndex = 31;
            this.dataGridVehicleList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridVehicleList_CellClick);
            // 
            // buttonSearch
            // 
            this.buttonSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonSearch.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearch.Location = new System.Drawing.Point(212, 210);
            this.buttonSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(67, 28);
            this.buttonSearch.TabIndex = 30;
            this.buttonSearch.Text = "Search";
            this.buttonSearch.UseVisualStyleBackColor = false;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(18, 214);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(188, 24);
            this.txtSearch.TabIndex = 29;
            // 
            // labelVehicleList
            // 
            this.labelVehicleList.AutoSize = true;
            this.labelVehicleList.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVehicleList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelVehicleList.Location = new System.Drawing.Point(15, 188);
            this.labelVehicleList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelVehicleList.Name = "labelVehicleList";
            this.labelVehicleList.Size = new System.Drawing.Size(94, 21);
            this.labelVehicleList.TabIndex = 28;
            this.labelVehicleList.Text = "Vehicle List";
            // 
            // buttonAddVehicle
            // 
            this.buttonAddVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(210)))), ((int)(((byte)(138)))));
            this.buttonAddVehicle.FlatAppearance.BorderSize = 0;
            this.buttonAddVehicle.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddVehicle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonAddVehicle.Location = new System.Drawing.Point(347, 58);
            this.buttonAddVehicle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonAddVehicle.Name = "buttonAddVehicle";
            this.buttonAddVehicle.Size = new System.Drawing.Size(108, 39);
            this.buttonAddVehicle.TabIndex = 27;
            this.buttonAddVehicle.Text = "Add Vehicle";
            this.buttonAddVehicle.UseVisualStyleBackColor = false;
            this.buttonAddVehicle.Click += new System.EventHandler(this.buttonAddVehicle_Click);
            // 
            // comboVType
            // 
            this.comboVType.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboVType.FormattingEnabled = true;
            this.comboVType.Items.AddRange(new object[] {
            "Bike",
            "Car",
            "Truck"});
            this.comboVType.Location = new System.Drawing.Point(233, 150);
            this.comboVType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboVType.Name = "comboVType";
            this.comboVType.Size = new System.Drawing.Size(92, 23);
            this.comboVType.TabIndex = 26;
            this.comboVType.Text = "Vehicle Type";
            // 
            // comboVClass
            // 
            this.comboVClass.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboVClass.FormattingEnabled = true;
            this.comboVClass.Items.AddRange(new object[] {
            "Economy",
            "Buisness",
            "Premium"});
            this.comboVClass.Location = new System.Drawing.Point(137, 150);
            this.comboVClass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboVClass.Name = "comboVClass";
            this.comboVClass.Size = new System.Drawing.Size(92, 23);
            this.comboVClass.TabIndex = 25;
            this.comboVClass.Text = "Vehicle Class";
            // 
            // labelVehicleType
            // 
            this.labelVehicleType.AutoSize = true;
            this.labelVehicleType.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVehicleType.Location = new System.Drawing.Point(15, 151);
            this.labelVehicleType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelVehicleType.Name = "labelVehicleType";
            this.labelVehicleType.Size = new System.Drawing.Size(96, 17);
            this.labelVehicleType.TabIndex = 24;
            this.labelVehicleType.Text = "Vehicle Type";
            // 
            // labelAddName
            // 
            this.labelAddName.AutoSize = true;
            this.labelAddName.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAddName.Location = new System.Drawing.Point(14, 30);
            this.labelAddName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAddName.Name = "labelAddName";
            this.labelAddName.Size = new System.Drawing.Size(146, 21);
            this.labelAddName.TabIndex = 23;
            this.labelAddName.Text = "Add Your Vehicle";
            // 
            // txtVehicleNumber
            // 
            this.txtVehicleNumber.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVehicleNumber.Location = new System.Drawing.Point(137, 116);
            this.txtVehicleNumber.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleNumber.Name = "txtVehicleNumber";
            this.txtVehicleNumber.Size = new System.Drawing.Size(188, 24);
            this.txtVehicleNumber.TabIndex = 22;
            // 
            // labelVehicleNumber
            // 
            this.labelVehicleNumber.AutoSize = true;
            this.labelVehicleNumber.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVehicleNumber.Location = new System.Drawing.Point(14, 118);
            this.labelVehicleNumber.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelVehicleNumber.Name = "labelVehicleNumber";
            this.labelVehicleNumber.Size = new System.Drawing.Size(119, 17);
            this.labelVehicleNumber.TabIndex = 21;
            this.labelVehicleNumber.Text = "Vehicle Number";
            // 
            // txtVehicleModel
            // 
            this.txtVehicleModel.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVehicleModel.Location = new System.Drawing.Point(137, 89);
            this.txtVehicleModel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleModel.Name = "txtVehicleModel";
            this.txtVehicleModel.Size = new System.Drawing.Size(188, 24);
            this.txtVehicleModel.TabIndex = 20;
            // 
            // labelVehicleModel
            // 
            this.labelVehicleModel.AutoSize = true;
            this.labelVehicleModel.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVehicleModel.Location = new System.Drawing.Point(14, 90);
            this.labelVehicleModel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelVehicleModel.Name = "labelVehicleModel";
            this.labelVehicleModel.Size = new System.Drawing.Size(109, 17);
            this.labelVehicleModel.TabIndex = 19;
            this.labelVehicleModel.Text = "Vehicle Model";
            // 
            // txtBrandName
            // 
            this.txtBrandName.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrandName.Location = new System.Drawing.Point(137, 58);
            this.txtBrandName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtBrandName.Name = "txtBrandName";
            this.txtBrandName.Size = new System.Drawing.Size(188, 24);
            this.txtBrandName.TabIndex = 18;
            // 
            // labelBrandName
            // 
            this.labelBrandName.AutoSize = true;
            this.labelBrandName.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBrandName.Location = new System.Drawing.Point(14, 60);
            this.labelBrandName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelBrandName.Name = "labelBrandName";
            this.labelBrandName.Size = new System.Drawing.Size(92, 17);
            this.labelBrandName.TabIndex = 17;
            this.labelBrandName.Text = "Brand Name";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Brand Name";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Model";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // dgvNum
            // 
            this.dgvNum.HeaderText = "Number";
            this.dgvNum.MinimumWidth = 6;
            this.dgvNum.Name = "dgvNum";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Class";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Type";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            // 
            // Vehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.buttonDeleteVehicle);
            this.Controls.Add(this.dataGridVehicleList);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.labelVehicleList);
            this.Controls.Add(this.buttonAddVehicle);
            this.Controls.Add(this.comboVType);
            this.Controls.Add(this.comboVClass);
            this.Controls.Add(this.labelVehicleType);
            this.Controls.Add(this.labelAddName);
            this.Controls.Add(this.txtVehicleNumber);
            this.Controls.Add(this.labelVehicleNumber);
            this.Controls.Add(this.txtVehicleModel);
            this.Controls.Add(this.labelVehicleModel);
            this.Controls.Add(this.txtBrandName);
            this.Controls.Add(this.labelBrandName);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Vehicle";
            this.Size = new System.Drawing.Size(517, 474);
            this.Load += new System.EventHandler(this.Vehicle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridVehicleList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonDeleteVehicle;
        private System.Windows.Forms.DataGridView dataGridVehicleList;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelVehicleList;
        private System.Windows.Forms.Button buttonAddVehicle;
        private System.Windows.Forms.ComboBox comboVType;
        private System.Windows.Forms.ComboBox comboVClass;
        private System.Windows.Forms.Label labelVehicleType;
        private System.Windows.Forms.Label labelAddName;
        private System.Windows.Forms.TextBox txtVehicleNumber;
        private System.Windows.Forms.Label labelVehicleNumber;
        private System.Windows.Forms.TextBox txtVehicleModel;
        private System.Windows.Forms.Label labelVehicleModel;
        private System.Windows.Forms.TextBox txtBrandName;
        private System.Windows.Forms.Label labelBrandName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}
