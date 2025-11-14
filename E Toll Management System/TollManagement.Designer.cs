namespace E_Toll_Management_System
{
    partial class TollManagement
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
            this.SuspendLayout();
            // 
            // TollManagement
            // 
            this.Name = "TollManagement";
            this.Size = new System.Drawing.Size(128, 136);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelAddToll;
        private System.Windows.Forms.Label labelPlaceName;
        private System.Windows.Forms.TextBox txtPlaceName;
        private System.Windows.Forms.TextBox txtTollFee;
        private System.Windows.Forms.Label labelTollFee;
        private System.Windows.Forms.Button buttonAddToll;
        private System.Windows.Forms.Button buttonManageToll;
        private System.Windows.Forms.Label labelCurrentPlace;
        private System.Windows.Forms.TextBox txtNewPlace;
        private System.Windows.Forms.Label labelNewPlace;
        private System.Windows.Forms.Label labelManageToll;
        private System.Windows.Forms.TextBox txtNewToll;
        private System.Windows.Forms.Label labelNewToll;
        private System.Windows.Forms.ComboBox cmbCurrentName;
        private System.Windows.Forms.ComboBox cmbDeletePlace;
        private System.Windows.Forms.Label labelDeleteToll;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelTollList;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button buttonSearchToll;
        private System.Windows.Forms.DataGridView dataGridTollList;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.BindingSource tollBindingSource;
        private Toll_Management_SystemDataSet toll_Management_SystemDataSet;
        private System.Windows.Forms.Label labelVT;
        private System.Windows.Forms.Label labelVT2;
        private System.Windows.Forms.ComboBox cmbVT2;
        private System.Windows.Forms.ComboBox cmbVT;
        private Toll_Management_SystemDataSetTableAdapters.TollTableAdapter tollTableAdapter;
    }
}
