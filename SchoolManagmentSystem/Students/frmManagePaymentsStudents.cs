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

namespace SchoolManagmentSystem.Students
{
    public partial class frmManagePaymentsStudents : Form
    {

        private static DataTable _dtAllStudentPaymentInfo = clsStudent.GetPayment1Payment2ForStudents();

        private DataTable _dtStudentPaymentInfo = _dtAllStudentPaymentInfo.DefaultView.ToTable(false, "StudentID", "StudentName",
            "Payment1", "Payment2", "PaymentStatus");


        public frmManagePaymentsStudents()
        {
            InitializeComponent();
        }

        private void _RefreshStudentPaymentList()
        {
            _dtAllStudentPaymentInfo = clsStudent.GetPayment1Payment2ForStudents();
            _dtStudentPaymentInfo = _dtAllStudentPaymentInfo.DefaultView.ToTable(false, "StudentID", "StudentName",
             "Payment1", "Payment2", "PaymentStatus");
            dgvStudentPayments.DataSource = _dtStudentPaymentInfo;

        }

        private void _LoadStudentPaymentInfoTable()
        {
            dgvStudentPayments.DataSource = _dtStudentPaymentInfo;

            if (dgvStudentPayments.Rows.Count > 0)
            {
                dgvStudentPayments.Columns[0].HeaderText = "StudentID";
                dgvStudentPayments.Columns[0].Width = 110;

                dgvStudentPayments.Columns[1].HeaderText = "Student Name";
                dgvStudentPayments.Columns[1].Width = 110;

                dgvStudentPayments.Columns[2].HeaderText = "Pyment1";
                dgvStudentPayments.Columns[2].Width = 110;

                dgvStudentPayments.Columns[3].HeaderText = "Payment2";
                dgvStudentPayments.Columns[3].Width = 110;

                dgvStudentPayments.Columns[3].HeaderText = "PaymentInfo";
                dgvStudentPayments.Columns[3].Width = 110;

            }
        }

        private void frmManagePaymentsStudents_Load(object sender, EventArgs e)
        {
            _LoadStudentPaymentInfoTable();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            int StudentID = Convert.ToInt32(dgvStudentPayments.SelectedRows[0].Cells[0].Value);

            clsStudent Student = clsStudent.Find(StudentID);

            if (dgvStudentPayments.SelectedRows.Count > 0) // تأكد أن هناك صف محدد
            {
                if (Student != null)
                {
                    if (Student.Payment1 != 5000 && Student.Payment2 != 5000 && Student.PaymentInfoID != 2)
                    {
                        MessageBox.Show("الطالب قام بدفع المصروفات بالفعل.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("الطالب غير موجود في قاعدة البيانات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("الرجاء تحديد طالب من القائمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if(clsStudent.UpdateStudentPaymentInfoToPaid(StudentID))
            {
                MessageBox.Show(".تم الدفع بنجاح", "شكرا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(".حدث خطأ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _RefreshStudentPaymentList();
        }

    }
}
