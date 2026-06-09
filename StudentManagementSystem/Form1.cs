using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class Form1 : Form
    {
        List<Student> students = new List<Student>();

        int nextId = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter Name");
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Age must be a number");
                return;
            }

            Student student = new Student();

            student.Id = nextId;
            nextId++;

            student.Name = txtName.Text;

            student.Age = age;

            students.Add(student);

            lstStudents.Items.Add(student);

            MessageBox.Show(students.Count.ToString());

            MessageBox.Show("Student Added Successfully");

            txtName.Clear();
            txtAge.Clear();
        }

        private void txtName_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem == null)
            {
                MessageBox.Show("Select Student");
                return;
            }

            lstStudents.Items.Remove(lstStudents.SelectedItem);
        }

        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem == null)
                return;

            Student student = (Student)lstStudents.SelectedItem;

            txtName.Text = student.Name;
            txtAge.Text = student.Age.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem == null)
            {
                MessageBox.Show("Select Student");
                return;
            }

            Student student = (Student)lstStudents.SelectedItem;

            student.Name = txtName.Text;

            student.Age = int.Parse(txtAge.Text);

            lstStudents.Items[lstStudents.SelectedIndex] = student;
        }
    }
}
