using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Toll_Management_System
{
    public partial class UserList : UserControl
    {
        public UserList()
        {
            InitializeComponent();
        }

        private void UserList_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtSearch.Text = "";
            this.LoadUserInfos();
        }
        private void LoadUserInfos()
        {
            try
            {
                string query = "SELECT [UID],[Full_Name],[UDob],[Gender],[UPhoneNo],[User_Name],[UPass] from UserInfo";
                if (string.IsNullOrEmpty(txtSearch.Text) == false)
                {
                    query += " where Full_Name like '%" + txtSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridUserList.AutoGenerateColumns = false;
                dataGridUserList.DataSource = dt;
                dataGridUserList.Refresh();
                dataGridUserList.ClearSelection();
                dataGridUserList.Columns[0].DataPropertyName = "uID";
                dataGridUserList.Columns[1].DataPropertyName = "Full_Name";
                dataGridUserList.Columns[2].DataPropertyName = "UDob";
                dataGridUserList.Columns[3].DataPropertyName = "Gender";
                dataGridUserList.Columns[4].DataPropertyName = "UPhoneNo";
                dataGridUserList.Columns[5].DataPropertyName = "User_Name";
                dataGridUserList.Columns[6].DataPropertyName = "UPass";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonSearchUser_Click(object sender, EventArgs e)
        {
            LoadUserInfos();
        }
    }
}
