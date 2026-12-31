using clsSchoolBussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolManagmentSystem
{
    public partial class frmManageUsers : Form
    {
        clsUser _User;
        private int _UserID;

        private static DataTable _dtAllUsers = clsUser.GetAllUsers();
        private DataTable _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "UserName", "Password", "Permission");

        public enum enMode { Add=0,Update=1};
        private enMode _Mode;

        public frmManageUsers()
        {
            InitializeComponent();

            _Mode = enMode.Add;

        }

        private void _ResetDefaultValues()
        {
            if(_Mode == enMode.Add)
            {
                _User = new clsUser();
            }

            txtUserID.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";
            chkUserPermission.Checked = false;

        }

        private void _LoadInfo()
        {
            _User = clsUser.FindByUserID(_UserID);

            if( _User == null )
            {
                MessageBox.Show("No User With ID = " + _UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                _ResetDefaultValues();
                return;

            }

            txtUserID.Text = _User.UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            chkUserPermission.Checked = _User.Permission;

        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _LoadUsersTable();

            _ResetDefaultValues();

            if(_Mode == enMode.Update)
                _LoadInfo();
        }

        private void btnSearchUser_Click(object sender, EventArgs e)
        {
            _UserID = Convert.ToInt32(txtUserID.Text.Trim());
            txtUserID.Enabled = false;
            _Mode = enMode.Update;

            frmManageUsers_Load(null, null);
            txtUserID.Enabled = true;

        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            if (_Mode == enMode.Add)
                _SaveDataForAddNewUser();
            else
                _SaveDataForUpdateUser();

            //In Case Add New
            txtUserID.Text = _User.UserID.ToString();

            MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
            _RefreshUserlList();

            _ResetDefaultValues();
            txtUserID.Enabled = true;
        }

        private void _SaveDataForAddNewUser()
        {         
            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.Permission = chkUserPermission.Checked;

            if (_User.Save())
                MessageBox.Show("New User Was Added With ID " + _User.UserID, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            
        }

        private void _SaveDataForUpdateUser()
        {
            _User.UserID = Convert.ToInt32(txtUserID.Text.Trim());
            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.Permission = chkUserPermission.Checked;

            if (_User.Save())
                MessageBox.Show("User Was Updated Succefully ", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error Occurred: Couldn't Save", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
        private void _RefreshUserlList()
        {
            _dtAllUsers = clsUser.GetAllUsers();
            _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "UserName", "Password", "Permission");
            dgvUser.DataSource = _dtUsers; 
            lblUserRecordsCount.Text = dgvUser.Rows.Count.ToString();

        }

        private void _LoadUsersTable()
        {
            dgvUser.DataSource = _dtUsers;
            lblUserRecordsCount.Text = dgvUser.Rows.Count.ToString();

            if(dgvUser.Rows.Count > 0)
            {
                dgvUser.Columns[0].HeaderText = "اسم ID";
                dgvUser.Columns[0].Width = 110;

                dgvUser.Columns[1].HeaderText = "User Name";
                dgvUser.Columns[1].Width = 120;

                dgvUser.Columns[2].HeaderText = "Password";
                dgvUser.Columns[2].Width = 120;

                dgvUser.Columns[3].HeaderText = "Permission";
                dgvUser.Columns[3].Width = 140;

            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(dgvUser.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا المستخدم؟","تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsUser.DeleteUser(UserID))
                    MessageBox.Show("تم حذف المستخدم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshUserlList();
        }
    }
}
