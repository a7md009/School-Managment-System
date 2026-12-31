using clsSchoolBussiness;
using System;
using System.Collections;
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
    public partial class frmAddUpdateStudents : Form
    {
        private int _StudentID = -1;
        clsStudent _Student;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;


        public frmAddUpdateStudents()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateStudents(int StudentID)
        {
            InitializeComponent();

            _StudentID = StudentID;
            _Mode = enMode.Update;
        }

        private void _FillGenderTypeInComboBox()
        {

            DataTable dtGender = clsSex.GetAllSexTypes();

            foreach (DataRow row in dtGender.Rows)
            {
                cbGender.Items.Add(row["SexType"].ToString());
            }

        }

        private void _FillSectionTypeInComboBox()
        {

            DataTable dtSection = clsSection.GetAllSections();

            foreach (DataRow row in dtSection.Rows)
            {
                cbSection.Items.Add(row["SectionName"].ToString());
            }

        }

        private void _FillStageTypeInComboBox()
        {

            DataTable dtStage = clsStage.GetAllStages();

            foreach (DataRow row in dtStage.Rows)
            {
                cbStage.Items.Add(row["StageName"].ToString());
            }

        }

        private void _FillDivisionTypeInComboBox()
        {

            DataTable dtDivision = clsDivision.GetAllDivisions();

            foreach (DataRow row in dtDivision.Rows)
            {
                cbDivision.Items.Add(row["DivisionName"].ToString());
            }

        }


        private void _ResetDefaultValues()
        {
            _FillGenderTypeInComboBox();
            _FillSectionTypeInComboBox();
            _FillStageTypeInComboBox();
            _FillDivisionTypeInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "اضافه طالب جديد";
                _Student = new clsStudent();
            }
            else
            {
                lblTitle.Text = "تعديل علي بيانات طالب";
            }


            txtName.Text = "";
            dtpDateOfBirth.Text = DateTime.Now.ToString();

        }

        private void _LoadData()
        {
            _Student = clsStudent.Find(_StudentID);

            if (_Student == null)
            {
                MessageBox.Show("No Student With ID = " + _StudentID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }
            lblStudentID.Text = _Student.StudentID.ToString();
            txtName.Text = _Student.StudentName;
            dtpDateOfBirth.Text=_Student.YearOfBearth.ToString();
            cbGender.SelectedIndex = cbGender.FindString(_Student.Sex.SexType);
            cbSection.SelectedIndex = cbSection.FindString(_Student.Section.SectionName);
            cbStage.SelectedIndex = cbStage.FindString(_Student.Stage.StageName);
            cbDivision.SelectedIndex = cbDivision.FindString(_Student.Division.DivisionName);

        }

        private void frmAddUpdateStudents_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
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

            int SexID = clsSex.Find(cbGender.Text).SexID;
            int SectionID = clsSection.Find(cbSection.Text).SectionID;
            int DivisionID = clsDivision.Find(cbDivision.Text).DivisionID;
            int StageID = clsStage.Find(cbStage.Text).StageID;

            _Student.StudentName= txtName.Text;
            _Student.SexID = SexID;
            _Student.YearOfBearth = dtpDateOfBirth.Value;
            _Student.SectionID = SectionID;
            _Student.StageID = StageID;
            _Student.DivisionID = DivisionID;

            if(_Mode == enMode.AddNew)
            {
                _Student.Payment1 = 5000;
                _Student.Payment2 = 5000;
                _Student.PaymentInfoID = 2;
            }

            if(_Student.Save())
            {
                lblStudentID.Text = _Student.StudentID.ToString();

                _Mode = enMode.Update;
                lblTitle.Text = "تعديل علي بيانات طالب";

                MessageBox.Show("تم حفظ البيانات بنجاح .", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("حدث خطا", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }    
        }
    }
}
