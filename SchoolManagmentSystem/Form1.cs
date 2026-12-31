
using SchoolManagmentSystem.frmMSC;
using SchoolManagmentSystem.Login;
using SchoolManagmentSystem.School_Subjects;
using SchoolManagmentSystem.Students;
using SchoolManagmentSystem.Teacher;
using System;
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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();    
        }

        private void OpenFormInMDIMaximized(Form form)
        {
            // إغلاق كل الفورمات المفتوحة داخل الـ MDI
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            frmMoreInfo frm = new frmMoreInfo();
            frm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.ShowDialog(this);
        }

        frmListStudent ListStudent;
        private void button4_Click(object sender, EventArgs e)
        {
           ListStudent = new frmListStudent();
            OpenFormInMDIMaximized(ListStudent);
        }

        frmListSchoolSubject ListSchoolSubject;
        private void button5_Click(object sender, EventArgs e)
        {
            ListSchoolSubject = new frmListSchoolSubject();
            OpenFormInMDIMaximized(ListSchoolSubject);
        }

        frmManagePaymentsStudents ManagePaymentsStudents;
        private void button3_Click(object sender, EventArgs e)
        {
           ManagePaymentsStudents  = new frmManagePaymentsStudents();
           OpenFormInMDIMaximized(ManagePaymentsStudents);
        }

        frmListTeacher ListTeacher;
        private void button6_Click(object sender, EventArgs e)
        {
           ListTeacher = new frmListTeacher();
           OpenFormInMDIMaximized(ListTeacher);
        }

        private frmMain Main;
        private void button1_Click(object sender, EventArgs e)
        {
            Main = new frmMain();
            OpenFormInMDIMaximized(Main);
        }

        private frmStatestic Statestic;
        private void button2_Click(object sender, EventArgs e)
        {
            Statestic = new frmStatestic();
            OpenFormInMDIMaximized(Statestic);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
