namespace E_Toll_Management_System
{
    partial class TollManagement1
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
            this.lblAddToll = new System.Windows.Forms.Label();
            this.lblPlaceToll = new System.Windows.Forms.Label();
            this.lblTollFee = new System.Windows.Forms.Label();
            this.txtPlaceName = new System.Windows.Forms.TextBox();
            this.txtTollFee = new System.Windows.Forms.TextBox();
            this.btnAddToll = new System.Windows.Forms.Button();
            this.btnManageToll = new System.Windows.Forms.Button();
            this.txtNewToll = new System.Windows.Forms.TextBox();
            this.txtNewPlace = new System.Windows.Forms.TextBox();
            this.lblNewToll = new System.Windows.Forms.Label();
            this.lblNewPlace = new System.Windows.Forms.Label();
            this.lblManageToll = new System.Windows.Forms.Label();
            this.lblCurrentName = new System.Windows.Forms.Label();
            this.cmbCurrentName = new System.Windows.Forms.ComboBox();
            this.lblDeleteToll = new System.Windows.Forms.Label();
            this.cmbDeletePlace = new System.Windows.Forms.ComboBox();
            this.btnDeleteToll = new System.Windows.Forms.Button();
            this.lblTollList = new System.Windows.Forms.Label();
            this.txtTollList = new System.Windows.Forms.TextBox();
            this.btnSubmitToll = new System.Windows.Forms.Button();
            this.dataGridTollList = new System.Windows.Forms.DataGridView();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.cmbVT = new System.Windows.Forms.ComboBox();
            this.cmbVT2 = new System.Windows.Forms.ComboBox();
            this.lblVehicleTypeManage = new System.Windows.Forms.Label();
            this.dgvTollID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTollList)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAddToll
            // 
            this.lblAddToll.AutoSize = true;
            this.lblAddToll.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddToll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.lblAddToll.Location = new System.Drawing.Point(7, 12);
            this.lblAddToll.Name = "lblAddToll";
            this.lblAddToll.Size = new System.Drawing.Size(73, 21);
            this.lblAddToll.TabIndex = 0;
            this.lblAddToll.Text = "Add Toll";
            // 
            // lblPlaceToll
            // 
            this.lblPlaceToll.AutoSize = true;
            this.lblPlaceToll.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPlaceToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlaceToll.Location = new System.Drawing.Point(8, 38);
            this.lblPlaceToll.Name = "lblPlaceToll";
            this.lblPlaceToll.Size = new System.Drawing.Size(87, 16);
            this.lblPlaceToll.TabIndex = 1;
            this.lblPlaceToll.Text = "Place Name";
            // 
            // lblTollFee
            // 
            this.lblTollFee.AutoSize = true;
            this.lblTollFee.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTollFee.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTollFee.Location = new System.Drawing.Point(8, 69);
            this.lblTollFee.Name = "lblTollFee";
            this.lblTollFee.Size = new System.Drawing.Size(56, 16);
            this.lblTollFee.TabIndex = 2;
            this.lblTollFee.Text = "Toll Fee";
            // 
            // txtPlaceName
            // 
            this.txtPlaceName.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaceName.Location = new System.Drawing.Point(107, 35);
            this.txtPlaceName.Name = "txtPlaceName";
            this.txtPlaceName.Size = new System.Drawing.Size(145, 23);
            this.txtPlaceName.TabIndex = 3;
            // 
            // txtTollFee
            // 
            this.txtTollFee.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTollFee.Location = new System.Drawing.Point(107, 66);
            this.txtTollFee.Name = "txtTollFee";
            this.txtTollFee.Size = new System.Drawing.Size(145, 23);
            this.txtTollFee.TabIndex = 4;
            // 
            // btnAddToll
            // 
            this.btnAddToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(210)))), ((int)(((byte)(138)))));
            this.btnAddToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToll.Location = new System.Drawing.Point(175, 133);
            this.btnAddToll.Name = "btnAddToll";
            this.btnAddToll.Size = new System.Drawing.Size(77, 27);
            this.btnAddToll.TabIndex = 5;
            this.btnAddToll.Text = "Submit";
            this.btnAddToll.UseVisualStyleBackColor = false;
            this.btnAddToll.Click += new System.EventHandler(this.buttonAddToll_Click);
            // 
            // btnManageToll
            // 
            this.btnManageToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(210)))), ((int)(((byte)(138)))));
            this.btnManageToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageToll.Location = new System.Drawing.Point(388, 246);
            this.btnManageToll.Name = "btnManageToll";
            this.btnManageToll.Size = new System.Drawing.Size(86, 35);
            this.btnManageToll.TabIndex = 11;
            this.btnManageToll.Text = "Submit";
            this.btnManageToll.UseVisualStyleBackColor = false;
            this.btnManageToll.Click += new System.EventHandler(this.buttonManageToll_Click);
            // 
            // txtNewToll
            // 
            this.txtNewToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewToll.Location = new System.Drawing.Point(356, 178);
            this.txtNewToll.Name = "txtNewToll";
            this.txtNewToll.Size = new System.Drawing.Size(117, 23);
            this.txtNewToll.TabIndex = 10;
            // 
            // txtNewPlace
            // 
            this.txtNewPlace.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPlace.Location = new System.Drawing.Point(130, 178);
            this.txtNewPlace.Name = "txtNewPlace";
            this.txtNewPlace.Size = new System.Drawing.Size(122, 23);
            this.txtNewPlace.TabIndex = 9;
            // 
            // lblNewToll
            // 
            this.lblNewToll.AutoSize = true;
            this.lblNewToll.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblNewToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewToll.Location = new System.Drawing.Point(262, 181);
            this.lblNewToll.Name = "lblNewToll";
            this.lblNewToll.Size = new System.Drawing.Size(88, 16);
            this.lblNewToll.TabIndex = 8;
            this.lblNewToll.Text = "New Toll Fee";
            // 
            // lblNewPlace
            // 
            this.lblNewPlace.AutoSize = true;
            this.lblNewPlace.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblNewPlace.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPlace.Location = new System.Drawing.Point(8, 181);
            this.lblNewPlace.Name = "lblNewPlace";
            this.lblNewPlace.Size = new System.Drawing.Size(119, 16);
            this.lblNewPlace.TabIndex = 7;
            this.lblNewPlace.Text = "New Place Name";
            // 
            // lblManageToll
            // 
            this.lblManageToll.AutoSize = true;
            this.lblManageToll.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageToll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.lblManageToll.Location = new System.Drawing.Point(7, 152);
            this.lblManageToll.Name = "lblManageToll";
            this.lblManageToll.Size = new System.Drawing.Size(106, 21);
            this.lblManageToll.TabIndex = 6;
            this.lblManageToll.Text = "Manage Toll";
            // 
            // lblCurrentName
            // 
            this.lblCurrentName.AutoSize = true;
            this.lblCurrentName.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblCurrentName.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentName.Location = new System.Drawing.Point(8, 214);
            this.lblCurrentName.Name = "lblCurrentName";
            this.lblCurrentName.Size = new System.Drawing.Size(99, 16);
            this.lblCurrentName.TabIndex = 12;
            this.lblCurrentName.Text = "Current Name";
            // 
            // cmbCurrentName
            // 
            this.cmbCurrentName.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCurrentName.FormattingEnabled = true;
            this.cmbCurrentName.Location = new System.Drawing.Point(130, 212);
            this.cmbCurrentName.Name = "cmbCurrentName";
            this.cmbCurrentName.Size = new System.Drawing.Size(122, 25);
            this.cmbCurrentName.TabIndex = 13;
            this.cmbCurrentName.Text = "Select";
            // 
            // lblDeleteToll
            // 
            this.lblDeleteToll.AutoSize = true;
            this.lblDeleteToll.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeleteToll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.lblDeleteToll.Location = new System.Drawing.Point(264, 12);
            this.lblDeleteToll.Name = "lblDeleteToll";
            this.lblDeleteToll.Size = new System.Drawing.Size(90, 21);
            this.lblDeleteToll.TabIndex = 14;
            this.lblDeleteToll.Text = "Delete Toll";
            // 
            // cmbDeletePlace
            // 
            this.cmbDeletePlace.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeletePlace.FormattingEnabled = true;
            this.cmbDeletePlace.Location = new System.Drawing.Point(268, 40);
            this.cmbDeletePlace.Name = "cmbDeletePlace";
            this.cmbDeletePlace.Size = new System.Drawing.Size(205, 25);
            this.cmbDeletePlace.TabIndex = 16;
            this.cmbDeletePlace.Text = "Select";
            // 
            // btnDeleteToll
            // 
            this.btnDeleteToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.btnDeleteToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteToll.Location = new System.Drawing.Point(397, 71);
            this.btnDeleteToll.Name = "btnDeleteToll";
            this.btnDeleteToll.Size = new System.Drawing.Size(77, 38);
            this.btnDeleteToll.TabIndex = 17;
            this.btnDeleteToll.Text = "Delete";
            this.btnDeleteToll.UseVisualStyleBackColor = false;
            this.btnDeleteToll.Click += new System.EventHandler(this.btnDeleteToll_Click);
            // 
            // lblTollList
            // 
            this.lblTollList.AutoSize = true;
            this.lblTollList.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTollList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.lblTollList.Location = new System.Drawing.Point(179, 261);
            this.lblTollList.Name = "lblTollList";
            this.lblTollList.Size = new System.Drawing.Size(76, 24);
            this.lblTollList.TabIndex = 18;
            this.lblTollList.Text = "Toll List";
            // 
            // txtTollList
            // 
            this.txtTollList.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTollList.Location = new System.Drawing.Point(66, 297);
            this.txtTollList.Name = "txtTollList";
            this.txtTollList.Size = new System.Drawing.Size(228, 23);
            this.txtTollList.TabIndex = 19;
            // 
            // btnSubmitToll
            // 
            this.btnSubmitToll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.btnSubmitToll.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitToll.Location = new System.Drawing.Point(300, 295);
            this.btnSubmitToll.Name = "btnSubmitToll";
            this.btnSubmitToll.Size = new System.Drawing.Size(77, 27);
            this.btnSubmitToll.TabIndex = 20;
            this.btnSubmitToll.Text = "Search";
            this.btnSubmitToll.UseVisualStyleBackColor = false;
            this.btnSubmitToll.Click += new System.EventHandler(this.btnSubmitToll_Click);
            // 
            // dataGridTollList
            // 
            this.dataGridTollList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridTollList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridTollList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridTollList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTollList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTollID,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dataGridTollList.Location = new System.Drawing.Point(12, 335);
            this.dataGridTollList.Name = "dataGridTollList";
            this.dataGridTollList.Size = new System.Drawing.Size(461, 155);
            this.dataGridTollList.TabIndex = 21;
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVehicleType.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehicleType.Location = new System.Drawing.Point(8, 102);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(92, 16);
            this.lblVehicleType.TabIndex = 22;
            this.lblVehicleType.Text = "Vehicle Type";
            // 
            // cmbVT
            // 
            this.cmbVT.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVT.FormattingEnabled = true;
            this.cmbVT.Items.AddRange(new object[] {
            "Bike",
            "Car",
            "Truck"});
            this.cmbVT.Location = new System.Drawing.Point(107, 99);
            this.cmbVT.Name = "cmbVT";
            this.cmbVT.Size = new System.Drawing.Size(145, 25);
            this.cmbVT.TabIndex = 23;
            this.cmbVT.Text = "Select";
            // 
            // cmbVT2
            // 
            this.cmbVT2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVT2.FormattingEnabled = true;
            this.cmbVT2.Items.AddRange(new object[] {
            "Bike",
            "Car",
            "Truck"});
            this.cmbVT2.Location = new System.Drawing.Point(356, 214);
            this.cmbVT2.Name = "cmbVT2";
            this.cmbVT2.Size = new System.Drawing.Size(117, 25);
            this.cmbVT2.TabIndex = 25;
            this.cmbVT2.Text = "Select";
            // 
            // lblVehicleTypeManage
            // 
            this.lblVehicleTypeManage.AutoSize = true;
            this.lblVehicleTypeManage.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblVehicleTypeManage.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVehicleTypeManage.Location = new System.Drawing.Point(259, 217);
            this.lblVehicleTypeManage.Name = "lblVehicleTypeManage";
            this.lblVehicleTypeManage.Size = new System.Drawing.Size(92, 16);
            this.lblVehicleTypeManage.TabIndex = 24;
            this.lblVehicleTypeManage.Text = "Vehicle Type";
            // 
            // dgvTollID
            // 
            this.dgvTollID.HeaderText = "Toll ID";
            this.dgvTollID.Name = "dgvTollID";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Place Name";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Toll Fee";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Vehicle Type";
            this.Column3.Name = "Column3";
            // 
            // TollManagement1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.cmbVT2);
            this.Controls.Add(this.lblVehicleTypeManage);
            this.Controls.Add(this.cmbVT);
            this.Controls.Add(this.lblVehicleType);
            this.Controls.Add(this.dataGridTollList);
            this.Controls.Add(this.btnSubmitToll);
            this.Controls.Add(this.txtTollList);
            this.Controls.Add(this.lblTollList);
            this.Controls.Add(this.btnDeleteToll);
            this.Controls.Add(this.cmbDeletePlace);
            this.Controls.Add(this.lblDeleteToll);
            this.Controls.Add(this.cmbCurrentName);
            this.Controls.Add(this.lblCurrentName);
            this.Controls.Add(this.btnManageToll);
            this.Controls.Add(this.txtNewToll);
            this.Controls.Add(this.txtNewPlace);
            this.Controls.Add(this.lblNewToll);
            this.Controls.Add(this.lblNewPlace);
            this.Controls.Add(this.lblManageToll);
            this.Controls.Add(this.btnAddToll);
            this.Controls.Add(this.txtTollFee);
            this.Controls.Add(this.txtPlaceName);
            this.Controls.Add(this.lblTollFee);
            this.Controls.Add(this.lblPlaceToll);
            this.Controls.Add(this.lblAddToll);
            this.Name = "TollManagement1";
            this.Size = new System.Drawing.Size(485, 525);
            this.Load += new System.EventHandler(this.TollManagement1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTollList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAddToll;
        private System.Windows.Forms.Label lblPlaceToll;
        private System.Windows.Forms.Label lblTollFee;
        private System.Windows.Forms.TextBox txtPlaceName;
        private System.Windows.Forms.TextBox txtTollFee;
        private System.Windows.Forms.Button btnAddToll;
        private System.Windows.Forms.Button btnManageToll;
        private System.Windows.Forms.TextBox txtNewToll;
        private System.Windows.Forms.TextBox txtNewPlace;
        private System.Windows.Forms.Label lblNewToll;
        private System.Windows.Forms.Label lblNewPlace;
        private System.Windows.Forms.Label lblManageToll;
        private System.Windows.Forms.Label lblCurrentName;
        private System.Windows.Forms.ComboBox cmbCurrentName;
        private System.Windows.Forms.Label lblDeleteToll;
        private System.Windows.Forms.ComboBox cmbDeletePlace;
        private System.Windows.Forms.Button btnDeleteToll;
        private System.Windows.Forms.Label lblTollList;
        private System.Windows.Forms.TextBox txtTollList;
        private System.Windows.Forms.Button btnSubmitToll;
        private System.Windows.Forms.DataGridView dataGridTollList;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.ComboBox cmbVT;
        private System.Windows.Forms.ComboBox cmbVT2;
        private System.Windows.Forms.Label lblVehicleTypeManage;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTollID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    }
}
