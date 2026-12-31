using SchoolManagmentSystem.Evaluation;
using SchoolManagmentSystem.School_Expenses;
using SchoolManagmentSystem.School_Subjects;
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
    public partial class frmMoreInfo : Form
    {
        public frmMoreInfo()
        {
            InitializeComponent();
        }

        private void btnUserInfo_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers();
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmTeachersSalaries frm = new frmTeachersSalaries();
            frm.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmListEvaluation frm = new frmListEvaluation();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmListExpenses frm = new frmListExpenses();
            frm.ShowDialog();
        }
    }
}
