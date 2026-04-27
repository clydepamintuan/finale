namespace CRUD_APP
{
    partial class StudentList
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
            btnSearch = new Button();
            txtSearch = new TextBox();
            button1 = new Button();
            txtID = new TextBox();
            label8 = new Label();
            btnSave = new Button();
            txtAge = new TextBox();
            label6 = new Label();
            cmbSection = new ComboBox();
            label5 = new Label();
            cmbCourse = new ComboBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            txtFirstName = new TextBox();
            label2 = new Label();
            label7 = new Label();
            btnRefresh = new Button();
            label1 = new Label();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(255, 109);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(119, 37);
            btnSearch.TabIndex = 48;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 123);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(237, 23);
            txtSearch.TabIndex = 47;
            // 
            // button1
            // 
            button1.Location = new Point(798, 369);
            button1.Name = "button1";
            button1.Size = new Size(237, 43);
            button1.TabIndex = 46;
            button1.Text = "DELETE RECORD";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(798, 107);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(237, 23);
            txtID.TabIndex = 45;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(741, 109);
            label8.Name = "label8";
            label8.Size = new Size(21, 15);
            label8.TabIndex = 44;
            label8.Text = "ID:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(798, 320);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(237, 43);
            btnSave.TabIndex = 43;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(798, 285);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(237, 23);
            txtAge.TabIndex = 42;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(748, 288);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 41;
            label6.Text = "Age:";
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(798, 250);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(237, 23);
            cmbSection.TabIndex = 40;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(721, 253);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 39;
            label5.Text = "Section:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(798, 215);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(237, 23);
            cmbCourse.TabIndex = 38;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(721, 218);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 37;
            label4.Text = "Course:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(798, 180);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(237, 23);
            txtLastName.TabIndex = 36;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(696, 183);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 35;
            label3.Text = "Last Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(798, 145);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(237, 23);
            txtFirstName.TabIndex = 34;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(696, 148);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 33;
            label2.Text = "First Name:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(696, 89);
            label7.Name = "label7";
            label7.Size = new Size(187, 15);
            label7.TabIndex = 32;
            label7.Text = "UPDATE STUDENT INFORMATION";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(487, 107);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(119, 37);
            btnRefresh.TabIndex = 31;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 105);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 30;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 158);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.Size = new Size(636, 364);
            dgvStudents.TabIndex = 29;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1044, 523);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(button1);
            Controls.Add(txtID);
            Controls.Add(label8);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(label6);
            Controls.Add(cmbSection);
            Controls.Add(label5);
            Controls.Add(cmbCourse);
            Controls.Add(label4);
            Controls.Add(txtLastName);
            Controls.Add(label3);
            Controls.Add(txtFirstName);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(btnRefresh);
            Controls.Add(label1);
            Controls.Add(dgvStudents);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSearch;
        private TextBox txtSearch;
        private Button button1;
        private TextBox txtID;
        private Label label8;
        private Button btnSave;
        private TextBox txtAge;
        private Label label6;
        private ComboBox cmbSection;
        private Label label5;
        private ComboBox cmbCourse;
        private Label label4;
        private TextBox txtLastName;
        private Label label3;
        private TextBox txtFirstName;
        private Label label2;
        private Label label7;
        private Button btnRefresh;
        private Label label1;
        private DataGridView dgvStudents;
    }
}