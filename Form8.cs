using System;
using System.Windows.Forms;

namespace calcu
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
            InitializeComboBoxes();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
        }

        private void InitializeComboBoxes()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "Length", "Weight", "Volume", "Temperature" });
            comboBox1.SelectedIndex = 3; // Temperature default
            FillUnitComboBoxes("Temperature");

            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
            comboBox3.SelectedIndexChanged += ComboBox3_SelectedIndexChanged;
            textBox1.TextChanged += TextBox1_TextChanged;
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            string category = comboBox1.SelectedItem.ToString();

            // Open the designated form for the selected category
            switch (category)
            {
                case "Length":
                    new Form5().Show();
                    break;
                case "Weight":
                    new Form6().Show();
                    break;
                case "Volume":
                    new Form7().Show();
                    break;
                case "Temperature":
                    break; // already in Form8
            }

            FillUnitComboBoxes(category);
            textBox1.Clear();
            textBox2.Clear();
        }

        private void FillUnitComboBoxes(string category)
        {
            comboBox2.Items.Clear();
            comboBox3.Items.Clear();

            switch (category)
            {
                case "Temperature":
                    comboBox2.Items.AddRange(new string[] { "Celsius", "Fahrenheit", "Kelvin" });
                    comboBox3.Items.AddRange(new string[] { "Celsius", "Fahrenheit", "Kelvin" });
                    break;
                case "Length":
                    comboBox2.Items.AddRange(new string[] { "Millimeter", "Centimeter", "Meter", "Kilometer", "Inch" });
                    comboBox3.Items.AddRange(new string[] { "Millimeter", "Centimeter", "Meter", "Kilometer", "Inch" });
                    break;
                case "Weight":
                    comboBox2.Items.AddRange(new string[] { "Milligrams", "Grams", "Kilograms" });
                    comboBox3.Items.AddRange(new string[] { "Milligrams", "Grams", "Kilograms" });
                    break;
                case "Volume":
                    comboBox2.Items.AddRange(new string[] { "Milliliter", "Liter", "Gallon" });
                    comboBox3.Items.AddRange(new string[] { "Milliliter", "Liter", "Gallon" });
                    break;
            }

            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e) => DoConvert();
        private void ComboBox3_SelectedIndexChanged(object sender, EventArgs e) => DoConvert();
        private void TextBox1_TextChanged(object sender, EventArgs e) => DoConvert();
        private void buttonConvert_Click(object sender, EventArgs e) => DoConvert();
        private void BTEquals_Click(object sender, EventArgs e) => DoConvert();

        private void DoConvert()
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
                return;

            if (!double.TryParse(textBox1.Text, out double value))
            {
                textBox2.Text = "Invalid";
                return;
            }

            string fromUnit = comboBox2.SelectedItem.ToString();
            string toUnit = comboBox3.SelectedItem.ToString();
            double result = value;

            // Temperature conversions
            if (fromUnit == "Celsius" && toUnit == "Fahrenheit") result = (value * 9 / 5) + 32;
            else if (fromUnit == "Fahrenheit" && toUnit == "Celsius") result = (value - 32) * 5 / 9;
            else if (fromUnit == "Kelvin" && toUnit == "Celsius") result = value - 273.15;
            else if (fromUnit == "Celsius" && toUnit == "Kelvin") result = value + 273.15;
            else if (fromUnit == "Kelvin" && toUnit == "Fahrenheit") result = (value - 273.15) * 9 / 5 + 32;
            else if (fromUnit == "Fahrenheit" && toUnit == "Kelvin") result = (value - 32) * 5 / 9 + 273.15;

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

        // Number buttons 0-9
        private void BT0_Click(object sender, EventArgs e) => textBox1.Text += "0";
        private void BT1_Click(object sender, EventArgs e) => textBox1.Text += "1";
        private void BT2_Click(object sender, EventArgs e) => textBox1.Text += "2";
        private void BT3_Click(object sender, EventArgs e) => textBox1.Text += "3";
        private void BT4_Click(object sender, EventArgs e) => textBox1.Text += "4";
        private void BT5_Click(object sender, EventArgs e) => textBox1.Text += "5";
        private void BT6_Click(object sender, EventArgs e) => textBox1.Text += "6";
        private void BT7_Click(object sender, EventArgs e) => textBox1.Text += "7";
        private void BT8_Click(object sender, EventArgs e) => textBox1.Text += "8";
        private void BT9_Click(object sender, EventArgs e) => textBox1.Text += "9";
    }
}