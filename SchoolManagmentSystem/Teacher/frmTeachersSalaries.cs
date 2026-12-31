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
    public partial class frmTeachersSalaries : Form
    {
        private static DataTable _dtAllTeachersSalaries = clsTeacher.GetAllteacherSalaries();

        private DataTable _dtTeachersSalaries = _dtAllTeachersSalaries.DefaultView.ToTable(false, "TeacherID", "TeacherName",
            "Salary", "AmountOfAllocation", "TotalSalary");



        public frmTeachersSalaries()
        {
            InitializeComponent();
        }

        private void _RefreshStudentlList()
        {
            _dtAllTeachersSalaries = clsTeacher.GetAllteacherSalaries();
            _dtTeachersSalaries = _dtAllTeachersSalaries.DefaultView.ToTable(false, "TeacherID", "TeacherName",
            "Salary", "AmountOfAllocation", "TotalSalary");
            dgvTeacherٍSalaries.DataSource = _dtTeachersSalaries;

        }

        private void _LoadStudentInfoTable()
        {
            dgvTeacherٍSalaries.DataSource = _dtTeachersSalaries;

            if (dgvTeacherٍSalaries.Rows.Count > 0)
            {
                dgvTeacherٍSalaries.Columns[0].HeaderText = "TeacherID";
                dgvTeacherٍSalaries.Columns[0].Width = 110;

                dgvTeacherٍSalaries.Columns[1].HeaderText = "Teacher Name";
                dgvTeacherٍSalaries.Columns[1].Width = 110;

                dgvTeacherٍSalaries.Columns[2].HeaderText = "Salary";
                dgvTeacherٍSalaries.Columns[2].Width = 110;

                dgvTeacherٍSalaries.Columns[3].HeaderText = "AmountOfAllocation";
                dgvTeacherٍSalaries.Columns[3].Width = 110;

                dgvTeacherٍSalaries.Columns[4].HeaderText = "TotalSalary";
                dgvTeacherٍSalaries.Columns[4].Width = 110;


            }
        }
        private void frmTeachersSalaries_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }

        private void btnUpdateTeacherٍSalary_Click(object sender, EventArgs e)
        {
            int TeacherID = Convert.ToInt32(dgvTeacherٍSalaries.SelectedRows[0].Cells[0].Value);

            frmUpdateTeacherSalary frm = new frmUpdateTeacherSalary(TeacherID);
            frm.ShowDialog();

            _RefreshStudentlList();
        }
    }
}
