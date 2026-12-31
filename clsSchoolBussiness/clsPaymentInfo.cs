using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsPaymentInfo
    {
        public int PaymentInfoID { get; set; }
        public string PaymentStatus { get; set; }

        public clsPaymentInfo()
        {
            PaymentInfoID = -1;
            PaymentStatus = "";

        }

        private clsPaymentInfo(int PaymentInfoID, string PaymentStatus)
        {
            this.PaymentInfoID = PaymentInfoID;
            this.PaymentStatus = PaymentStatus;
        }

        public static DataTable GetAllPaymentInfo()
        {
            return clsPaymentInfoData.GetAllPaymentInfo();
        }

        public static clsPaymentInfo Find(int PaymentInfoID)
        {
            string PaymentStatus = "";


            bool IsFound = clsPaymentInfoData.GetPaymentInfoByID(PaymentInfoID, ref PaymentStatus);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsPaymentInfo(PaymentInfoID, PaymentStatus);
            }
            else
            {
                return null;
            }

        }

        public static clsPaymentInfo Find(string PaymentStatus)
        {
            int PaymentInfoID = -1;


            bool IsFound = clsPaymentInfoData.GetPaymentInfoByPaymentStatus(ref PaymentInfoID, PaymentStatus);

            if (IsFound)
            {
                //we return new object of that Task with the right data

                return new clsPaymentInfo(PaymentInfoID, PaymentStatus);
            }
            else
            {
                return null;
            }

        }
    }
}
