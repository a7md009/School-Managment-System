using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsSchoolExpenses
    {
        public int SchoolExpensesID { get; set; }
        public string Type { get; set; }
        public int Fees { get; set; }
        public string Notes { get; set; }

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsSchoolExpenses()
        {
            this.SchoolExpensesID = 0;
            this.Type = "";
            this.Fees = 0;
            this.Notes = "";

            Mode = enMode.AddNew;
        }

        private clsSchoolExpenses(int SchoolExpensesID, string Type, int Fees, string Notes)
        {
            this.SchoolExpensesID = SchoolExpensesID;
            this.Type = Type;
            this.Fees = Fees;
            this.Notes = Notes;

            Mode = enMode.Update;
        }

        private bool _AddNewSchoolExpenses()
        {
            this.SchoolExpensesID = clsSchoolExpensesData.AddNewSchoolExpenses(this.Type, this.Fees, this.Notes);


            return (this.SchoolExpensesID != -1);                                        
        }                                                                       

        private bool _UpdateSchoolExpenses()
        {
            return clsSchoolExpensesData.UpdateSchoolExpenses(this.SchoolExpensesID, this.Type, this.Fees, this.Notes);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSchoolExpenses())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateSchoolExpenses();

                default:
                    return false;
            }
        }

        public static DataTable GetAllSchoolExpenses()
        {
            return clsSchoolExpensesData.GetAllSchoolExpenses();
        }

        public static bool DeleteSchoolExpenses(int SchoolExpensesID)
        {
            return clsSchoolExpensesData.DeleteSchoolExpenses(SchoolExpensesID);
        }

        public static clsSchoolExpenses Find(int SchoolExpensesID)
        {
            int Fees = 0;
            string Type = "", Notes = "";

            bool IsFound = clsSchoolExpensesData.GetSchoolExpensesInfoByID(SchoolExpensesID, ref Type, ref Fees, ref Notes);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSchoolExpenses(SchoolExpensesID, Type, Fees, Notes);
            }
            else
            {
                return null;
            }

        }

    }
}
