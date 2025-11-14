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
    public partial class UserListAdmin : UserControl
    {
        public UserListAdmin()
        {
            InitializeComponent();
        }

        private void UserListAdmin_Load(object sender, EventArgs e)
        {
            this.Initialize();
        }
        private void Initialize()
        {
            txtAdminUserSearch.Text = "";
            this.LoadUserInfos();
        }

        private void LoadUserInfos()
        {
            try
            {
                string query = "SELECT [UID],[Full_Name],[UDob],[Gender],[UPhoneNo],[User_Name],[UPass] from UserInfo";
                if (string.IsNullOrEmpty(txtAdminUserSearch.Text) == false)
                {
                    query += " where Full_Name like '%" + txtAdminUserSearch.Text + "%'";
                }
                DataTable dt = DataAccess.Data(query);
                dataGridAdminUserList.AutoGenerateColumns = false;
                dataGridAdminUserList.DataSource = dt;
                dataGridAdminUserList.Refresh();
                dataGridAdminUserList.ClearSelection();
                dataGridAdminUserList.Columns[0].DataPropertyName = "uID";
                dataGridAdminUserList.Columns[1].DataPropertyName = "Full_Name";
                dataGridAdminUserList.Columns[2].DataPropertyName = "UDob";
                dataGridAdminUserList.Columns[3].DataPropertyName = "Gender";
                dataGridAdminUserList.Columns[4].DataPropertyName = "UPhoneNo";
                dataGridAdminUserList.Columns[5].DataPropertyName = "User_Name";
                dataGridAdminUserList.Columns[6].DataPropertyName = "UPass";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAdminSearchUser_Click(object sender, EventArgs e)
        {
            LoadUserInfos();
        }
    }
}
