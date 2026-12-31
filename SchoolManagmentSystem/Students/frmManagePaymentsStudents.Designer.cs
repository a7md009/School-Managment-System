namespace SchoolManagmentSystem.Students
{
    partial class frmManagePaymentsStudents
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
            this.dgvStudentPayments = new System.Windows.Forms.DataGridView();
            this.txtFilterName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentPayments)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStudentPayments
            // 
            this.dgvStudentPayments.AllowUserToAddRows = false;
            this.dgvStudentPayments.AllowUserToDeleteRows = false;
            this.dgvStudentPayments.AllowUserToOrderColumns = true;
            this.dgvStudentPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentPayments.Location = new System.Drawing.Point(12, 65);
            this.dgvStudentPayments.Name = "dgvStudentPayments";
            this.dgvStudentPayments.ReadOnly = true;
            this.dgvStudentPayments.Size = new System.Drawing.Size(729, 301);
            this.dgvStudentPayments.TabIndex = 0;
            // 
            // txtFilterName
            // 
            this.txtFilterName.Location = new System.Drawing.Point(402, 30);
            this.txtFilterName.Name = "txtFilterName";
            this.txtFilterName.Size = new System.Drawing.Size(161, 20);
            this.txtFilterName.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(661, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "ادخل اسم الطالب";
            // 
            // btnPay
            // 
            this.btnPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.ForeColor = System.Drawing.Color.Red;
            this.btnPay.Location = new System.Drawing.Point(300, 387);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(196, 51);
            this.btnPay.TabIndex = 5;
            this.btnPay.Text = "ادفع الان";
            this.btnPay.UseVisualStyleBackColor = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // frmManagePaymentsStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(764, 450);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.txtFilterName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvStudentPayments);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmManagePaymentsStudents";
            this.Text = "frmManagePaymentsStudents";
            this.Load += new System.EventHandler(this.frmManagePaymentsStudents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentPayments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudentPayments;
        private System.Windows.Forms.TextBox txtFilterName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPay;
    }
}