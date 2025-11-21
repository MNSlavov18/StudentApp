namespace StudentApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
        ///  Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            txtFullName = new TextBox();
            txtSpecialty = new TextBox();
            numGrade = new NumericUpDown();
            btnAddStudent = new Button();
            btnRemove = new Button();
            lstStudents = new ListBox();
            btnSortAsc = new Button();
            btnSortDesc = new Button();
            cmbFilterSpecialty = new ComboBox();
            btnFilter = new Button();
            btnClearFilter = new Button();
            lblName = new Label();
            lblSpecialty = new Label();
            lblGrade = new Label();
            btnClearFields = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)numGrade).BeginInit();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(30, 40);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(180, 23);
            txtFullName.TabIndex = 0;
            // 
            // txtSpecialty
            // 
            txtSpecialty.Location = new Point(30, 100);
            txtSpecialty.Name = "txtSpecialty";
            txtSpecialty.Size = new Size(180, 23);
            txtSpecialty.TabIndex = 1;
            // 
            // numGrade
            // 
            numGrade.DecimalPlaces = 1;
            numGrade.Location = new Point(30, 160);
            numGrade.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numGrade.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numGrade.Name = "numGrade";
            numGrade.Size = new Size(180, 23);
            numGrade.TabIndex = 2;
            numGrade.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(30, 200);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(180, 30);
            btnAddStudent.TabIndex = 3;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(320, 330);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(150, 30);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.ItemHeight = 15;
            lstStudents.Location = new Point(250, 40);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(300, 259);
            lstStudents.TabIndex = 5;
            // 
            // btnSortAsc
            // 
            btnSortAsc.Location = new Point(250, 310);
            btnSortAsc.Name = "btnSortAsc";
            btnSortAsc.Size = new Size(32, 25);
            btnSortAsc.TabIndex = 6;
            btnSortAsc.Text = "↑";
            btnSortAsc.UseVisualStyleBackColor = true;
            btnSortAsc.Click += btnSortAsc_Click;
            // 
            // btnSortDesc
            // 
            btnSortDesc.Location = new Point(282, 310);
            btnSortDesc.Name = "btnSortDesc";
            btnSortDesc.Size = new Size(32, 25);
            btnSortDesc.TabIndex = 7;
            btnSortDesc.Text = "↓";
            btnSortDesc.UseVisualStyleBackColor = true;
            btnSortDesc.Click += btnSortDesc_Click;
            // 
            // cmbFilterSpecialty
            // 
            cmbFilterSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterSpecialty.FormattingEnabled = true;
            cmbFilterSpecialty.Location = new Point(580, 40);
            cmbFilterSpecialty.Name = "cmbFilterSpecialty";
            cmbFilterSpecialty.Size = new Size(180, 23);
            cmbFilterSpecialty.TabIndex = 8;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(580, 80);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(180, 30);
            btnFilter.TabIndex = 9;
            btnFilter.Text = "Apply Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Location = new Point(580, 120);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(180, 30);
            btnClearFilter.TabIndex = 10;
            btnClearFilter.Text = "Clear Filter";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(64, 15);
            lblName.TabIndex = 11;
            lblName.Text = "Full Name:";
            // 
            // lblSpecialty
            // 
            lblSpecialty.AutoSize = true;
            lblSpecialty.Location = new Point(30, 80);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(57, 15);
            lblSpecialty.TabIndex = 12;
            lblSpecialty.Text = "Specialty:";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(30, 140);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(41, 15);
            lblGrade.TabIndex = 13;
            lblGrade.Text = "Grade:";
            // 
            // btnClearFields
            // 
            btnClearFields.Location = new Point(30, 236);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new Size(180, 30);
            btnClearFields.TabIndex = 15;
            btnClearFields.Text = "Clear Fields";
            btnClearFields.UseVisualStyleBackColor = true;
            btnClearFields.Click += btnClearFields_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(320, 366);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 30);
            btnEdit.TabIndex = 16;
            btnEdit.Text = "Edit Student";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 400);
            Controls.Add(btnEdit);
            Controls.Add(btnClearFields);
            Controls.Add(lblGrade);
            Controls.Add(lblSpecialty);
            Controls.Add(lblName);
            Controls.Add(btnClearFilter);
            Controls.Add(btnFilter);
            Controls.Add(cmbFilterSpecialty);
            Controls.Add(btnSortDesc);
            Controls.Add(btnSortAsc);
            Controls.Add(lstStudents);
            Controls.Add(btnRemove);
            Controls.Add(btnAddStudent);
            Controls.Add(numGrade);
            Controls.Add(txtSpecialty);
            Controls.Add(txtFullName);
            Name = "Form1";
            Text = "Student Manager";
            ((System.ComponentModel.ISupportInitialize)numGrade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private TextBox txtSpecialty;
        private NumericUpDown numGrade;
        private Button btnAddStudent;
        private Button btnRemove;
        private ListBox lstStudents;
        private Button btnSortAsc;
        private Button btnSortDesc;
        private ComboBox cmbFilterSpecialty;
        private Button btnFilter;
        private Button btnClearFilter;
        private Label lblName;
        private Label lblSpecialty;
        private Label lblGrade;
        private Button btnClearFields;
        private Button btnEdit;
    }
}
