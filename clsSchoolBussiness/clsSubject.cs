using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsSubject
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public DateTime Date {  get; set; }
        public int TeacherID { get; set; }

        public clsTeacher Teacher;

        public clsSubject()
        {
            this.SubjectID = -1;
            this.SubjectName = "";
            this.Date = DateTime.Now;
            this.TeacherID = -1;

            this.Mode = enMode.AddNew;
        }

        private clsSubject(int SubjectID, string SubjectName, DateTime Date, int TeacherID)
        {
            this.SubjectID = SubjectID;
            this.SubjectName = SubjectName;
            this.Date = Date;
            this.TeacherID = clsTeacher.Find(TeacherID).TeacherID;

            this.Teacher = clsTeacher.Find(TeacherID);
            this.Mode = enMode.Update;
        }

        private bool _AddNewSubject()
        {
            this.SubjectID = clsSubjectData.AddNewSubject(this.SubjectName, this.Date, this.TeacherID);

            return (this.SubjectID != -1);
        }

        private bool _UpdateSubject()
        {
            return clsSubjectData.UpdateSubject(this.SubjectID, this.SubjectName, this.Date, this.TeacherID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSubject())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateSubject();

                default:
                    return false;
            }
        }

        public static DataTable GetAllSubjects()
        {
            return clsSubjectData.GetAllSubjects();
        }

        public static bool DeleteSubject(int SubjectID)
        {
            return clsSubjectData.DeleteSubject(SubjectID);
        }

        public static clsSubject Find(int SubjectID)
        {
            string SubjectName = "";
            int TeacherID = 0;
            DateTime Date = DateTime.Now;

            bool IsFound =clsSubjectData.GetSubjectInfoByID(SubjectID , ref  SubjectName, ref Date, ref TeacherID);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSubject(SubjectID, SubjectName, Date, TeacherID);
            }
            else
            {
                return null;
            }
        }

        public static clsSubject Find(string SubjectName)
        {
            int TeacherID = 0, SubjectID = 0;
            DateTime Date = DateTime.Now;

            bool IsFound = clsSubjectData.GetSubjectInfoBySubjectname(SubjectName, ref SubjectID, ref Date, ref TeacherID);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSubject(SubjectID, SubjectName, Date, TeacherID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllSubjectsName()
        {
            return clsSubjectData.GetAllSubjectsName();
        }

    }
}
