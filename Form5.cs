using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace calcu
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            comboBox1.Items.Add("Length");
            comboBox1.Items.Add("Weight");
            comboBox1.Items.Add("Volume");
            comboBox1.Items.Add("Temperature");

            comboBox1.SelectedIndex = 0;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Text = "";
            comboBox3.Items.Clear();
            comboBox3.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            if (comboBox1.SelectedItem == null) return;
            string category = comboBox1.SelectedItem.ToString();

            if (category == "Length")
            {
                comboBox2.Items.Add("Millimeter");
                comboBox2.Items.Add("Centimeter");
                comboBox2.Items.Add("Meter");
                comboBox2.Items.Add("Kilometer");
                comboBox2.Items.Add("Inch");
            }
            else if (category == "Weight")
            {
                comboBox2.Items.Add("Milligrams");
                comboBox2.Items.Add("Grams");
                comboBox2.Items.Add("Kilograms");
            }
            else if (category == "Volume")
            {
                comboBox2.Items.Add("Milliliter");
                comboBox2.Items.Add("Liter");
                comboBox2.Items.Add("Gallon");
            }
            else if (category == "Temperature")
            {
                comboBox2.Items.Add("Celsius");
                comboBox2.Items.Add("Fahrenheit");
            }
         
            if (category == "Weight")
            {
                Form6 f = new Form6();
                f.Show();
            }
            else if (category == "Volume")
            {
                Form7 f = new Form7();
                f.Show();
            }
            else if (category == "Temperature")
            {
                Form8 f = new Form8();
                f.Show();

            }
        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox3.Items.Clear();
            comboBox3.Text = "";
            textBox2.Text = "";

            if (comboBox1.SelectedItem == null) return;

            string category = comboBox1.SelectedItem.ToString();

            if (category == "Length")
            {
                comboBox3.Items.Add("Millimeter");
                comboBox3.Items.Add("Centimeter");
                comboBox3.Items.Add("Meter");
                comboBox3.Items.Add("Kilometer");
                comboBox3.Items.Add("Inch");
            }
            else if (category == "Weight")
            {
                comboBox3.Items.Add("Milligrams");
                comboBox3.Items.Add("Grams");
                comboBox3.Items.Add("Kilograms");
            }
            else if (category == "Volume")
            {
                comboBox3.Items.Add("Milliliter");
                comboBox3.Items.Add("Liter");
                comboBox3.Items.Add("Gallon");
            }
            else if (category == "Temperature")
            {
                comboBox3.Items.Add("Celsius");
                comboBox3.Items.Add("Fahrenheit");
            }
        }

        private void BT1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void BT0_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void BT2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void BT3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void BT4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void BT5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void BT6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void BT7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void BT8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void BT9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            DoConvert();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTDot_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
                textBox1.Text += ".";
        }

        private void BTEquals_Click(object sender, EventArgs e)
        {
            DoConvert();
        }

        private void BTAdd_Click(object sender, EventArgs e)
        {

        }

        private void BTSub_Click(object sender, EventArgs e)
        {

        }

        private void BTMul_Click(object sender, EventArgs e)
        {

        }

        private void BTDiv_Click(object sender, EventArgs e)
        {

        }

        private void BTClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void BTBack_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
        }

        private void BTSquareRoot_Click(object sender, EventArgs e)
        {

        }

        private void BTRemainder_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            if (comboBox2.SelectedItem == null) return;
            if (comboBox3.SelectedItem == null) return;
            if (textBox1.Text == "") return;

            double value;
            if (!double.TryParse(textBox1.Text, out value))
            {
                textBox2.Text = "Invalid";
                return;
            }

            string category = comboBox1.SelectedItem.ToString();
            string fromUnit = comboBox2.SelectedItem.ToString();
            string toUnit = comboBox3.SelectedItem.ToString();
            double result = 0;

            if (category == "Length")
            {
                double meters = 0;
                if (fromUnit == "Millimeter") meters = value / 1000;
                if (fromUnit == "Centimeter") meters = value / 100;
                if (fromUnit == "Meter") meters = value;
                if (fromUnit == "Kilometer") meters = value * 1000;
                if (fromUnit == "Inch") meters = value * 0.0254;

                if (toUnit == "Millimeter") result = meters * 1000;
                if (toUnit == "Centimeter") result = meters * 100;
                if (toUnit == "Meter") result = meters;
                if (toUnit == "Kilometer") result = meters / 1000;
                if (toUnit == "Inch") result = meters / 0.0254;
            }
            else if (category == "Weight")
            {
                double grams = 0;
                if (fromUnit == "Milligrams") grams = value / 1000;
                if (fromUnit == "Grams") grams = value;
                if (fromUnit == "Kilograms") grams = value * 1000;

                if (toUnit == "Milligrams") result = grams * 1000;
                if (toUnit == "Grams") result = grams;
                if (toUnit == "Kilograms") result = grams / 1000;
            }
            else if (category == "Volume")
            {
                double ml = 0;
                if (fromUnit == "Milliliter") ml = value;
                if (fromUnit == "Liter") ml = value * 1000;
                if (fromUnit == "Gallon") ml = value * 3785.41;

                if (toUnit == "Milliliter") result = ml;
                if (toUnit == "Liter") result = ml / 1000;
                if (toUnit == "Gallon") result = ml / 3785.41;
            }
            else if (category == "Temperature")
            {
                if (fromUnit == "Celsius" && toUnit == "Fahrenheit")
                    result = (value * 9 / 5) + 32;
                else if (fromUnit == "Fahrenheit" && toUnit == "Celsius")
                    result = (value - 32) * 5 / 9;
                else
                    result = value;
            }

            textBox2.Text = Math.Round(result, 4).ToString();

            DoConvert();
        }
        private void DoConvert()
        {
            if (comboBox1.SelectedItem == null) return;
            if (comboBox2.SelectedItem == null) return;
            if (comboBox3.SelectedItem == null) return;
            if (textBox1.Text == "") return;

            double value;
            if (!double.TryParse(textBox1.Text, out value))
            {
                textBox2.Text = "Invalid";
                return;
            }

            string category = comboBox1.SelectedItem.ToString();
            string fromUnit = comboBox2.SelectedItem.ToString();
            string toUnit = comboBox3.SelectedItem.ToString();
            double result = 0;

            if (category == "Length")
            {
                double meters = 0;
                if (fromUnit == "Millimeter") meters = value / 1000;
                else if (fromUnit == "Centimeter") meters = value / 100;
                else if (fromUnit == "Meter") meters = value;
                else if (fromUnit == "Kilometer") meters = value * 1000;
                else if (fromUnit == "Inch") meters = value * 0.0254;

                if (toUnit == "Millimeter") result = meters * 1000;
                else if (toUnit == "Centimeter") result = meters * 100;
                else if (toUnit == "Meter") result = meters;
                else if (toUnit == "Kilometer") result = meters / 1000;
                else if (toUnit == "Inch") result = meters / 0.0254;
            }
            else if (category == "Weight")
            {
                double grams = 0;
                if (fromUnit == "Milligrams") grams = value / 1000;
                else if (fromUnit == "Grams") grams = value;
                else if (fromUnit == "Kilograms") grams = value * 1000;

                if (toUnit == "Milligrams") result = grams * 1000;
                else if (toUnit == "Grams") result = grams;
                else if (toUnit == "Kilograms") result = grams / 1000;
            }
            else if (category == "Volume")
            {
                double ml = 0;
                if (fromUnit == "Milliliter") ml = value;
                else if (fromUnit == "Liter") ml = value * 1000;
                else if (fromUnit == "Gallon") ml = value * 3785.41;

                if (toUnit == "Milliliter") result = ml;
                else if (toUnit == "Liter") result = ml / 1000;
                else if (toUnit == "Gallon") result = ml / 3785.41;
            }
            else if (category == "Temperature")
            {
                if (fromUnit == "Celsius" && toUnit == "Fahrenheit")
                    result = (value * 9 / 5) + 32;
                else if (fromUnit == "Fahrenheit" && toUnit == "Celsius")
                    result = (value - 32) * 5 / 9;
                else
                    result = value;
            }

            textBox2.Text = Math.Round(result, 4).ToString();
        }

    }
}
   


