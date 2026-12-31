using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsStudent
    {
        public int StudentID { set; get; }
        public string StudentName { set; get; }
        public int SexID { set; get; }
        public DateTime YearOfBearth { set; get; }
        public int SectionID { set; get; }
        public int StageID { set; get; }
        public int DivisionID { set; get; }
        public int Payment1 { set; get; }
        public int Payment2 { set; get; }
        public int PaymentInfoID { set; get; }

        public clsSex Sex;
        public clsSection Section;
        public clsStage Stage;
        public clsDivision Division;
        public clsPaymentInfo PaymentInfo;
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;


        public clsStudent()
        {
            this.StudentID = -1;
            this.StudentName = string.Empty;
            this.SexID = 0;
            this.YearOfBearth = DateTime.MinValue;
            this.SectionID = 0;
            this.StageID = 0;
            this.DivisionID = 0;
            this.Payment1 = 0;
            this.Payment2 = 0;
            this.PaymentInfoID = 0;

            Mode = enMode.AddNew;
        }

        private clsStudent(int StudentID, string StudentName, int SexID, DateTime YearOfBearth,
            int SectionID, int StageID, int DivisionID, int Payment1 , int Payment2, int PaymentInfoID)
        {
            this.StudentID = StudentID;
            this.StudentName = StudentName;
            this.SexID = clsSex.Find(SexID).SexID;
            this.YearOfBearth = YearOfBearth;
            this.SectionID = clsSection.Find(SectionID).SectionID;
            this.StageID = clsStage.Find(StageID).StageID;
            this.DivisionID = clsDivision.Find(DivisionID).DivisionID;
            this.Payment1 = Payment1;
            this.Payment2 = Payment2;
            this.PaymentInfoID = clsPaymentInfo.Find(PaymentInfoID).PaymentInfoID;

            Sex = clsSex.Find(SexID);
            Section = clsSection.Find(SectionID);
            Stage = clsStage.Find(StageID);
            Division = clsDivision.Find(DivisionID);

            Mode = enMode.Update;
        }

        private bool _AddNewStudentInfo()
        {
            this.StudentID = clsStudentData.AddNewStudent(this.StudentName, this.SexID, this.YearOfBearth,
             this.SectionID, this.StageID, this.DivisionID, this.Payment1, this.Payment2, this.PaymentInfoID);

            return (this.StudentID != -1);
        }

        private bool _UpdateStudentInfo()
        {
            return clsStudentData.UpdateStudentInfo(this.StudentID, this.StudentName, this.SexID, this.YearOfBearth,
             this.SectionID, this.StageID, this.DivisionID, this.Payment1, this.Payment2, this.PaymentInfoID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewStudentInfo())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateStudentInfo();

                default:
                    return false;
            }
        }

        public static DataTable GetAllStudentInfo()
        {
            return clsStudentData.GetAllStudentsInfo();
        }

        public static bool DeleteStudent(int StudentID)
        {
            return clsStudentData.DeleteStudent(StudentID);
        }

        public static clsStudent Find(int StudentID)
        {
            int SexID = 0, SectionID = 0, StageID = 0, DivisionID = 0, Payment1 = 0,
                Payment2 = 0, PaymentInfoID = 0;
            string StudentName = "";
            DateTime YearOfBearth = DateTime.MinValue;


            bool IsFound = clsStudentData.GetStudentInfoByID(StudentID, ref StudentName, ref SexID, ref YearOfBearth, ref SectionID,
           ref StageID, ref DivisionID, ref Payment1, ref Payment2, ref PaymentInfoID);


            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsStudent(StudentID, StudentName, SexID, YearOfBearth,
                       SectionID, StageID, DivisionID, Payment1, Payment2, PaymentInfoID);
            }
            else
            {
                return null;
            }

        }

        public static DataTable GetPayment1Payment2ForStudents()
        {
            return clsStudentData.GetPayment1Payment2ForStudents();
        }

        public static bool UpdateStudentPaymentInfoToPaid(int StudentID)
        {
            return clsStudentData.UpdateStudentPaymentInfoToPaid(StudentID);
        }

        public static DataTable GetAllStudentsName()
        {
            return clsStudentData.GetAllStudentsName();
        }

        public static clsStudent Find(string StudentName)
        {
            int SexID = 0, SectionID = 0, StageID = 0, DivisionID = 0, Payment1 = 0,
                Payment2 = 0, PaymentInfoID = 0, StudentID = 0;
            DateTime YearOfBearth = DateTime.MinValue;


            bool IsFound = clsStudentData.GetStudentInfoName(StudentName, ref StudentID, ref SexID, ref YearOfBearth, ref SectionID,
           ref StageID, ref DivisionID, ref Payment1, ref Payment2, ref PaymentInfoID);


            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsStudent(StudentID, StudentName, SexID, YearOfBearth,
                       SectionID, StageID, DivisionID, Payment1, Payment2, PaymentInfoID);
            }
            else
            {
                return null;
            }

        }
    }
}
