using clsShoolDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace clsSchoolBussiness
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int UserID;
        public string UserName;
        public string Password;
        public bool Permission;

        public clsUser() 
        { 
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.Permission = false;

            Mode = enMode.AddNew;
        }

        private clsUser(int UserID, string UserName, string Password, bool Permission)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.Password = Password;
            this.Permission = Permission;

            Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.UserName, this.Password, this.Permission);
            
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.UserName, this.Password, this.Permission);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateUser();

                default:
                    return false;
            }
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static clsUser FindByUserID(int UserID)
        {

            string UserName = "", Password = "";
            bool Permission = false;

            bool IsFound = clsUserData.GetUserInfoByUserID(UserID , ref UserName, ref Password, ref Permission);

            if (IsFound)
            {
                //we return new object of that User with the right data

                return new clsUser(UserID, UserName, Password, Permission);
            }
            else
            {
                return null;
            }

        }

        public static clsUser FindByUserNameAndPassword(string UserName , string Password)
        {

            int UserID = -1;
            bool Permission = false;

            bool IsFound = clsUserData.GetUserInfoByUserNameAndPassword(ref UserID, UserName, Password, ref Permission);

            if (IsFound)
            {
                //we return new object of that User with the right data

                return new clsUser(UserID, UserName, Password, Permission);
            }
            else
            {
                return null;
            }

        }

       
    }
}
