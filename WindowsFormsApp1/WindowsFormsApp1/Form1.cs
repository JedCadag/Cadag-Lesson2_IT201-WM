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
        private BindingList<Course> _coursesBinding = new BindingList<Course>();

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
                if (button1 != null) button1.Click += Button1_Click;
                if (button2 != null) button2.Click += Button2_Click;
                if (button3 != null) button3.Click += Button3_Click;
                if (button4 != null) button4.Click += Button4_Click;

                if (textBox9 != null) textBox9.TextChanged += CourseUnits_TextChanged;
                if (textBox8 != null) textBox8.TextChanged += CourseUnits_TextChanged;

                if (textBox14 != null) textBox14.TextChanged += FeeFields_TextChanged;
                if (textBox16 != null) textBox16.TextChanged += FeeFields_TextChanged;
                if (textBox17 != null) textBox17.TextChanged += FeeFields_TextChanged;
                if (textBox18 != null) textBox18.TextChanged += FeeFields_TextChanged;

                if (dataGridViewCourses != null)
                {
                    dataGridViewCourses.AutoGenerateColumns = false;
                    dataGridViewCourses.DataSource = _coursesBinding;
                    _coursesBinding.ListChanged += _coursesBinding_ListChanged;
                }
            }
            catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new string[]
            {
                "BSIT","BSCS","BSIS","BSEMC"
            });

            for (int i = 1; i <= 31; i++)
                comboBox2.Items.Add(i.ToString());

            comboBox3.Items.AddRange(new string[]
            {
                "January","February","March","April","May","June",
                "July","August","September","October","November","December"
            });

            for (int y = 2020; y <= 2035; y++)
                comboBox4.Items.Add(y.ToString());
        }

        private void _coursesBinding_ListChanged(object sender, ListChangedEventArgs e)
        {
            UpdateIndices();
            CalculateTotalUnitsFromList();
        }

        private void UpdateIndices()
        {
            for (int i = 0; i < _coursesBinding.Count; i++)
                _coursesBinding[i].Index = i + 1;

            dataGridViewCourses.Refresh();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";

                    if (ofd.ShowDialog() == DialogResult.OK)
                        pictureBox1.Image = Image.FromFile(ofd.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load image: " + ex.Message);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1?.Text))
            {
                MessageBox.Show("Please enter the student name.");
                textBox1.Focus();
                return;
            }

            CalculateTotals();

            MessageBox.Show("Student record processed successfully.");
        }

        private void ClearForm()
        {
            textBox1?.Clear();
            comboBox1.SelectedIndex = -1;
            textBox3?.Clear();
            textBox4?.Clear();
            textBox6?.Clear();

            textBox12?.Clear();
            textBox11?.Clear();
            textBox10?.Clear();
            textBox9?.Clear();
            textBox8?.Clear();
            textBox7?.Clear();
            textBox19?.Clear();

            textBox2?.Clear();
            textBox15?.Clear();
            textBox14?.Clear();
            textBox13?.Clear();
            textBox18?.Clear();
            textBox17?.Clear();
            textBox16?.Clear();
            textBox20?.Clear();

            _coursesBinding.Clear();

            if (pictureBox1 != null) pictureBox1.Image = null;
        }

        private void CourseUnits_TextChanged(object sender, EventArgs e)
        {
            decimal lec = ParseDecimal(textBox9.Text);
            decimal lab = ParseDecimal(textBox8.Text);
            decimal credit = lec + lab;

            textBox2.Text = credit.ToString("G29");

            CalculateTotalUnitsFromList();
        }

        private void FeeFields_TextChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void CalculateTotalUnitsFromList()
        {
            decimal total = 0m;

            foreach (var c in _coursesBinding)
                total += c.Credit;

            total += ParseDecimal(textBox2?.Text);

            textBox15.Text = total.ToString("G29");
        }

        private void CalculateTotals()
        {
            CalculateTotalUnitsFromList();

            decimal lab = ParseDecimal(textBox14?.Text);
            decimal misc = ParseDecimal(textBox18?.Text);
            decimal cisco = ParseDecimal(textBox17?.Text);
            decimal exam = ParseDecimal(textBox16?.Text);
            decimal tuition = ParseDecimal(textBox13?.Text);

            decimal total = lab + misc + cisco + exam + tuition;

            textBox20.Text = total.ToString("F2");
        }

        private decimal ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;

            decimal v;
            if (decimal.TryParse(s, out v)) return v;

            return 0m;
        }

        private void AddCourseToTable()
        {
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

            CalculateTotalUnitsFromList();

            MessageBox.Show($"Added course {c.Code} ({c.Credit} units)");
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            AddCourseToTable();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddCourseToTable();
        }

        private void textBox12_TextChanged(object sender, EventArgs e) { }
        private void textBox11_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label33_Click(object sender, EventArgs e) { }
        private void textBox23_TextChanged(object sender, EventArgs e) { }
        private void textBox21_TextChanged_1(object sender, EventArgs e) { }
    }
}
