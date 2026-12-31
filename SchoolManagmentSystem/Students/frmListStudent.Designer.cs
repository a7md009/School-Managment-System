namespace SchoolManagmentSystem.Students
{
    partial class frmListStudent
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
            this.components = new System.ComponentModel.Container();
            this.dgvStudentInfo = new System.Windows.Forms.DataGridView();
            this.cmsStudent = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilterName = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAddNewStudent = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblStudentInfoRecords = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentInfo)).BeginInit();
            this.cmsStudent.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvStudentInfo
            // 
            this.dgvStudentInfo.AllowUserToAddRows = false;
            this.dgvStudentInfo.AllowUserToDeleteRows = false;
            this.dgvStudentInfo.AllowUserToOrderColumns = true;
            this.dgvStudentInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentInfo.ContextMenuStrip = this.cmsStudent;
            this.dgvStudentInfo.Location = new System.Drawing.Point(12, 87);
            this.dgvStudentInfo.Name = "dgvStudentInfo";
            this.dgvStudentInfo.ReadOnly = true;
            this.dgvStudentInfo.Size = new System.Drawing.Size(767, 285);
            this.dgvStudentInfo.TabIndex = 0;
            // 
            // cmsStudent
            // 
            this.cmsStudent.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.cmsStudent.Name = "cmsStudent";
            this.cmsStudent.Size = new System.Drawing.Size(198, 26);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(197, 22);
            this.toolStripMenuItem2.Text = "تعديل علي بيانات الطالب";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(487, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "ادخل اسم الطالب";
            // 
            // txtFilterName
            // 
            this.txtFilterName.Location = new System.Drawing.Point(228, 45);
            this.txtFilterName.Name = "txtFilterName";
            this.txtFilterName.Size = new System.Drawing.Size(161, 20);
            this.txtFilterName.TabIndex = 2;
            this.txtFilterName.TextChanged += new System.EventHandler(this.txtFilterName_TextChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(398, 378);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(127, 30);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "حذف الطالب";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAddNewStudent
            // 
            this.btnAddNewStudent.Location = new System.Drawing.Point(25, 27);
            this.btnAddNewStudent.Name = "btnAddNewStudent";
            this.btnAddNewStudent.Size = new System.Drawing.Size(122, 44);
            this.btnAddNewStudent.TabIndex = 4;
            this.btnAddNewStudent.Text = "اضافه طالب جديد ";
            this.btnAddNewStudent.UseVisualStyleBackColor = true;
            this.btnAddNewStudent.Click += new System.EventHandler(this.btnAddNewStudent_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(157, 395);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "عدد الطلاب";
            // 
            // lblStudentInfoRecords
            // 
            this.lblStudentInfoRecords.AutoSize = true;
            this.lblStudentInfoRecords.Location = new System.Drawing.Point(22, 395);
            this.lblStudentInfoRecords.Name = "lblStudentInfoRecords";
            this.lblStudentInfoRecords.Size = new System.Drawing.Size(37, 13);
            this.lblStudentInfoRecords.TabIndex = 7;
            this.lblStudentInfoRecords.Text = "[????]";
            // 
            // frmListStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(788, 450);
            this.Controls.Add(this.lblStudentInfoRecords);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAddNewStudent);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtFilterName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvStudentInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmListStudent";
            this.Text = "frmListStudent";
            this.Load += new System.EventHandler(this.frmListStudent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentInfo)).EndInit();
            this.cmsStudent.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudentInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFilterName;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAddNewStudent;
        private System.Windows.Forms.ContextMenuStrip cmsStudent;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblStudentInfoRecords;
    }
}