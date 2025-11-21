using StudentApp.Models;
using StudentApp.Services;

namespace StudentApp
{
    public partial class Form1 : Form
    {
        private readonly IStudentService studentService = new StudentManager();

        public Form1()
        {
            InitializeComponent();

            lstStudents.MouseDoubleClick += lstStudents_MouseDoubleClick;

            studentService.AddStudent(new Student("Ivan Petrov", "Computer Science", 5.50));
            studentService.AddStudent(new Student("Maria Georgieva", "Software Engineering", 5.20));
            studentService.AddStudent(new Student("Stoyan Dimitrov", "Information Systems", 4.80));
            studentService.AddStudent(new Student("Elena Markova", "Computer Science", 5.90));
            studentService.AddStudent(new Student("Georgi Ivanov", "Cybersecurity", 5.40));

            RefreshStudentList();
        }

        private void RefreshStudentList()
        {
            lstStudents.Items.Clear();

            foreach (var st in studentService.GetAllStudents())
                lstStudents.Items.Add(st);

            LoadSpecialtiesIntoFilter();
        }

        private void LoadSpecialtiesIntoFilter()
        {
            var specialties = studentService
                .GetAllStudents()
                .Select(s => s.Specialty)
                .Distinct()
                .ToList();

            cmbFilterSpecialty.Items.Clear();

            foreach (var s in specialties)
                cmbFilterSpecialty.Items.Add(s);
        }

        // ---------------------- BUTTON EVENTS ------------------------

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            double grade = (double)numGrade.Value;

            if (name == "" || specialty == "")
            {
                MessageBox.Show("Please enter name and specialty!");
                return;
            }

            studentService.AddStudent(new Student(name, specialty, grade));

            txtFullName.Clear();
            txtSpecialty.Clear();
            numGrade.Value = 2;

            RefreshStudentList();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Choose a student to remove.");
                return;
            }

            studentService.RemoveStudent(index);
            RefreshStudentList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Select a student to edit.");
                return;
            }

            string name = txtFullName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            double grade = (double)numGrade.Value;

            Student updated = new Student(name, specialty, grade);
            studentService.UpdateStudent(index, updated);

            RefreshStudentList();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (cmbFilterSpecialty.SelectedItem == null)
                return;

            string specialty = cmbFilterSpecialty.SelectedItem.ToString();
            var filtered = studentService.FilterBySpecialty(specialty);

            lstStudents.Items.Clear();
            foreach (var st in filtered)
                lstStudents.Items.Add(st);
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            RefreshStudentList();
        }

        private void btnSortAsc_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();
            foreach (var st in studentService.SortByGrade(false))
                lstStudents.Items.Add(st);
        }

        private void btnSortDesc_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();
            foreach (var st in studentService.SortByGrade(true))
                lstStudents.Items.Add(st);
        }
        private void lstStudents_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstStudents.SelectedIndex == -1)
                return;

            Student s = (Student)lstStudents.SelectedItem;

            txtFullName.Text = s.FullName;
            txtSpecialty.Text = s.Specialty;
            numGrade.Value = (decimal)s.Grade;
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtSpecialty.Clear();
            numGrade.Value = 2;
            lstStudents.ClearSelected();

            txtFullName.Focus();
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            int index = lstStudents.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Select a student to edit.");
                return;
            }

            string name = txtFullName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            double grade = (double)numGrade.Value;

            Student updated = new Student(name, specialty, grade);
            studentService.UpdateStudent(index, updated);

            RefreshStudentList();
        }
    }
}