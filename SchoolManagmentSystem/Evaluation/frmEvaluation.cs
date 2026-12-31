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
using System.Xml.Linq;

namespace SchoolManagmentSystem.Evaluation
{
    public partial class frmEvaluation : Form
    {
        private int _EvaluationID = -1;
        clsEvaluation _Evaluation;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        public frmEvaluation()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmEvaluation(int EvaluationID)
        {
            InitializeComponent();

            _EvaluationID = EvaluationID;
            _Mode = enMode.Update;
        }


        private void _FillStudentNamesInComboBox()
        {

            DataTable dtStudentNames = clsStudent.GetAllStudentsName();

            foreach (DataRow row in dtStudentNames.Rows)
            {
                cbStudentNames.Items.Add(row["StudentName"].ToString());
            }

        }

        private void _FillSubjectNamesInComboBox()
        {


            DataTable dtSubjectNames = clsSubject.GetAllSubjectsName();

            foreach (DataRow row in dtSubjectNames.Rows)
            {
                cbSubjectsNames.Items.Add(row["SubjectName"].ToString());
            }

        }


        private void _ResetDefaultValues()
        {
            _FillStudentNamesInComboBox();

            _FillSubjectNamesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافه تقييم الطالب ";
                _Evaluation = new clsEvaluation();
            }
            else
            {
                lblTitle.Text = "تعديل علي تقييم الطالب";
            }


            lblStudentEvaluationID.Text = "[????]";
            txtGrade.Text = "";

        }

        private void _LoadData()
        {
            _Evaluation = clsEvaluation.Find(_EvaluationID);

            if (_Evaluation == null)
            {
                MessageBox.Show("No Student With ID = " + _EvaluationID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            lblStudentEvaluationID.Text = _Evaluation.EvaluationID.ToString();
            cbStudentNames.SelectedIndex = cbStudentNames.FindString(_Evaluation.Student.StudentName);
            cbSubjectsNames.SelectedIndex = cbSubjectsNames.FindString(_Evaluation.Subject.SubjectName);
            txtGrade.Text = _Evaluation.Score.ToString();

        }

        private void frmEvaluation_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if(_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _Evaluation.StudentID = clsStudent.Find(cbStudentNames.Text).StudentID;
            _Evaluation.SubjectID = clsSubject.Find(cbSubjectsNames.Text).SubjectID;
            _Evaluation.Score = Convert.ToInt32(txtGrade.Text);

            if(_Evaluation.Save())
            {
                lblStudentEvaluationID.Text = _Evaluation.EvaluationID.ToString();
                lblTitle.Text = "تعديل علي بيانات التقييم";

                MessageBox.Show("تم حفظ التقييمات بنجاح .", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("حدث خطا", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
        }
    }
}
