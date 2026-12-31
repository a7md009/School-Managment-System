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

namespace SchoolManagmentSystem.Students
{
    public partial class frmListStudent : Form
    {

        private static DataTable _dtAllStudentInfo = clsStudent.GetAllStudentInfo();

        private DataTable _dtStudentInfo = _dtAllStudentInfo.DefaultView.ToTable(false, "StudentID", "StudentName",
            "SectionName", "StageName", "DivisionName", "SexType", "YearOfBearth");

        public frmListStudent()
        {
            InitializeComponent();
        }

        private void _RefreshStudentlList()
        {
            _dtAllStudentInfo = clsStudent.GetAllStudentInfo();
            _dtStudentInfo = _dtAllStudentInfo.DefaultView.ToTable(false, "StudentID", "StudentName",
            "SectionName", "StageName", "DivisionName", "SexType", "YearOfBearth");
            dgvStudentInfo.DataSource = _dtStudentInfo;
            lblStudentInfoRecords.Text = dgvStudentInfo.Rows.Count.ToString();

        }

        private void _LoadStudentInfoTable()
        {
            dgvStudentInfo.DataSource = _dtStudentInfo;
            lblStudentInfoRecords.Text = dgvStudentInfo.Rows.Count.ToString();

            if (dgvStudentInfo.Rows.Count > 0)
            {
                dgvStudentInfo.Columns[0].HeaderText = "StudentID";
                dgvStudentInfo.Columns[0].Width = 110;

                dgvStudentInfo.Columns[1].HeaderText = "Student Name";
                dgvStudentInfo.Columns[1].Width = 110;

                dgvStudentInfo.Columns[2].HeaderText = "Section Name";
                dgvStudentInfo.Columns[2].Width = 110;

                dgvStudentInfo.Columns[3].HeaderText = "Stage Name";
                dgvStudentInfo.Columns[3].Width = 110;

                dgvStudentInfo.Columns[3].HeaderText = "Division Name";
                dgvStudentInfo.Columns[3].Width = 110;

                dgvStudentInfo.Columns[3].HeaderText = "Gender Type";
                dgvStudentInfo.Columns[3].Width = 110;

                dgvStudentInfo.Columns[3].HeaderText = "YearOfBearth";
                dgvStudentInfo.Columns[3].Width = 110;

            }
        }

        private void btnAddNewStudent_Click(object sender, EventArgs e)
        {

            frmAddUpdateStudents frm = new frmAddUpdateStudents();
            frm.ShowDialog();
            _RefreshStudentlList();
          
        }

        private void frmListStudent_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int StudentID = Convert.ToInt32(dgvStudentInfo.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الطالب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsStudent.DeleteStudent(StudentID))
                    MessageBox.Show("تم حذف الطالب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshStudentlList();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int StudentID = Convert.ToInt32(dgvStudentInfo.SelectedRows[0].Cells[0].Value);

            frmAddUpdateStudents frm = new frmAddUpdateStudents(StudentID);
            frm.ShowDialog();

            _RefreshStudentlList();
        }

        private void txtFilterName_TextChanged(object sender, EventArgs e)
        {
            
            string FilterColumn = "StudentName";
            string searchText = txtFilterName.Text.Trim().Replace("'", "''"); // تجنب الأخطاء الناتجة عن الفاصلة المفردة

            if (_dtStudentInfo != null)
                _dtStudentInfo.DefaultView.RowFilter = $"[{FilterColumn}] LIKE '%{searchText}%'";

            lblStudentInfoRecords.Text = dgvStudentInfo.Rows.Count.ToString();
        }
    }
}
