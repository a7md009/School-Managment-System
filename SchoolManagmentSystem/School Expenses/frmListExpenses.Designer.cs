namespace SchoolManagmentSystem.School_Expenses
{
    partial class frmListExpenses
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
            this.btnDeleteTeacher = new System.Windows.Forms.Button();
            this.btnUpdateTeacher = new System.Windows.Forms.Button();
            this.btnAddTeacher = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvSchoolExpenses = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchoolExpenses)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDeleteTeacher
            // 
            this.btnDeleteTeacher.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteTeacher.Location = new System.Drawing.Point(331, 404);
            this.btnDeleteTeacher.Name = "btnDeleteTeacher";
            this.btnDeleteTeacher.Size = new System.Drawing.Size(132, 30);
            this.btnDeleteTeacher.TabIndex = 22;
            this.btnDeleteTeacher.Text = "حذف المصروفات";
            this.btnDeleteTeacher.UseVisualStyleBackColor = true;
            this.btnDeleteTeacher.Click += new System.EventHandler(this.btnDeleteTeacher_Click);
            // 
            // btnUpdateTeacher
            // 
            this.btnUpdateTeacher.Location = new System.Drawing.Point(331, 364);
            this.btnUpdateTeacher.Name = "btnUpdateTeacher";
            this.btnUpdateTeacher.Size = new System.Drawing.Size(132, 30);
            this.btnUpdateTeacher.TabIndex = 21;
            this.btnUpdateTeacher.Text = "تعديل علي المصروفات";
            this.btnUpdateTeacher.UseVisualStyleBackColor = true;
            this.btnUpdateTeacher.Click += new System.EventHandler(this.btnUpdateTeacher_Click);
            // 
            // btnAddTeacher
            // 
            this.btnAddTeacher.Location = new System.Drawing.Point(331, 328);
            this.btnAddTeacher.Name = "btnAddTeacher";
            this.btnAddTeacher.Size = new System.Drawing.Size(132, 30);
            this.btnAddTeacher.TabIndex = 20;
            this.btnAddTeacher.Text = "اضافه مصروفات";
            this.btnAddTeacher.UseVisualStyleBackColor = true;
            this.btnAddTeacher.Click += new System.EventHandler(this.btnAddTeacher_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(326, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 25);
            this.label1.TabIndex = 19;
            this.label1.Text = "المصروفات المدرسيه";
            // 
            // dgvSchoolExpenses
            // 
            this.dgvSchoolExpenses.AllowUserToAddRows = false;
            this.dgvSchoolExpenses.AllowUserToDeleteRows = false;
            this.dgvSchoolExpenses.AllowUserToOrderColumns = true;
            this.dgvSchoolExpenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchoolExpenses.Location = new System.Drawing.Point(12, 69);
            this.dgvSchoolExpenses.Name = "dgvSchoolExpenses";
            this.dgvSchoolExpenses.ReadOnly = true;
            this.dgvSchoolExpenses.Size = new System.Drawing.Size(776, 240);
            this.dgvSchoolExpenses.TabIndex = 18;
            // 
            // frmListExpenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDeleteTeacher);
            this.Controls.Add(this.btnUpdateTeacher);
            this.Controls.Add(this.btnAddTeacher);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvSchoolExpenses);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmListExpenses";
            this.Text = "frmListExpenses";
            this.Load += new System.EventHandler(this.frmListExpenses_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchoolExpenses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDeleteTeacher;
        private System.Windows.Forms.Button btnUpdateTeacher;
        private System.Windows.Forms.Button btnAddTeacher;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvSchoolExpenses;
    }
}