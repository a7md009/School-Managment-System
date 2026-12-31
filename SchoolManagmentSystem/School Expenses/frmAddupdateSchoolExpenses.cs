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

namespace SchoolManagmentSystem.School_Expenses
{
    public partial class frmAddupdateSchoolExpenses : Form
    {
        private int _SchoolExpensesID = -1;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        clsSchoolExpenses _SchoolExpenses;

        public frmAddupdateSchoolExpenses()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddupdateSchoolExpenses(int SchoolExpensesID)
        {
            InitializeComponent();

            _SchoolExpensesID = SchoolExpensesID;
            _Mode = enMode.Update;
        }

        private void _ResetDefaultValues()
        {

            if(_Mode == enMode.AddNew)
            {

                lblTitle.Text = "اضافه المصروفات المدرسيه ";

                _SchoolExpenses = new clsSchoolExpenses();
            }
            else
            {
                lblTitle.Text = "التعديل علي المصروفات المدرسيه ";

            }
            lblSchollExpensesID.Text = "[????]";
            txtType.Text = string.Empty;
            txtMoneyPaid.Text = string.Empty;
            txtNotes.Text = string.Empty;

        }

        private void _LoadData()
        {
            _SchoolExpenses = clsSchoolExpenses.Find(_SchoolExpensesID);

            if (_SchoolExpenses == null)
            {
                MessageBox.Show("No SchoolExpensesID With ID = " + _SchoolExpensesID + MessageBoxButtons.OK + MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            lblSchollExpensesID.Text = _SchoolExpenses.SchoolExpensesID.ToString();
            txtType.Text = _SchoolExpenses.Type.ToString();
            txtMoneyPaid.Text = _SchoolExpenses.Fees.ToString();
            txtNotes.Text = _SchoolExpenses.Notes.ToString();

        }

        private void frmAddupdateSchoolExpenses_Load(object sender, EventArgs e)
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

            _SchoolExpenses.Type = txtType.Text;
            _SchoolExpenses.Fees = Convert.ToInt32(txtMoneyPaid.Text);
            _SchoolExpenses.Notes = txtNotes.Text;

            if(_SchoolExpenses.Save())
            {
                lblTitle.Text = "التعديل علي المصروفات المدرسيه";
                lblSchollExpensesID.Text = _SchoolExpenses.SchoolExpensesID.ToString();

                MessageBox.Show("تم حفظ المصروفات المدرسيه بنجاح .", "تم الحفظ", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("حدث خطا", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }

        }
    }
}
