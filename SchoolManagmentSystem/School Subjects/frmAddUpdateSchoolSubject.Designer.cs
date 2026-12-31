namespace SchoolManagmentSystem.School_Subjects
{
    partial class frmAddUpdateSchoolSubject
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSubjecttitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSubjectID = new System.Windows.Forms.Label();
            this.txtSubjectName = new System.Windows.Forms.TextBox();
            this.dtpSubjectDate = new System.Windows.Forms.DateTimePicker();
            this.cbTeachersName = new System.Windows.Forms.ComboBox();
            this.btnsaveSubject = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSubjecttitle
            // 
            this.lblSubjecttitle.AutoSize = true;
            this.lblSubjecttitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubjecttitle.Location = new System.Drawing.Point(101, 21);
            this.lblSubjecttitle.Name = "lblSubjecttitle";
            this.lblSubjecttitle.Size = new System.Drawing.Size(163, 31);
            this.lblSubjecttitle.TabIndex = 0;
            this.lblSubjecttitle.Text = "اضافه ماده جديده";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(49, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = " التسلسل";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(49, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "اسم الماده";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(49, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "التاريخ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 276);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 24);
            this.label5.TabIndex = 4;
            this.label5.Text = "الاستاذ القائم بتدريسها";
            // 
            // lblSubjectID
            // 
            this.lblSubjectID.AutoSize = true;
            this.lblSubjectID.Location = new System.Drawing.Point(247, 92);
            this.lblSubjectID.Name = "lblSubjectID";
            this.lblSubjectID.Size = new System.Drawing.Size(37, 13);
            this.lblSubjectID.TabIndex = 5;
            this.lblSubjectID.Text = "[????]";
            // 
            // txtSubjectName
            // 
            this.txtSubjectName.Location = new System.Drawing.Point(216, 147);
            this.txtSubjectName.Name = "txtSubjectName";
            this.txtSubjectName.Size = new System.Drawing.Size(100, 20);
            this.txtSubjectName.TabIndex = 6;
            // 
            // dtpSubjectDate
            // 
            this.dtpSubjectDate.Location = new System.Drawing.Point(216, 207);
            this.dtpSubjectDate.Name = "dtpSubjectDate";
            this.dtpSubjectDate.Size = new System.Drawing.Size(200, 20);
            this.dtpSubjectDate.TabIndex = 7;
            // 
            // cbTeachersName
            // 
            this.cbTeachersName.FormattingEnabled = true;
            this.cbTeachersName.Location = new System.Drawing.Point(216, 273);
            this.cbTeachersName.Name = "cbTeachersName";
            this.cbTeachersName.Size = new System.Drawing.Size(121, 21);
            this.cbTeachersName.TabIndex = 8;
            // 
            // btnsaveSubject
            // 
            this.btnsaveSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsaveSubject.Location = new System.Drawing.Point(161, 349);
            this.btnsaveSubject.Name = "btnsaveSubject";
            this.btnsaveSubject.Size = new System.Drawing.Size(155, 41);
            this.btnsaveSubject.TabIndex = 9;
            this.btnsaveSubject.Text = "حفظ";
            this.btnsaveSubject.UseVisualStyleBackColor = true;
            this.btnsaveSubject.Click += new System.EventHandler(this.btnsaveSubject_Click);
            // 
            // frmAddUpdateSchoolSubject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(475, 450);
            this.Controls.Add(this.btnsaveSubject);
            this.Controls.Add(this.cbTeachersName);
            this.Controls.Add(this.dtpSubjectDate);
            this.Controls.Add(this.txtSubjectName);
            this.Controls.Add(this.lblSubjectID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblSubjecttitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddUpdateSchoolSubject";
            this.Text = "frmAddUpdateSchoolSubject";
            this.Load += new System.EventHandler(this.frmAddUpdateSchoolSubject_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSubjecttitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSubjectID;
        private System.Windows.Forms.TextBox txtSubjectName;
        private System.Windows.Forms.DateTimePicker dtpSubjectDate;
        private System.Windows.Forms.ComboBox cbTeachersName;
        private System.Windows.Forms.Button btnsaveSubject;
    }
}