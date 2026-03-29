using System;
using System.Windows.Forms;

namespace calcu
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            comboBox4.Items.Clear();
            comboBox4.Items.Add("Weight");
            comboBox4.Items.Add("Length");
            comboBox4.Items.Add("Volume");
            comboBox4.Items.Add("Temperature");
            comboBox4.SelectedIndex = 0;
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox3.Items.Clear();

            string category = comboBox4.SelectedItem?.ToString();

            switch (category)
            {
                case "Weight":
                    comboBox2.Items.AddRange(new string[] { "Milligrams", "Grams", "Kilograms" });
                    comboBox3.Items.AddRange(new string[] { "Milligrams", "Grams", "Kilograms" });
                    break;
                case "Length":
                    Form5 f5 = new Form5();
                    f5.Show();
                    break;
                case "Volume":
                    Form7 f7 = new Form7();
                    f7.Show();
                    break;
                case "Temperature":
                    Form8 f8 = new Form8();
                    f8.Show();
                    break;
            }

            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
        }

        private void buttonConvert_Click(object sender, EventArgs e) => DoConvert();
        private void BTEquals_Click(object sender, EventArgs e) => DoConvert();

        private void DoConvert()
        {
            if (!double.TryParse(textBox1.Text, out double value)) return;
            if (comboBox2.SelectedItem == null || comboBox3.SelectedItem == null) return;

            string fromUnit = comboBox2.SelectedItem.ToString();
            string toUnit = comboBox3.SelectedItem.ToString();
            double result = 0;

            // Weight
            if (comboBox4.Text == "Weight")
            {
                double grams = fromUnit switch
                {
                    "Milligrams" => value / 1000,
                    "Grams" => value,
                    "Kilograms" => value * 1000,
                    _ => 0
                };
                result = toUnit switch
                {
                    "Milligrams" => grams * 1000,
                    "Grams" => grams,
                    "Kilograms" => grams / 1000,
                    _ => 0
                };
            }

            textBox2.Text = Math.Round(result, 4).ToString();
        }

        private void BTClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void BTBack_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
        }

        private void BTDot_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains(".")) textBox1.Text += ".";
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoConvert();
        }

        // Number buttons BT00 -> BT99
        private void BT00_Click(object sender, EventArgs e) => textBox1.Text += "0";
        private void BT11_Click(object sender, EventArgs e) => textBox1.Text += "1";
        private void BT22_Click(object sender, EventArgs e) => textBox1.Text += "2";
        private void BT33_Click(object sender, EventArgs e) => textBox1.Text += "3";
        private void BT44_Click(object sender, EventArgs e) => textBox1.Text += "4";
        private void BT55_Click(object sender, EventArgs e) => textBox1.Text += "5";
        private void BT66_Click(object sender, EventArgs e) => textBox1.Text += "6";
        private void BT77_Click(object sender, EventArgs e) => textBox1.Text += "7";
        private void BT88_Click(object sender, EventArgs e) => textBox1.Text += "8";
        private void BT99_Click(object sender, EventArgs e) => textBox1.Text += "9";
    }
}