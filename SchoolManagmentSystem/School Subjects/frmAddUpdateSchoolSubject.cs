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
    public partial class frmAddUpdateSchoolSubject : Form
    {
        private int _SubjectID = -1;

        clsSubject _Subject;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        public frmAddUpdateSchoolSubject()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateSchoolSubject(int SubjectID)
        {
            InitializeComponent();

            _SubjectID = SubjectID;
            _Mode = enMode.Update;
        }

        private void _FillTeachersNameInComboBox()
        {

            DataTable dtTeachersName = clsTeacher.GetAllteachersName();

            foreach (DataRow row in dtTeachersName.Rows)
            {
                cbTeachersName.Items.Add(row["TeacherName"].ToString());
            }

        }

        private void _ResetDefaultValues()
        {
            _FillTeachersNameInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblSubjecttitle.Text = "اضافه ماده جديده";
                _Subject = new clsSubject();
            }
            else
            {
                lblSubjecttitle.Text = "تعديل علي ماده ";
            }

            lblSubjectID.Text = "[????]";
            txtSubjectName.Text = "";
            dtpSubjectDate.Value = DateTime.Now;

        }

        private void _LoadData()
        {
            _Subject = clsSubject.Find(_SubjectID);

            if( _Subject == null ) 
            {
                MessageBox.Show("No Subject With ID = " + _SubjectID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;

            }

            lblSubjectID.Text = _Subject.SubjectID.ToString();
            txtSubjectName.Text = _Subject.SubjectName;
            dtpSubjectDate.Value = _Subject.Date;
            cbTeachersName.SelectedIndex = cbTeachersName.FindString(_Subject.Teacher.TeacherName);
        }

        private void frmAddUpdateSchoolSubject_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnsaveSubject_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _Subject.SubjectName= txtSubjectName.Text;
            _Subject.Date = dtpSubjectDate.Value;
            _Subject.TeacherID = clsTeacher.Find(cbTeachersName.Text).TeacherID;

            if(_Subject.Save())
            {
                lblSubjectID.Text= _Subject.SubjectID.ToString();

                _Mode = enMode.Update;
                lblSubjecttitle.Text = "تعديل علي ماده";

                MessageBox.Show("تم حفظ بيانات الماده بنجاح", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("حدث خطأ لم يتم الحفظ", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


        }


    }    
}
