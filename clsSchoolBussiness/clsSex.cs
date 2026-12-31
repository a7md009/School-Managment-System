using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsSex
    {
        public int SexID { get; set; }
        public string SexType { get; set; }

        public clsSex()
        {
            SexID = -1;
            SexType = "";

        }

        private clsSex(int SexID, string SexType)
        {
            this.SexID = SexID;
            this.SexType = SexType;
        }

        public static DataTable GetAllSexTypes()
        {
            return clsSexData.GetAllSexs();
        }

        public static clsSex Find(int SexID)
        {
            string SexType = "";


            bool IsFound = clsSexData.GetSexInfoByID(SexID, ref SexType);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSex(SexID, SexType);
            }
            else
            {
                return null;
            }

        }

        public static clsSex Find(string SexType)
        {
            int SexID = -1;


            bool IsFound = clsSexData.GetSexInfoBySexType(ref SexID,  SexType);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSex(SexID, SexType);
            }
            else
            {
                return null;
            }

        }
    }
}
