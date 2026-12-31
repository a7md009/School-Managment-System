using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsTeacher
    {
        public int TeacherID {  get; set; }
        public string TeacherName {  get; set; }
        public string Address {  get; set; }
        public int PhoneNumber {  get; set; }
        public int SexID {  get; set; }
        public DateTime DateOfBirth {  get; set; }
        public string Gmail {  get; set; }
        public string Degree {  get; set; }
        public int Salary {  get; set; }
        public int AmountOfAllocation {  get; set; }
        public int TotalSalary {  get; set; }

        public clsSex Sex;

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsTeacher() 
        {
            this.TeacherID = -1;
            this.TeacherName = "";
            this.Address = "";
            this.PhoneNumber = 0;
            this.SexID = 0;
            this.DateOfBirth = DateTime.Now;
            this.Gmail = "";
            this.Degree = "";
            this.AmountOfAllocation = 0;
            this.Salary = 0;
            this.TotalSalary = 0;

            this.Mode = enMode.AddNew;
        }  
        

        private clsTeacher(int TeacherID, string TeacherName, string Address, int PhoneNumber,
            int SexID, DateTime DateOfBirth, string Gmail, string Degree, int Salary, int AmountOfAllocation,
            int TotalSalary)
        {
            this.TeacherID = TeacherID;
            this.TeacherName = TeacherName;
            this.Address = Address;
            this.PhoneNumber = PhoneNumber;
            this.SexID = clsSex.Find(SexID).SexID;
            this.DateOfBirth = DateOfBirth;
            this.Gmail = Gmail;
            this.Degree = Degree;
            this.Salary = Salary;
            this.AmountOfAllocation = AmountOfAllocation;
            this.TotalSalary = TotalSalary;

            this.Sex = clsSex.Find(SexID);
            
            this.Mode = enMode.Update;
        }

        private bool _AddNewTeacher()
        {
            this.TeacherID = clsTeacherData.AddNewTeacher(this.TeacherName, this.Address, this.PhoneNumber, this.SexID,
            this.DateOfBirth, this.Gmail, this.Degree, this.Salary, this.AmountOfAllocation, this.TotalSalary);

            return (this.TeacherID != -1);
        }

        private bool _UpdateTeacher()
        {
            return clsTeacherData.UpdateTeacher(this.TeacherID, this.TeacherName, this.Address, this.PhoneNumber, this.SexID,
            this.DateOfBirth, this.Gmail, this.Degree, this.Salary, this.AmountOfAllocation, this.TotalSalary);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTeacher())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateTeacher();

                default:
                    return false;
            }
        }

        public static DataTable GetAllTeachersInfo()
        {
            return clsTeacherData.GetAllteacherInfo();
        }

        public static bool DeleteTeacher(int TeacherID)
        {
            return clsTeacherData.DeleteTeacher(TeacherID);
        }
        public static clsTeacher Find(int TeacherID)
        {
            string TeacherName = "", Address = "", Gmail = "", Degree = "";
            int PhoneNumber = 0, SexID = 0, Salary = 0, AmountOfAllocation = 0, TotalSalary = 0;
            DateTime DateOfBirth = DateTime.Now;


            bool IsFound = clsTeacherData.GetTeacherInfoByID(TeacherID, ref TeacherName, ref Address, ref PhoneNumber
            , ref SexID, ref DateOfBirth, ref Gmail, ref Degree, ref Salary, ref AmountOfAllocation, ref TotalSalary);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsTeacher(TeacherID, TeacherName, Address, PhoneNumber,
             SexID, DateOfBirth, Gmail, Degree, Salary, AmountOfAllocation,
             TotalSalary);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllteachersName()
        {
            return clsTeacherData.GetAllteachersName();
        }

        public static clsTeacher Find(string TeacherName)
        {
            string Address = "", Gmail = "", Degree = "";
            int PhoneNumber = 0, SexID = 0, Salary = 0, AmountOfAllocation = 0, TotalSalary = 0, TeacherID = 0;
            DateTime DateOfBirth = DateTime.Now;


            bool IsFound = clsTeacherData.GetTeacherInfoByName(TeacherName, ref TeacherID, ref Address, ref PhoneNumber
            , ref SexID, ref DateOfBirth, ref Gmail, ref Degree, ref Salary, ref AmountOfAllocation, ref TotalSalary);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsTeacher(TeacherID, TeacherName, Address, PhoneNumber,
             SexID, DateOfBirth, Gmail, Degree, Salary, AmountOfAllocation,
             TotalSalary);
            }
            else
            {
                return null;
            }
        }

        public bool UpdateTeacherSalaries()
        {
            return clsTeacherData.UpdateTeacherSalaries(this.TeacherID, this.Salary, this.AmountOfAllocation, this.TotalSalary);
        }

        public static DataTable GetAllteacherSalaries()
        {
            return clsTeacherData.GetAllteacherSalaries();
        }

    }
}
