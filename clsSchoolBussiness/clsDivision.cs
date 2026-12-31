using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsDivision
    {
        public int DivisionID { get; set; }
        public string DivisionName { get; set; }

        public clsDivision()
        {
            DivisionID = -1;
            DivisionName = "";

        }

        private clsDivision(int DivisionID, string DivisionName)
        {
            this.DivisionID = DivisionID;
            this.DivisionName = DivisionName;
        }

        public static DataTable GetAllDivisions()
        {
            return clsDivisionData.GetAllDivisions();
        }

        public static clsDivision Find(int DivisionID)
        {
            string DivisionName = "";


            bool IsFound = clsDivisionData.GetDivisionInfoByID(DivisionID, ref DivisionName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsDivision(DivisionID, DivisionName);
            }
            else
            {
                return null;
            }

        }

        public static clsDivision Find(string DivisionName)
        {
            int DivisionID = -1;


            bool IsFound = clsDivisionData.GetDivisionInfoByDivisionName(ref DivisionID,  DivisionName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsDivision(DivisionID, DivisionName);
            }
            else
            {
                return null;
            }

        }
    }
}
