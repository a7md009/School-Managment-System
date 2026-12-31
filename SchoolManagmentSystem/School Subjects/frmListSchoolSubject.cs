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

namespace SchoolManagmentSystem.School_Subjects
{
    public partial class frmListSchoolSubject : Form
    {

        private static DataTable _dtAllSubjectsInfo = clsSubject.GetAllSubjects();

        private DataTable _dtSubjectsInfo = _dtAllSubjectsInfo.DefaultView.ToTable(false, "SubjectID", "SubjectName",
            "Date", "TeacherName");

        public frmListSchoolSubject()
        {
            InitializeComponent();
        }


        private void _RefreshSubjectlList()
        {
            _dtAllSubjectsInfo = clsSubject.GetAllSubjects();
            _dtSubjectsInfo = _dtAllSubjectsInfo.DefaultView.ToTable(false, "SubjectID", "SubjectName",
            "Date", "TeacherName");
            dgvSubjects.DataSource = _dtSubjectsInfo;
            lblSubjectRecordscount.Text = dgvSubjects.Rows.Count.ToString();

        }

        private void _LoadStudentInfoTable()
        {
            dgvSubjects.DataSource = _dtSubjectsInfo;
            lblSubjectRecordscount.Text = dgvSubjects.Rows.Count.ToString();

            if (dgvSubjects.Rows.Count > 0)
            {
                dgvSubjects.Columns[0].HeaderText = "SubjectID";
                dgvSubjects.Columns[0].Width = 110;

                dgvSubjects.Columns[1].HeaderText = "Subject Name";
                dgvSubjects.Columns[1].Width = 110;

                dgvSubjects.Columns[2].HeaderText = "Date";
                dgvSubjects.Columns[2].Width = 110;

                dgvSubjects.Columns[3].HeaderText = "Teacher Name";
                dgvSubjects.Columns[3].Width = 110;

            }
        }

        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            frmAddUpdateSchoolSubject frm = new frmAddUpdateSchoolSubject();
            frm.ShowDialog();

            _RefreshSubjectlList();
        }

        private void btnUpdateSubject_Click(object sender, EventArgs e)
        {
            int SubjectID = Convert.ToInt32(dgvSubjects.SelectedRows[0].Cells[0].Value);

            frmAddUpdateSchoolSubject frm = new frmAddUpdateSchoolSubject(SubjectID);
            frm.ShowDialog();

            _RefreshSubjectlList();
        }

        private void btnDeleteSubject_Click(object sender, EventArgs e)
        {
            int SubjectID = Convert.ToInt32(dgvSubjects.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذه الماده؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsSubject.DeleteSubject(SubjectID))
                    MessageBox.Show("تم حذف الماده بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshSubjectlList();

        }

        private void frmListSchoolSubject_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }
    }
}
