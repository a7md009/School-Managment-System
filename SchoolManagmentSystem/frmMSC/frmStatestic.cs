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

namespace SchoolManagmentSystem.frmMSC
{
    public partial class frmStatestic : Form
    {
        public frmStatestic()
        {
            InitializeComponent();
        }

        private void _LoadInfo()
        {
            int NumOfStudents = clsStatestics.GetTotalNumberOfStudents();
            int NumOfTeachers = clsStatestics.GetTotalNumberOfTeachers();
            int SumOfSalaries = clsStatestics.GetTotalSumOfSalaries();
            int NumOfSubjects = clsStatestics.GetTotalNumberOfSubjects();

            lblNumOfStudents.Text = NumOfStudents.ToString();
            lblNumOfTeachers.Text = NumOfTeachers.ToString();
            lblSumOfSalariesOfTeachers.Text = SumOfSalaries.ToString();
            lblNumOfSubjects.Text = NumOfSubjects.ToString();            

        }

        private void frmStatestic_Load(object sender, EventArgs e)
        {
            _LoadInfo();
        }
    }
}
