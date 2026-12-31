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

namespace SchoolManagmentSystem
{
    public partial class frmAddUpdateTeacher : Form
    {
        private int _TeacherID = -1;
        clsTeacher _Teacher;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;


        public frmAddUpdateTeacher()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateTeacher(int TeacherID)
        {
            InitializeComponent();

            _TeacherID = TeacherID;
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

        private void _ResetDefaultValues()
        {

            _FillGenderTypeInComboBox();

            if (_Mode == enMode.AddNew )
            {
                lblTeacherTitle.Text = "اضافه معلم جديد";
                _Teacher = new clsTeacher();
            }
            else
            {
                lblTeacherTitle.Text = "تعديل علي معلم";
            }

            lblTeacherID.Text = "[????]";
            txtTeacherName.Text = "";
            txtAddress.Text = "";
            txtPhoneNumber.Text = "";
            dtpDateOfBirth.Value = DateTime.Now;
            txtEmail.Text = "";
            txtDegree.Text = "";
        }

        private void _LoadInfo()
        {
            _Teacher = clsTeacher.Find(_TeacherID);

            if (_Teacher == null)
            {
                MessageBox.Show("No Task With ID = " + _TeacherID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            lblTeacherID.Text = _Teacher.TeacherID.ToString();
            txtTeacherName.Text = _Teacher.TeacherName;
            txtAddress.Text = _Teacher.Address;
            txtPhoneNumber.Text = _Teacher.PhoneNumber.ToString();
            cbGender.SelectedIndex = 0;
            dtpDateOfBirth.Value = _Teacher.DateOfBirth;
            txtEmail.Text = _Teacher.Gmail;
            txtDegree.Text = _Teacher.Degree;

        }

        private void frmAddUpdateTeacher_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadInfo();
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

            _Teacher.TeacherName = txtTeacherName.Text;
            _Teacher.Address = txtTeacherName.Text;
            _Teacher.PhoneNumber = int.Parse(txtPhoneNumber.Text);
            _Teacher.SexID = clsSex.Find(cbGender.Text).SexID;
            _Teacher.DateOfBirth = dtpDateOfBirth.Value;
            _Teacher.Gmail = txtEmail.Text;
            _Teacher.Degree = txtDegree.Text;

            if(_Mode == enMode.AddNew)
            {
                _Teacher.Salary = 5000;
                _Teacher.AmountOfAllocation = 10;
                _Teacher.TotalSalary = 9000;
            }

            if(_Teacher.Save())
            {
                lblTeacherID.Text = _Teacher.TeacherID.ToString();

                lblTeacherTitle.Text = "تعديل علي معلم";
                _Mode = enMode.Update;

                MessageBox.Show("تم حفظ بيانات المعلم بنجاح", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("حدث خطأ لم يتم الحفظ", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
        }
    }
}
