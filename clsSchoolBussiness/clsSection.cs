using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsSection
    {
        public int SectionID { get; set; }
        public string SectionName { get; set; }

        public clsSection()
        {
            SectionID = -1;
            SectionName = "";

        }

        private clsSection(int SectionID, string SectionName)
        {
            this.SectionID = SectionID;
            this.SectionName = SectionName;
        }

        public static DataTable GetAllSections()
        {
            return clsSectionData.GetAllSections();
        }

        public static clsSection Find(int SectionID)
        {
            string SectionName = "";


            bool IsFound = clsSectionData.GetSectionInfoByID(SectionID, ref SectionName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSection(SectionID, SectionName);
            }
            else
            {
                return null;
            }

        }

        public static clsSection Find(string SectionName)
        {
            int SectionID = -1;


            bool IsFound = clsSectionData.GetSectionInfoName(ref SectionID, SectionName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsSection(SectionID, SectionName);
            }
            else
            {
                return null;
            }

        }
    }
}
