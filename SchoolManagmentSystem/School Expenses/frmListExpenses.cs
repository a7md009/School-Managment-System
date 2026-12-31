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

namespace SchoolManagmentSystem.School_Expenses
{
    public partial class frmListExpenses : Form
    {
        private static DataTable _dtAllSchoolExpenses = clsSchoolExpenses.GetAllSchoolExpenses();

        private DataTable _dtSchoolExpenses = _dtAllSchoolExpenses.DefaultView.ToTable(false, "SchoolExpensesID", "Type",
            "Fees", "Notes");

        public frmListExpenses()
        {
            InitializeComponent();
        }

        private void _RefreshStudentlList()
        {
            _dtAllSchoolExpenses = clsSchoolExpenses.GetAllSchoolExpenses();
            _dtSchoolExpenses = _dtAllSchoolExpenses.DefaultView.ToTable(false, "SchoolExpensesID", "Type", "Fees", "Notes");
            dgvSchoolExpenses.DataSource = _dtSchoolExpenses;
        }

        private void _LoadStudentInfoTable()
        {
            dgvSchoolExpenses.DataSource = _dtSchoolExpenses;

            if (dgvSchoolExpenses.Rows.Count > 0)
            {
                dgvSchoolExpenses.Columns[0].HeaderText = "SchoolExpensesID";
                dgvSchoolExpenses.Columns[0].Width = 110;

                dgvSchoolExpenses.Columns[1].HeaderText = "Type";
                dgvSchoolExpenses.Columns[1].Width = 110;

                dgvSchoolExpenses.Columns[2].HeaderText = "Fees";
                dgvSchoolExpenses.Columns[2].Width = 110;

                dgvSchoolExpenses.Columns[3].HeaderText = "Notes";
                dgvSchoolExpenses.Columns[3].Width = 110;

 

            }
        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            frmAddupdateSchoolExpenses frm = new frmAddupdateSchoolExpenses();
            frm.ShowDialog();

            _RefreshStudentlList();
        }

        private void btnUpdateTeacher_Click(object sender, EventArgs e)
        {
            int SchoolExpensesID = Convert.ToInt32(dgvSchoolExpenses.SelectedRows[0].Cells[0].Value);


            frmAddupdateSchoolExpenses frm = new frmAddupdateSchoolExpenses(SchoolExpensesID);
            frm.ShowDialog();

            _RefreshStudentlList();
        }

        private void btnDeleteTeacher_Click(object sender, EventArgs e)
        {
            int SchoolExpensesID = Convert.ToInt32(dgvSchoolExpenses.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا المصروف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsSchoolExpenses.DeleteSchoolExpenses(SchoolExpensesID))
                    MessageBox.Show("تم حذف المصروف بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("حدث خطأ: لم يتم الحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            _RefreshStudentlList();
        }

        private void frmListExpenses_Load(object sender, EventArgs e)
        {
            _LoadStudentInfoTable();
        }
    }
}
