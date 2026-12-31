using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsStatestics
    {
        public static int GetTotalNumberOfStudents()
        {
            return clsStatesticsData.GetTotalNumberOfStudents();
        }

        public static int GetTotalNumberOfTeachers()
        {
            return clsStatesticsData.GetTotalNumberOfTeachers();
        }

        public static int GetTotalNumberOfSubjects()
        {
            return clsStatesticsData.GetTotalNumberOfSubjects();
        }

        public static int GetTotalSumOfSalaries()
        {
            return clsStatesticsData.GetTotalSumOfSalaries();
        }
    }
}
