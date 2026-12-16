namespace Week3_Prototype
{
    partial class frmQueue
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            label2 = new Label();
            lblName = new Label();
            txtFullName = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblCourse = new Label();
            txtCourse = new TextBox();
            lblYearLevel = new Label();
            txtYearLevel = new TextBox();
            btnView = new Button();
            btnUpdate = new Button();
            dgvStudents = new DataGridView();
            lblStatus = new Label();
            btnExportCsv = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(163, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(405, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Management System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 6);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 1;
            label2.Click += label2_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 52);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 20);
            lblName.TabIndex = 2;
            lblName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(17, 78);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(329, 27);
            txtFullName.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(18, 190);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(163, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(506, 190);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(165, 29);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "Delete Student";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(15, 113);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(57, 20);
            lblCourse.TabIndex = 8;
            lblCourse.Text = "Course:";
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(72, 109);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(274, 27);
            txtCourse.TabIndex = 9;
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Location = new Point(15, 145);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(78, 20);
            lblYearLevel.TabIndex = 10;
            lblYearLevel.Text = "Year Level:";
            // 
            // txtYearLevel
            // 
            txtYearLevel.Location = new Point(97, 145);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Size = new Size(249, 27);
            txtYearLevel.TabIndex = 11;
            // 
            // btnView
            // 
            btnView.Location = new Point(185, 190);
            btnView.Name = "btnView";
            btnView.Size = new Size(159, 29);
            btnView.TabIndex = 12;
            btnView.Text = "View Students";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(348, 190);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(154, 29);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update Student";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(16, 241);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(654, 167);
            dgvStudents.TabIndex = 14;
            dgvStudents.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(17, 419);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 15;
            lblStatus.Text = "Ready";
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(506, 414);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(165, 29);
            btnExportCsv.TabIndex = 16;
            btnExportCsv.Text = "Export CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // frmQueue
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 453);
            Controls.Add(btnExportCsv);
            Controls.Add(lblStatus);
            Controls.Add(dgvStudents);
            Controls.Add(btnUpdate);
            Controls.Add(btnView);
            Controls.Add(txtYearLevel);
            Controls.Add(lblYearLevel);
            Controls.Add(txtCourse);
            Controls.Add(lblCourse);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(txtFullName);
            Controls.Add(lblName);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Name = "frmQueue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private Label lblName;
        private TextBox txtFullName;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblCourse;
        private TextBox txtCourse;
        private Label lblYearLevel;
        private TextBox txtYearLevel;
        private Button btnView;
        private Button btnUpdate;
        private DataGridView dgvStudents;
        private Label lblStatus;
        private Button btnExportCsv;
    }
}