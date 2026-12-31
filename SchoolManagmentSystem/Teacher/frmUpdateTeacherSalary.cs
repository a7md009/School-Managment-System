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
    public partial class frmUpdateTeacherSalary : Form
    {
        private int _TeacherID = -1;
        clsTeacher _Teacher;

        public frmUpdateTeacherSalary(int TeacherID)
        {
            InitializeComponent();

            _TeacherID = TeacherID;

         
        }

        private void _ResetDefaultValues()
        {

            lblTeacherID.Text = "[????]";
            lblTeacherName.Text = "[????]";
            txtSalary.Text = "";
            txtAmountOfAllocation.Text = "";
            txtAmountOfAllocation.Text = "";

        }

        private void _LoadData()
        {
            _Teacher = clsTeacher.Find(_TeacherID);

            if (_Teacher == null)
            {
                MessageBox.Show("No Task With ID = " + _TeacherID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            lblTeacherID.Text = _Teacher.TeacherID.ToString();
            lblTeacherName.Text = _Teacher.TeacherName.ToString();
            txtSalary.Text = _Teacher.Salary.ToString();
            txtAmountOfAllocation.Text = _Teacher.AmountOfAllocation.ToString();
            txtTotalSalary.Text = _Teacher.TotalSalary.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Teacher.Salary = int.Parse(txtSalary.Text);
            _Teacher.AmountOfAllocation = int.Parse(txtAmountOfAllocation.Text);
            _Teacher.TotalSalary = int.Parse(txtTotalSalary.Text);

            if(_Teacher.UpdateTeacherSalaries())
            {
                MessageBox.Show("تم تحديث الرواتب بنجاح.");
            }
            else
            {
                MessageBox.Show("فشل في تحديث الرواتب.");
            }
        }

        private void frmUpdateTeacherSalary_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
    }
}
