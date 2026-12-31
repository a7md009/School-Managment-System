using clsSchoolBussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolManagmentSystem.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click_1(object sender, EventArgs e)
        {
            string UserName = txtUserName.Text.Trim();
            string Password = txtPassord.Text.Trim();  // تأكد من أنك كتبت اسم الـ textbox بشكل صحيح (not "txtPassord")

            // البحث عن المستخدم باستخدام الاسم وكلمة المرور
            clsUser User = clsUser.FindByUserNameAndPassword(UserName, Password);

            if (User == null)
            {
                // إذا لم يتم العثور على المستخدم
                MessageBox.Show("خطأ: لم يتم العثور على المستخدم أو كلمة المرور غير صحيحة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;  // إضافة return لمنع تنفيذ الكود بعد ذلك
            }

            if (User.Permission == false)
            {
                // إذا كانت صلاحيات المستخدم غير صحيحة
                MessageBox.Show("خطأ: لا تملك الصلاحيات المطلوبة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;  // إضافة return هنا أيضًا لمنع استمرار الكود
            }
            else
            {
                // إذا كان المستخدم موجود وصلاحياته صحيحة
                Form1 frm = new Form1();

                // فتح النموذج Form1
                frm.Show();

                // إغلاق نافذة الـ Login بعد فتح Form1
                this.Hide();  // إخفاء نافذة الـ Login بدلاً من إغلاقها

                // الآن يمكن إغلاق نافذة الـ Login إذا كان ذلك ضروريًا بعد إغلاق `Form1`
                frm.FormClosed += (s, args) => this.Close();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
