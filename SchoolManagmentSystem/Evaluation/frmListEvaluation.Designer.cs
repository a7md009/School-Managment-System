namespace SchoolManagmentSystem.Evaluation
{
    partial class frmListEvaluation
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
            this.dgvEvaluation = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDeleteTeacher
            // 
            this.btnDeleteTeacher.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteTeacher.Location = new System.Drawing.Point(331, 404);
            this.btnDeleteTeacher.Name = "btnDeleteTeacher";
            this.btnDeleteTeacher.Size = new System.Drawing.Size(143, 30);
            this.btnDeleteTeacher.TabIndex = 17;
            this.btnDeleteTeacher.Text = "حذف تقييم";
            this.btnDeleteTeacher.UseVisualStyleBackColor = true;
            this.btnDeleteTeacher.Click += new System.EventHandler(this.btnDeleteTeacher_Click);
            // 
            // btnUpdateTeacher
            // 
            this.btnUpdateTeacher.Location = new System.Drawing.Point(331, 364);
            this.btnUpdateTeacher.Name = "btnUpdateTeacher";
            this.btnUpdateTeacher.Size = new System.Drawing.Size(143, 30);
            this.btnUpdateTeacher.TabIndex = 16;
            this.btnUpdateTeacher.Text = "تعديل علي تقييم";
            this.btnUpdateTeacher.UseVisualStyleBackColor = true;
            this.btnUpdateTeacher.Click += new System.EventHandler(this.btnUpdateTeacher_Click);
            // 
            // btnAddTeacher
            // 
            this.btnAddTeacher.Location = new System.Drawing.Point(331, 328);
            this.btnAddTeacher.Name = "btnAddTeacher";
            this.btnAddTeacher.Size = new System.Drawing.Size(143, 30);
            this.btnAddTeacher.TabIndex = 15;
            this.btnAddTeacher.Text = "اضافه تقييم";
            this.btnAddTeacher.UseVisualStyleBackColor = true;
            this.btnAddTeacher.Click += new System.EventHandler(this.btnAddTeacher_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(299, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 25);
            this.label1.TabIndex = 14;
            this.label1.Text = "التقييمات";
            // 
            // dgvEvaluation
            // 
            this.dgvEvaluation.AllowUserToAddRows = false;
            this.dgvEvaluation.AllowUserToDeleteRows = false;
            this.dgvEvaluation.AllowUserToOrderColumns = true;
            this.dgvEvaluation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvaluation.Location = new System.Drawing.Point(12, 69);
            this.dgvEvaluation.Name = "dgvEvaluation";
            this.dgvEvaluation.ReadOnly = true;
            this.dgvEvaluation.Size = new System.Drawing.Size(776, 240);
            this.dgvEvaluation.TabIndex = 13;
            // 
            // frmListEvaluation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDeleteTeacher);
            this.Controls.Add(this.btnUpdateTeacher);
            this.Controls.Add(this.btnAddTeacher);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvEvaluation);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmListEvaluation";
            this.Text = "frmListEvaluation";
            this.Load += new System.EventHandler(this.frmListEvaluation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDeleteTeacher;
        private System.Windows.Forms.Button btnUpdateTeacher;
        private System.Windows.Forms.Button btnAddTeacher;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvEvaluation;
    }
}