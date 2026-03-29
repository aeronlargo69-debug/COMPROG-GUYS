namespace calcu
{
    partial class Form6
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
            textBox3 = new TextBox();
            comboBox3 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            BTAdd = new Button();
            BTSub = new Button();
            BTMul = new Button();
            BTDiv = new Button();
            BTClear = new Button();
            BTEquals = new Button();
            BT33 = new Button();
            BT66 = new Button();
            BT99 = new Button();
            BTBack = new Button();
            BTDot = new Button();
            BT22 = new Button();
            BT55 = new Button();
            BT88 = new Button();
            BTSquareRoot = new Button();
            BT00 = new Button();
            BT11 = new Button();
            BT44 = new Button();
            BT77 = new Button();
            BTRemainder = new Button();
            buttonConvert = new Button();
            comboBox4 = new ComboBox();
            SuspendLayout();
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(118, 16);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(148, 35);
            textBox3.TabIndex = 72;
            textBox3.Text = "WEIGHT";
            textBox3.TextAlign = HorizontalAlignment.Center;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(38, 219);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(121, 23);
            comboBox3.TabIndex = 71;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(62, 260);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(228, 23);
            textBox2.TabIndex = 70;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(59, 163);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(231, 23);
            textBox1.TabIndex = 69;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(35, 121);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 68;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(38, -29);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 67;
            // 
            // BTAdd
            // 
            BTAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTAdd.Location = new Point(272, 556);
            BTAdd.Name = "BTAdd";
            BTAdd.Size = new Size(73, 56);
            BTAdd.TabIndex = 66;
            BTAdd.Text = "+";
            BTAdd.UseVisualStyleBackColor = true;
            // 
            // BTSub
            // 
            BTSub.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTSub.Location = new Point(272, 492);
            BTSub.Name = "BTSub";
            BTSub.Size = new Size(73, 56);
            BTSub.TabIndex = 65;
            BTSub.Text = "-";
            BTSub.UseVisualStyleBackColor = true;
            // 
            // BTMul
            // 
            BTMul.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTMul.Location = new Point(272, 435);
            BTMul.Name = "BTMul";
            BTMul.Size = new Size(73, 56);
            BTMul.TabIndex = 64;
            BTMul.Text = "X";
            BTMul.UseVisualStyleBackColor = true;
            // 
            // BTDiv
            // 
            BTDiv.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTDiv.Location = new Point(272, 373);
            BTDiv.Name = "BTDiv";
            BTDiv.Size = new Size(73, 56);
            BTDiv.TabIndex = 63;
            BTDiv.Text = "/";
            BTDiv.UseVisualStyleBackColor = true;
            // 
            // BTClear
            // 
            BTClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTClear.Location = new Point(272, 310);
            BTClear.Name = "BTClear";
            BTClear.Size = new Size(73, 56);
            BTClear.TabIndex = 62;
            BTClear.Text = "CE";
            BTClear.UseVisualStyleBackColor = true;
            BTClear.Click += BTClear_Click;
            // 
            // BTEquals
            // 
            BTEquals.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTEquals.Location = new Point(361, 12);
            BTEquals.Name = "BTEquals";
            BTEquals.Size = new Size(18, 12);
            BTEquals.TabIndex = 61;
            BTEquals.Text = "=";
            BTEquals.UseVisualStyleBackColor = true;
            BTEquals.Click += BTEquals_Click;
            // 
            // BT33
            // 
            BT33.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT33.Location = new Point(193, 492);
            BT33.Name = "BT33";
            BT33.Size = new Size(73, 56);
            BT33.TabIndex = 60;
            BT33.Text = "3";
            BT33.UseVisualStyleBackColor = true;
            BT33.Click += BT33_Click;
            // 
            // BT66
            // 
            BT66.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT66.Location = new Point(193, 435);
            BT66.Name = "BT66";
            BT66.Size = new Size(73, 56);
            BT66.TabIndex = 59;
            BT66.Text = "6";
            BT66.UseVisualStyleBackColor = true;
            BT66.Click += BT66_Click;
            // 
            // BT99
            // 
            BT99.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT99.Location = new Point(193, 373);
            BT99.Name = "BT99";
            BT99.Size = new Size(73, 56);
            BT99.TabIndex = 58;
            BT99.Text = "9";
            BT99.UseVisualStyleBackColor = true;
            BT99.Click += BT99_Click;
            // 
            // BTBack
            // 
            BTBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTBack.Location = new Point(193, 310);
            BTBack.Name = "BTBack";
            BTBack.Size = new Size(73, 56);
            BTBack.TabIndex = 57;
            BTBack.Text = "<---";
            BTBack.UseVisualStyleBackColor = true;
            BTBack.Click += BTBack_Click;
            // 
            // BTDot
            // 
            BTDot.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTDot.Location = new Point(114, 554);
            BTDot.Name = "BTDot";
            BTDot.Size = new Size(73, 56);
            BTDot.TabIndex = 56;
            BTDot.Text = ".";
            BTDot.UseVisualStyleBackColor = true;
            BTDot.Click += BTDot_Click;
            // 
            // BT22
            // 
            BT22.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT22.Location = new Point(114, 493);
            BT22.Name = "BT22";
            BT22.Size = new Size(73, 56);
            BT22.TabIndex = 55;
            BT22.Text = "2";
            BT22.UseVisualStyleBackColor = true;
            BT22.Click += BT22_Click;
            // 
            // BT55
            // 
            BT55.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT55.Location = new Point(114, 435);
            BT55.Name = "BT55";
            BT55.Size = new Size(73, 56);
            BT55.TabIndex = 54;
            BT55.Text = "5";
            BT55.UseVisualStyleBackColor = true;
            BT55.Click += BT55_Click;
            // 
            // BT88
            // 
            BT88.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT88.Location = new Point(114, 373);
            BT88.Name = "BT88";
            BT88.Size = new Size(73, 56);
            BT88.TabIndex = 53;
            BT88.Text = "8";
            BT88.UseVisualStyleBackColor = true;
            BT88.Click += BT88_Click;
            // 
            // BTSquareRoot
            // 
            BTSquareRoot.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTSquareRoot.Location = new Point(114, 310);
            BTSquareRoot.Name = "BTSquareRoot";
            BTSquareRoot.Size = new Size(73, 56);
            BTSquareRoot.TabIndex = 52;
            BTSquareRoot.Text = "√";
            BTSquareRoot.UseVisualStyleBackColor = true;
            // 
            // BT00
            // 
            BT00.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT00.Location = new Point(35, 554);
            BT00.Name = "BT00";
            BT00.Size = new Size(73, 58);
            BT00.TabIndex = 51;
            BT00.Text = "0";
            BT00.UseVisualStyleBackColor = true;
            BT00.Click += BT00_Click;
            // 
            // BT11
            // 
            BT11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT11.Location = new Point(35, 493);
            BT11.Name = "BT11";
            BT11.Size = new Size(73, 55);
            BT11.TabIndex = 50;
            BT11.Text = "1";
            BT11.UseVisualStyleBackColor = true;
            BT11.Click += BT11_Click;
            // 
            // BT44
            // 
            BT44.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT44.Location = new Point(35, 435);
            BT44.Name = "BT44";
            BT44.Size = new Size(73, 56);
            BT44.TabIndex = 49;
            BT44.Text = "4";
            BT44.UseVisualStyleBackColor = true;
            BT44.Click += BT44_Click;
            // 
            // BT77
            // 
            BT77.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BT77.Location = new Point(35, 372);
            BT77.Name = "BT77";
            BT77.Size = new Size(73, 57);
            BT77.TabIndex = 48;
            BT77.Text = "7";
            BT77.UseVisualStyleBackColor = true;
            BT77.Click += BT77_Click;
            // 
            // BTRemainder
            // 
            BTRemainder.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTRemainder.Location = new Point(35, 310);
            BTRemainder.Name = "BTRemainder";
            BTRemainder.Size = new Size(73, 56);
            BTRemainder.TabIndex = 47;
            BTRemainder.Text = "%";
            BTRemainder.UseVisualStyleBackColor = true;
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new Point(193, 556);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new Size(75, 54);
            buttonConvert.TabIndex = 73;
            buttonConvert.Text = "=";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(12, 57);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(121, 23);
            comboBox4.TabIndex = 74;
            comboBox4.SelectedIndexChanged += comboBox4_SelectedIndexChanged;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(372, 623);
            Controls.Add(comboBox4);
            Controls.Add(buttonConvert);
            Controls.Add(textBox3);
            Controls.Add(comboBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(BTAdd);
            Controls.Add(BTSub);
            Controls.Add(BTMul);
            Controls.Add(BTDiv);
            Controls.Add(BTClear);
            Controls.Add(BTEquals);
            Controls.Add(BT33);
            Controls.Add(BT66);
            Controls.Add(BT99);
            Controls.Add(BTBack);
            Controls.Add(BTDot);
            Controls.Add(BT22);
            Controls.Add(BT55);
            Controls.Add(BT88);
            Controls.Add(BTSquareRoot);
            Controls.Add(BT00);
            Controls.Add(BT11);
            Controls.Add(BT44);
            Controls.Add(BT77);
            Controls.Add(BTRemainder);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox3;
        private ComboBox comboBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Button BTAdd;
        private Button BTSub;
        private Button BTMul;
        private Button BTDiv;
        private Button BTClear;
        private Button BTEquals;
        private Button BT33;
        private Button BT66;
        private Button BT99;
        private Button BTBack;
        private Button BTDot;
        private Button BT22;
        private Button BT55;
        private Button BT88;
        private Button BTSquareRoot;
        private Button BT00;
        private Button BT11;
        private Button BT44;
        private Button BT77;
        private Button BTRemainder;
        private Button buttonConvert;
        private ComboBox comboBox4;
    }
}