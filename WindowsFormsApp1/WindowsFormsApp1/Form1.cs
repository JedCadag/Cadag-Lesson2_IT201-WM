using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Binding list for the DataGridView
        private System.ComponentModel.BindingList<Course> _coursesBinding = new System.ComponentModel.BindingList<Course>();

        private class Course
        {
            public int Index { get; set; }
            public string Number { get; set; }
            public string Code { get; set; }
            public string Desc { get; set; }
            public decimal Lec { get; set; }
            public decimal Lab { get; set; }
            public string Time { get; set; }
            public string Day { get; set; }
            public decimal Credit => Lec + Lab;
        }

        public Form1()
        {
            InitializeComponent();
            try
            {
                if (button1 != null) button1.Click += Button1_Click; // Browse
                if (button2 != null) button2.Click += Button2_Click; // Submit
                if (button3 != null) button3.Click += Button3_Click; // New/Cancel
                if (button4 != null) button4.Click += Button4_Click; // Add Course

                if (textBox9 != null) textBox9.TextChanged += CourseUnits_TextChanged; // Unit Lecture
                if (textBox8 != null) textBox8.TextChanged += CourseUnits_TextChanged; // Unit Lab

                // Fee fields
                if (textBox14 != null) textBox14.TextChanged += FeeFields_TextChanged; // Lab fee
                if (textBox16 != null) textBox16.TextChanged += FeeFields_TextChanged; // Exam fee
                if (textBox17 != null) textBox17.TextChanged += FeeFields_TextChanged; // Cisco
                if (textBox18 != null) textBox18.TextChanged += FeeFields_TextChanged; // Misc
                // Setup DataGridView binding
                if (dataGridViewCourses != null)
                {
                    dataGridViewCourses.AutoGenerateColumns = false;
                    dataGridViewCourses.DataSource = _coursesBinding;
                    _coursesBinding.ListChanged += _coursesBinding_ListChanged;
                }
            }
            catch
            {
                // Designer controls 
            }
        }

        private void _coursesBinding_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
            UpdateIndices();
            CalculateTotalUnitsFromList();
        }

        private void UpdateIndices()
        {
            for (int i = 0; i < _coursesBinding.Count; i++)
            {
                _coursesBinding[i].Index = i + 1;
            }
            if (dataGridViewCourses != null) dataGridViewCourses.Refresh();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Keep designer-generated empty handlers 
        private void textBox12_TextChanged(object sender, EventArgs e) { }
        private void textBox11_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label33_Click(object sender, EventArgs e) { }
        private void textBox23_TextChanged(object sender, EventArgs e) { }
        private void textBox21_TextChanged_1(object sender, EventArgs e) { }

        // --- Event handlers ---
        private void Button1_Click(object sender, EventArgs e)
        {
            // Browse image
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        pictureBox1.Image = Image.FromFile(ofd.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            // Basic validation (student name in textBox1)
            if (string.IsNullOrWhiteSpace(textBox1?.Text))
            {
                MessageBox.Show("Please enter the student name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1?.Focus();
                return;
            }

            CalculateTotals();

            MessageBox.Show("Student record processed successfully.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearForm()
        {
            // Clear student info
            if (textBox1 != null) textBox1.Clear();
            if (comboBox1 != null) comboBox1.SelectedIndex = -1;
            if (textBox3 != null) textBox3.Clear();
            if (textBox4 != null) textBox4.Clear();
            if (textBox6 != null) textBox6.Clear();

            // Clear course inputs
            if (textBox12 != null) textBox12.Clear();
            if (textBox11 != null) textBox11.Clear();
            if (textBox10 != null) textBox10.Clear();
            if (textBox9 != null) textBox9.Clear();
            if (textBox8 != null) textBox8.Clear();
            if (textBox7 != null) textBox7.Clear();
            if (textBox19 != null) textBox19.Clear();

            // Clear fees and totals
            if (textBox2 != null) textBox2.Clear();
            if (textBox15 != null) textBox15.Clear();
            if (textBox14 != null) textBox14.Clear();
            if (textBox13 != null) textBox13.Clear();
            if (textBox18 != null) textBox18.Clear();
            if (textBox17 != null) textBox17.Clear();
            if (textBox16 != null) textBox16.Clear();
            if (textBox20 != null) textBox20.Clear();

            // Clear in-memory courses
            _coursesBinding.Clear();

            // Clear picture
            if (pictureBox1 != null) pictureBox1.Image = null;
        }

        // When unit lec or lab changes, recompute credit units 
        private void CourseUnits_TextChanged(object sender, EventArgs e)
        {
            if (textBox9 == null || textBox8 == null || textBox2 == null) return;
            decimal lec = ParseDecimal(textBox9.Text);
            decimal lab = ParseDecimal(textBox8.Text);
            decimal credit = lec + lab;
            textBox2.Text = credit.ToString("G29");
            CalculateTotalUnitsFromList();
        }

        // When any fee field changes, recompute total fee
        private void FeeFields_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void CalculateTotalUnitsFromList()
        {
            if (textBox15 == null) return; 
            decimal total = 0m;
            foreach (var c in _coursesBinding)
            {
                total += c.Credit;
            }
            // include current input
            total += ParseDecimal(textBox2?.Text);
            textBox15.Text = total.ToString("G29");
        }

        private void CalculateTotals()
        {
            // Total units
            CalculateTotalUnitsFromList();

            // Total fee: sum of lab, misc, cisco, exam and any tuition value present
            decimal lab = ParseDecimal(textBox14?.Text);
            decimal misc = ParseDecimal(textBox18?.Text);
            decimal cisco = ParseDecimal(textBox17?.Text);
            decimal exam = ParseDecimal(textBox16?.Text);
            decimal tuition = ParseDecimal(textBox13?.Text); 
            decimal total = lab + misc + cisco + exam + tuition;

            if (textBox20 != null) textBox20.Text = total.ToString("F2"); // Total Tuition and Fee
            if (textBox13 != null) textBox13.Text = tuition.ToString("F2"); // leave tuition field as-is
        }

        private decimal ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            decimal v;
            if (decimal.TryParse(s, out v)) return v;
            return 0m;
        }

        // Add current course inputs into the in-memory list
        private void AddCourseToTable()
        {
            if (textBox11 == null || textBox10 == null) return;
            var c = new Course
            {
                Code = textBox11.Text,
                Number = textBox12?.Text,
                Desc = textBox10.Text,
                Lec = ParseDecimal(textBox9?.Text),
                Lab = ParseDecimal(textBox8?.Text),
                Time = textBox7?.Text,
                Day = textBox19?.Text
            };
            _coursesBinding.Add(c);
            // Update totals after adding
            CalculateTotalUnitsFromList();
            MessageBox.Show($"Added course {c.Code} ({c.Credit} units)", "Course Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            AddCourseToTable();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddCourseToTable();
        }

    }
}
