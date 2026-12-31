using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public  class clsEvaluation
    {
        public int EvaluationID { get; set; }
        public int StudentID { get; set; }
        public int SubjectID { get; set; }
        public int Score { get; set; }

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsStudent Student;
        public clsSubject Subject;

        public clsEvaluation()
        {
            this.EvaluationID = 0;
            this.StudentID = 0;
            this.SubjectID = 0;
            this.Score = 0;

            Mode = enMode.AddNew;
        }

        private clsEvaluation(int EvaluationID, int StudentID, int SubjectID, int Score)
        {
            this.EvaluationID = EvaluationID;
            this.StudentID = StudentID;
            this.SubjectID = SubjectID;
            this.Score = Score;

            Mode = enMode.Update;

            Student = clsStudent.Find(StudentID);
            Subject = clsSubject.Find(SubjectID);
        }

        private bool _AddNewEvaluation()
        {
            this.EvaluationID = clsEvaluationData.AddNewEvaluation(this.StudentID, this.SubjectID, this.Score);

            return (this.EvaluationID != -1);
        }

        private bool _UpdateEvaluation()
        {
            return clsEvaluationData.UpdateEvaluation(this.EvaluationID, this.StudentID, this.SubjectID, this.Score);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewEvaluation())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateEvaluation();

                default:
                    return false;
            }
        }

        public static DataTable GetAllTask()
        {
            return clsEvaluationData.GetAllEvaluations();
        }

        public static bool DeleteEvaluation(int EvaluationID)
        {
            return clsEvaluationData.DeleteEvaluation(EvaluationID);
        }

        public static clsEvaluation Find(int EvaluationID)
        {
            int StudentID = 0, SubjectID = 0, Score = 0;

            bool IsFound = clsEvaluationData.GetEvaluationInfoByID(EvaluationID, ref StudentID, ref SubjectID, ref Score);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsEvaluation(EvaluationID, StudentID, SubjectID, Score);
            }
            else
            {
                return null;
            }

        }
    }
}
