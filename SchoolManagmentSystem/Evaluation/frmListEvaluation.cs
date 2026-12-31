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

namespace SchoolManagmentSystem.Evaluation
{
    public partial class frmListEvaluation : Form
    {
        private static DataTable _dtAllEvaluationInfo = clsEvaluation.GetAllTask();

        private DataTable _dtEvaluationInfo = _dtAllEvaluationInfo.DefaultView.ToTable(false, "EvaluationID", "StudentName",
            "SubjectName", "Score");

        public frmListEvaluation()
        {
            InitializeComponent();
        }

        private void _RefreshEvaluationlList()
        {
            _dtAllEvaluationInfo = clsEvaluation.GetAllTask();
            _dtEvaluationInfo = _dtAllEvaluationInfo.DefaultView.ToTable(false, "EvaluationID", "StudentName",
            "SubjectName", "Score");
            dgvEvaluation.DataSource = _dtAllEvaluationInfo;

        }

        private void _LoadEvaluationInfoTable()
        {
            dgvEvaluation.DataSource = _dtEvaluationInfo;

            if (dgvEvaluation.Rows.Count > 0)
            {
                dgvEvaluation.Columns[0].HeaderText = "StudentID";
                dgvEvaluation.Columns[0].Width = 110;

                dgvEvaluation.Columns[1].HeaderText = "Student Name";
                dgvEvaluation.Columns[1].Width = 110;

                dgvEvaluation.Columns[2].HeaderText = "Section Name";
                dgvEvaluation.Columns[2].Width = 110;

                dgvEvaluation.Columns[3].HeaderText = "Stage Name";
                dgvEvaluation.Columns[3].Width = 110;              

            }
        }

        private void frmListEvaluation_Load(object sender, EventArgs e)
        {
            _LoadEvaluationInfoTable();
        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            frmEvaluation frm = new frmEvaluation();
            frm.ShowDialog();

            _RefreshEvaluationlList();
        }

        private void btnUpdateTeacher_Click(object sender, EventArgs e)
        {
            int EvaluationID = Convert.ToInt32(dgvEvaluation.SelectedRows[0].Cells[0].Value);

            frmEvaluation frm = new frmEvaluation(EvaluationID);
            frm.ShowDialog();

            _RefreshEvaluationlList();
        }

        private void btnDeleteTeacher_Click(object sender, EventArgs e)
        {
            int EvaluationID = Convert.ToInt32(dgvEvaluation.SelectedRows[0].Cells[0].Value);


            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا التقييم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsEvaluation.DeleteEvaluation(EvaluationID))
                    MessageBox.Show("تم حذف التقييم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshEvaluationlList();
        }
    }
    
}
