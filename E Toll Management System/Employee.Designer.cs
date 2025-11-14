namespace E_Toll_Management_System
{
    partial class Employee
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
            this.buttonAddEmp = new System.Windows.Forms.Button();
            this.txtEmpNameAdd = new System.Windows.Forms.TextBox();
            this.labelEmpName = new System.Windows.Forms.Label();
            this.labelAddEmployee = new System.Windows.Forms.Label();
            this.labelDOB = new System.Windows.Forms.Label();
            this.txtPhoneEmp = new System.Windows.Forms.TextBox();
            this.labelPhone = new System.Windows.Forms.Label();
            this.txtPassEmp = new System.Windows.Forms.TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.txtEmpCPass = new System.Windows.Forms.TextBox();
            this.labelCPass = new System.Windows.Forms.Label();
            this.dateTimeEmpDOB = new System.Windows.Forms.DateTimePicker();
            this.labelAddEmp = new System.Windows.Forms.Label();
            this.buttonDelEmp = new System.Windows.Forms.Button();
            this.txbID = new System.Windows.Forms.TextBox();
            this.labelEmpIdDel = new System.Windows.Forms.Label();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.labelNameEmp = new System.Windows.Forms.Label();
            this.labelDelEmp = new System.Windows.Forms.Label();
            this.txtEmpSearch = new System.Windows.Forms.TextBox();
            this.buttonSearchEmp = new System.Windows.Forms.Button();
            this.labelEmpList = new System.Windows.Forms.Label();
            this.dataGridEmpList = new System.Windows.Forms.DataGridView();
            this.dgvID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txbUserName = new System.Windows.Forms.TextBox();
            this.labelUserName = new System.Windows.Forms.Label();
            this.labelInvalidPhone = new System.Windows.Forms.Label();
            this.labelInvalidPass = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonAddEmp
            // 
            this.buttonAddEmp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(210)))), ((int)(((byte)(138)))));
            this.buttonAddEmp.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddEmp.Location = new System.Drawing.Point(181, 188);
            this.buttonAddEmp.Margin = new System.Windows.Forms.Padding(2);
            this.buttonAddEmp.Name = "buttonAddEmp";
            this.buttonAddEmp.Size = new System.Drawing.Size(68, 26);
            this.buttonAddEmp.TabIndex = 11;
            this.buttonAddEmp.Text = "Update";
            this.buttonAddEmp.UseVisualStyleBackColor = false;
            this.buttonAddEmp.Click += new System.EventHandler(this.buttonAddEmp_Click);
            // 
            // txtEmpNameAdd
            // 
            this.txtEmpNameAdd.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpNameAdd.Location = new System.Drawing.Point(122, 41);
            this.txtEmpNameAdd.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmpNameAdd.Name = "txtEmpNameAdd";
            this.txtEmpNameAdd.Size = new System.Drawing.Size(127, 20);
            this.txtEmpNameAdd.TabIndex = 8;
            // 
            // labelEmpName
            // 
            this.labelEmpName.AutoSize = true;
            this.labelEmpName.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmpName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelEmpName.Location = new System.Drawing.Point(10, 40);
            this.labelEmpName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEmpName.Name = "labelEmpName";
            this.labelEmpName.Size = new System.Drawing.Size(66, 16);
            this.labelEmpName.TabIndex = 7;
            this.labelEmpName.Text = "Full Name";
            // 
            // labelAddEmployee
            // 
            this.labelAddEmployee.AutoSize = true;
            this.labelAddEmployee.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAddEmployee.Location = new System.Drawing.Point(10, 10);
            this.labelAddEmployee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAddEmployee.Name = "labelAddEmployee";
            this.labelAddEmployee.Size = new System.Drawing.Size(116, 20);
            this.labelAddEmployee.TabIndex = 6;
            this.labelAddEmployee.Text = "Add Employee";
            // 
            // labelDOB
            // 
            this.labelDOB.AutoSize = true;
            this.labelDOB.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDOB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelDOB.Location = new System.Drawing.Point(10, 95);
            this.labelDOB.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDOB.Name = "labelDOB";
            this.labelDOB.Size = new System.Drawing.Size(76, 16);
            this.labelDOB.TabIndex = 12;
            this.labelDOB.Text = "Date of Birth";
            // 
            // txtPhoneEmp
            // 
            this.txtPhoneEmp.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneEmp.Location = new System.Drawing.Point(122, 116);
            this.txtPhoneEmp.Margin = new System.Windows.Forms.Padding(2);
            this.txtPhoneEmp.Name = "txtPhoneEmp";
            this.txtPhoneEmp.Size = new System.Drawing.Size(127, 20);
            this.txtPhoneEmp.TabIndex = 15;
            this.txtPhoneEmp.TextChanged += new System.EventHandler(this.txtPhoneEmp_TextChanged);
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelPhone.Location = new System.Drawing.Point(11, 120);
            this.labelPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(45, 16);
            this.labelPhone.TabIndex = 14;
            this.labelPhone.Text = "Phone";
            // 
            // txtPassEmp
            // 
            this.txtPassEmp.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassEmp.Location = new System.Drawing.Point(122, 140);
            this.txtPassEmp.Margin = new System.Windows.Forms.Padding(2);
            this.txtPassEmp.Name = "txtPassEmp";
            this.txtPassEmp.PasswordChar = '*';
            this.txtPassEmp.Size = new System.Drawing.Size(127, 20);
            this.txtPassEmp.TabIndex = 17;
            this.txtPassEmp.TextChanged += new System.EventHandler(this.txtPassEmp_TextChanged);
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelPass.Location = new System.Drawing.Point(10, 144);
            this.labelPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(63, 16);
            this.labelPass.TabIndex = 16;
            this.labelPass.Text = "Password";
            // 
            // txtEmpCPass
            // 
            this.txtEmpCPass.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpCPass.Location = new System.Drawing.Point(122, 164);
            this.txtEmpCPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmpCPass.Name = "txtEmpCPass";
            this.txtEmpCPass.PasswordChar = '*';
            this.txtEmpCPass.Size = new System.Drawing.Size(127, 20);
            this.txtEmpCPass.TabIndex = 19;
            this.txtEmpCPass.TextChanged += new System.EventHandler(this.txtEmpCPass_TextChanged);
            // 
            // labelCPass
            // 
            this.labelCPass.AutoSize = true;
            this.labelCPass.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelCPass.Location = new System.Drawing.Point(10, 173);
            this.labelCPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelCPass.Name = "labelCPass";
            this.labelCPass.Size = new System.Drawing.Size(111, 16);
            this.labelCPass.TabIndex = 18;
            this.labelCPass.Text = "Confirm Password";
            // 
            // dateTimeEmpDOB
            // 
            this.dateTimeEmpDOB.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimeEmpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimeEmpDOB.Location = new System.Drawing.Point(123, 90);
            this.dateTimeEmpDOB.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimeEmpDOB.Name = "dateTimeEmpDOB";
            this.dateTimeEmpDOB.Size = new System.Drawing.Size(126, 22);
            this.dateTimeEmpDOB.TabIndex = 20;
            // 
            // labelAddEmp
            // 
            this.labelAddEmp.AutoSize = true;
            this.labelAddEmp.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddEmp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelAddEmp.Location = new System.Drawing.Point(10, 10);
            this.labelAddEmp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelAddEmp.Name = "labelAddEmp";
            this.labelAddEmp.Size = new System.Drawing.Size(116, 20);
            this.labelAddEmp.TabIndex = 6;
            this.labelAddEmp.Text = "Add Employee";
            // 
            // buttonDelEmp
            // 
            this.buttonDelEmp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.buttonDelEmp.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDelEmp.Location = new System.Drawing.Point(389, 88);
            this.buttonDelEmp.Margin = new System.Windows.Forms.Padding(2);
            this.buttonDelEmp.Name = "buttonDelEmp";
            this.buttonDelEmp.Size = new System.Drawing.Size(68, 26);
            this.buttonDelEmp.TabIndex = 26;
            this.buttonDelEmp.Text = "Delete";
            this.buttonDelEmp.UseVisualStyleBackColor = false;
            this.buttonDelEmp.Click += new System.EventHandler(this.buttonDelEmp_Click);
            // 
            // txbID
            // 
            this.txbID.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbID.Location = new System.Drawing.Point(330, 64);
            this.txbID.Margin = new System.Windows.Forms.Padding(2);
            this.txbID.Name = "txbID";
            this.txbID.Size = new System.Drawing.Size(127, 20);
            this.txbID.TabIndex = 25;
            // 
            // labelEmpIdDel
            // 
            this.labelEmpIdDel.AutoSize = true;
            this.labelEmpIdDel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmpIdDel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelEmpIdDel.Location = new System.Drawing.Point(265, 66);
            this.labelEmpIdDel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEmpIdDel.Name = "labelEmpIdDel";
            this.labelEmpIdDel.Size = new System.Drawing.Size(20, 16);
            this.labelEmpIdDel.TabIndex = 24;
            this.labelEmpIdDel.Text = "ID";
            // 
            // txtEmpName
            // 
            this.txtEmpName.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpName.Location = new System.Drawing.Point(330, 40);
            this.txtEmpName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(127, 20);
            this.txtEmpName.TabIndex = 23;
            // 
            // labelNameEmp
            // 
            this.labelNameEmp.AutoSize = true;
            this.labelNameEmp.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNameEmp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelNameEmp.Location = new System.Drawing.Point(265, 41);
            this.labelNameEmp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNameEmp.Name = "labelNameEmp";
            this.labelNameEmp.Size = new System.Drawing.Size(66, 16);
            this.labelNameEmp.TabIndex = 22;
            this.labelNameEmp.Text = "Full Name";
            // 
            // labelDelEmp
            // 
            this.labelDelEmp.AutoSize = true;
            this.labelDelEmp.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDelEmp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelDelEmp.Location = new System.Drawing.Point(265, 11);
            this.labelDelEmp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDelEmp.Name = "labelDelEmp";
            this.labelDelEmp.Size = new System.Drawing.Size(134, 20);
            this.labelDelEmp.TabIndex = 21;
            this.labelDelEmp.Text = "Delete Employee";
            // 
            // txtEmpSearch
            // 
            this.txtEmpSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpSearch.Location = new System.Drawing.Point(109, 269);
            this.txtEmpSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmpSearch.Name = "txtEmpSearch";
            this.txtEmpSearch.Size = new System.Drawing.Size(222, 22);
            this.txtEmpSearch.TabIndex = 30;
            // 
            // buttonSearchEmp
            // 
            this.buttonSearchEmp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(165)))), ((int)(((byte)(248)))));
            this.buttonSearchEmp.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSearchEmp.Location = new System.Drawing.Point(335, 266);
            this.buttonSearchEmp.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSearchEmp.Name = "buttonSearchEmp";
            this.buttonSearchEmp.Size = new System.Drawing.Size(73, 29);
            this.buttonSearchEmp.TabIndex = 28;
            this.buttonSearchEmp.Text = "Search";
            this.buttonSearchEmp.UseVisualStyleBackColor = false;
            this.buttonSearchEmp.Click += new System.EventHandler(this.buttonSearchEmp_Click);
            // 
            // labelEmpList
            // 
            this.labelEmpList.AutoSize = true;
            this.labelEmpList.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmpList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(26)))), ((int)(((byte)(75)))));
            this.labelEmpList.Location = new System.Drawing.Point(154, 235);
            this.labelEmpList.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelEmpList.Name = "labelEmpList";
            this.labelEmpList.Size = new System.Drawing.Size(131, 22);
            this.labelEmpList.TabIndex = 27;
            this.labelEmpList.Text = "Employee List";
            // 
            // dataGridEmpList
            // 
            this.dataGridEmpList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridEmpList.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridEmpList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridEmpList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvID,
            this.dgvName,
            this.dgvDOB,
            this.dgvPhone,
            this.dgvUName,
            this.dgvPass});
            this.dataGridEmpList.Location = new System.Drawing.Point(13, 299);
            this.dataGridEmpList.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridEmpList.Name = "dataGridEmpList";
            this.dataGridEmpList.RowHeadersWidth = 51;
            this.dataGridEmpList.RowTemplate.Height = 24;
            this.dataGridEmpList.Size = new System.Drawing.Size(444, 233);
            this.dataGridEmpList.TabIndex = 32;
            this.dataGridEmpList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridEmpList_CellClick);
            // 
            // dgvID
            // 
            this.dgvID.HeaderText = "ID";
            this.dgvID.MinimumWidth = 6;
            this.dgvID.Name = "dgvID";
            // 
            // dgvName
            // 
            this.dgvName.HeaderText = "Name";
            this.dgvName.MinimumWidth = 6;
            this.dgvName.Name = "dgvName";
            // 
            // dgvDOB
            // 
            this.dgvDOB.HeaderText = "Date of Birth";
            this.dgvDOB.MinimumWidth = 6;
            this.dgvDOB.Name = "dgvDOB";
            // 
            // dgvPhone
            // 
            this.dgvPhone.HeaderText = "Phone";
            this.dgvPhone.MinimumWidth = 6;
            this.dgvPhone.Name = "dgvPhone";
            // 
            // dgvUName
            // 
            this.dgvUName.HeaderText = "User Name";
            this.dgvUName.Name = "dgvUName";
            // 
            // dgvPass
            // 
            this.dgvPass.HeaderText = "Password";
            this.dgvPass.Name = "dgvPass";
            // 
            // txbUserName
            // 
            this.txbUserName.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbUserName.Location = new System.Drawing.Point(122, 66);
            this.txbUserName.Margin = new System.Windows.Forms.Padding(2);
            this.txbUserName.Name = "txbUserName";
            this.txbUserName.Size = new System.Drawing.Size(127, 20);
            this.txbUserName.TabIndex = 33;
            // 
            // labelUserName
            // 
            this.labelUserName.AutoSize = true;
            this.labelUserName.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.labelUserName.Location = new System.Drawing.Point(10, 65);
            this.labelUserName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelUserName.Name = "labelUserName";
            this.labelUserName.Size = new System.Drawing.Size(72, 16);
            this.labelUserName.TabIndex = 34;
            this.labelUserName.Text = "User Name";
            // 
            // labelInvalidPhone
            // 
            this.labelInvalidPhone.AutoSize = true;
            this.labelInvalidPhone.ForeColor = System.Drawing.Color.Crimson;
            this.labelInvalidPhone.Location = new System.Drawing.Point(265, 122);
            this.labelInvalidPhone.Name = "labelInvalidPhone";
            this.labelInvalidPhone.Size = new System.Drawing.Size(145, 13);
            this.labelInvalidPhone.TabIndex = 35;
            this.labelInvalidPhone.Text = "*Insert a valid Phone Number";
            this.labelInvalidPhone.Visible = false;
            // 
            // labelInvalidPass
            // 
            this.labelInvalidPass.AutoSize = true;
            this.labelInvalidPass.ForeColor = System.Drawing.Color.Crimson;
            this.labelInvalidPass.Location = new System.Drawing.Point(265, 167);
            this.labelInvalidPass.Name = "labelInvalidPass";
            this.labelInvalidPass.Size = new System.Drawing.Size(126, 13);
            this.labelInvalidPass.TabIndex = 36;
            this.labelInvalidPass.Text = "*Password doesn\'t match";
            this.labelInvalidPass.Visible = false;
            // 
            // Employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelInvalidPass);
            this.Controls.Add(this.labelInvalidPhone);
            this.Controls.Add(this.labelUserName);
            this.Controls.Add(this.txbUserName);
            this.Controls.Add(this.dataGridEmpList);
            this.Controls.Add(this.txtEmpSearch);
            this.Controls.Add(this.buttonSearchEmp);
            this.Controls.Add(this.labelEmpList);
            this.Controls.Add(this.buttonDelEmp);
            this.Controls.Add(this.txbID);
            this.Controls.Add(this.labelEmpIdDel);
            this.Controls.Add(this.txtEmpName);
            this.Controls.Add(this.labelNameEmp);
            this.Controls.Add(this.labelDelEmp);
            this.Controls.Add(this.dateTimeEmpDOB);
            this.Controls.Add(this.txtEmpCPass);
            this.Controls.Add(this.labelCPass);
            this.Controls.Add(this.txtPassEmp);
            this.Controls.Add(this.labelPass);
            this.Controls.Add(this.txtPhoneEmp);
            this.Controls.Add(this.labelPhone);
            this.Controls.Add(this.labelDOB);
            this.Controls.Add(this.buttonAddEmp);
            this.Controls.Add(this.txtEmpNameAdd);
            this.Controls.Add(this.labelEmpName);
            this.Controls.Add(this.labelAddEmp);
            this.Controls.Add(this.labelAddEmployee);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Employee";
            this.Size = new System.Drawing.Size(470, 545);
            this.Load += new System.EventHandler(this.Employee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridEmpList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonAddEmp;
        private System.Windows.Forms.TextBox txtEmpNameAdd;
        private System.Windows.Forms.Label labelEmpName;
        private System.Windows.Forms.Label labelAddEmployee;
        private System.Windows.Forms.Label labelDOB;
        private System.Windows.Forms.TextBox txtPhoneEmp;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.TextBox txtPassEmp;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.TextBox txtEmpCPass;
        private System.Windows.Forms.Label labelCPass;
        private System.Windows.Forms.DateTimePicker dateTimeEmpDOB;
        private System.Windows.Forms.Label labelAddEmp;
        private System.Windows.Forms.Button buttonDelEmp;
        private System.Windows.Forms.TextBox txbID;
        private System.Windows.Forms.Label labelEmpIdDel;
        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.Label labelNameEmp;
        private System.Windows.Forms.Label labelDelEmp;
        private System.Windows.Forms.TextBox txtEmpSearch;
        private System.Windows.Forms.Button buttonSearchEmp;
        private System.Windows.Forms.Label labelEmpList;
        private System.Windows.Forms.DataGridView dataGridEmpList;
        private System.Windows.Forms.TextBox txbUserName;
        private System.Windows.Forms.Label labelUserName;
        private System.Windows.Forms.Label labelInvalidPhone;
        private System.Windows.Forms.Label labelInvalidPass;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPass;
    }
}
