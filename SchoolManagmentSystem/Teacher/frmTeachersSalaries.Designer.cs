namespace SchoolManagmentSystem.Teacher
{
    partial class frmTeachersSalaries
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
            this.btnUpdateTeacherٍSalary = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTeacherٍSalaries = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeacherٍSalaries)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdateTeacherٍSalary
            // 
            this.btnUpdateTeacherٍSalary.Location = new System.Drawing.Point(350, 354);
            this.btnUpdateTeacherٍSalary.Name = "btnUpdateTeacherٍSalary";
            this.btnUpdateTeacherٍSalary.Size = new System.Drawing.Size(175, 50);
            this.btnUpdateTeacherٍSalary.TabIndex = 17;
            this.btnUpdateTeacherٍSalary.Text = "تعديل علي مدرس";
            this.btnUpdateTeacherٍSalary.UseVisualStyleBackColor = true;
            this.btnUpdateTeacherٍSalary.Click += new System.EventHandler(this.btnUpdateTeacherٍSalary_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(299, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 25);
            this.label1.TabIndex = 15;
            this.label1.Text = "اداره رواتب المعلمين";
            // 
            // dgvTeacherٍSalaries
            // 
            this.dgvTeacherٍSalaries.AllowUserToAddRows = false;
            this.dgvTeacherٍSalaries.AllowUserToDeleteRows = false;
            this.dgvTeacherٍSalaries.AllowUserToOrderColumns = true;
            this.dgvTeacherٍSalaries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTeacherٍSalaries.Location = new System.Drawing.Point(12, 82);
            this.dgvTeacherٍSalaries.Name = "dgvTeacherٍSalaries";
            this.dgvTeacherٍSalaries.ReadOnly = true;
            this.dgvTeacherٍSalaries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTeacherٍSalaries.Size = new System.Drawing.Size(776, 240);
            this.dgvTeacherٍSalaries.TabIndex = 14;
            // 
            // frmTeachersSalaries
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUpdateTeacherٍSalary);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvTeacherٍSalaries);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTeachersSalaries";
            this.Text = "frmTeachersSalaries";
            this.Load += new System.EventHandler(this.frmTeachersSalaries_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeacherٍSalaries)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnUpdateTeacherٍSalary;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTeacherٍSalaries;
    }
}