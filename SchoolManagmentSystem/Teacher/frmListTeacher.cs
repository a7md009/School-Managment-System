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

namespace SchoolManagmentSystem.Teacher
{
    public partial class frmListTeacher : Form
    {
        private static DataTable _dtAllTeachersInfo = clsTeacher.GetAllTeachersInfo();

        private DataTable _dtTeacherInfo = _dtAllTeachersInfo.DefaultView.ToTable(false, "TeacherID", "TeacherName",
            "Address", "PhoneNumber", "SexType", "DateOfBirth", "Gmail", "Degree");


        public frmListTeacher()
        {
            InitializeComponent();
        }

        private void _RefreshTeacherslList()
        {
            _dtAllTeachersInfo = clsTeacher.GetAllTeachersInfo();
            _dtTeacherInfo = _dtAllTeachersInfo.DefaultView.ToTable(false, "TeacherID", "TeacherName",
            "Address", "PhoneNumber", "SexType", "DateOfBirth", "Gmail", "Degree");
            dgvTeachers.DataSource = _dtTeacherInfo;
            lblTeachersRecordscount.Text = dgvTeachers.Rows.Count.ToString();

        }

        private void _LoadStudentInfoTable()
        {
            dgvTeachers.DataSource = _dtTeacherInfo;
            lblTeachersRecordscount.Text = dgvTeachers.Rows.Count.ToString();

            if (dgvTeachers.Rows.Count > 0)
            {
                dgvTeachers.Columns[0].HeaderText = "TeacherID";
                dgvTeachers.Columns[0].Width = 110;

                dgvTeachers.Columns[1].HeaderText = "Teacher Name";
                dgvTeachers.Columns[1].Width = 110;

                dgvTeachers.Columns[2].HeaderText = "Address";
                dgvTeachers.Columns[2].Width = 110;

                dgvTeachers.Columns[3].HeaderText = "PhoneNumber";
                dgvTeachers.Columns[3].Width = 110;

                dgvTeachers.Columns[4].HeaderText = "Gender Type";
                dgvTeachers.Columns[4].Width = 110;

                dgvTeachers.Columns[5].HeaderText = "DOB";
                dgvTeachers.Columns[5].Width = 110;

                dgvTeachers.Columns[6].HeaderText = "Gmail";
                dgvTeachers.Columns[6].Width = 110;

                dgvTeachers.Columns[7].HeaderText = "degree";
                dgvTeachers.Columns[7].Width = 110;

            }
        }

        private void frmListTeacher_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            frmAddUpdateTeacher frm = new frmAddUpdateTeacher();
            frm.ShowDialog();

            _RefreshTeacherslList();
        }

        private void btnUpdateTeacher_Click(object sender, EventArgs e)
        {
            int TeacherID = Convert.ToInt32(dgvTeachers.SelectedRows[0].Cells[0].Value);


            frmAddUpdateTeacher frm = new frmAddUpdateTeacher(TeacherID);
            frm.ShowDialog();

            _RefreshTeacherslList();
        }

        private void btnDeleteTeacher_Click(object sender, EventArgs e)
        {
            int TeacherID = Convert.ToInt32(dgvTeachers.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا المعلم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsTeacher.DeleteTeacher(TeacherID))
                    MessageBox.Show("تم حذف المعلم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshTeacherslList();
        }
    }
}
