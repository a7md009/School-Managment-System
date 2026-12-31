using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsStage
    {
        public int StageID { get; set; }
        public string StageName { get; set; }

        public clsStage()
        {
            StageID = -1;
            StageName = "";

        }

        private clsStage(int StageID, string StageName)
        {
            this.StageID = StageID;
            this.StageName = StageName;
        }

        public static DataTable GetAllStages()
        {
            return clsStageData.GetAllStages();
        }

        public static clsStage Find(int StageID)
        {
            string StageName = "";


            bool IsFound = clsStageData.GetStageInfoByID(StageID, ref StageName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsStage(StageID, StageName);
            }
            else
            {
                return null;
            }

        }

        public static clsStage Find(string StageName)
        {
            int StageID = -1;


            bool IsFound = clsStageData.GetStageInfoByName(ref StageID, StageName);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsStage(StageID, StageName);
            }
            else
            {
                return null;
            }

        }
    }
}
