using System;
using System.ComponentModel;
using System.Windows.Forms;
namespace formcalc
{
    partial class Formcalc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btn1 = new Button();
            button1 = new Button();
            btn3 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button2 = new Button();
            button16 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(26, 18);
            label1.Name = "label1";
            label1.Size = new Size(328, 82);
            label1.TabIndex = 0;
            label1.Text = "0";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.TextChanged += label1_TextChanged;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btn1.Location = new Point(26, 127);
            btn1.Name = "btn1";
            btn1.Size = new Size(70, 70);
            btn1.TabIndex = 1;
            btn1.TabStop = false;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.Location = new Point(113, 127);
            button1.Name = "button1";
            button1.Size = new Size(70, 70);
            button1.TabIndex = 2;
            button1.TabStop = false;
            button1.Text = "2";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btn3.Location = new Point(198, 127);
            btn3.Name = "btn3";
            btn3.Size = new Size(70, 70);
            btn3.TabIndex = 3;
            btn3.TabStop = false;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button3.Location = new Point(198, 212);
            button3.Name = "button3";
            button3.Size = new Size(70, 70);
            button3.TabIndex = 6;
            button3.TabStop = false;
            button3.Text = "6";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button4.Location = new Point(113, 212);
            button4.Name = "button4";
            button4.Size = new Size(70, 70);
            button4.TabIndex = 5;
            button4.TabStop = false;
            button4.Text = "5";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button5.Location = new Point(26, 212);
            button5.Name = "button5";
            button5.Size = new Size(70, 70);
            button5.TabIndex = 4;
            button5.TabStop = false;
            button5.Text = "4";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button6.Location = new Point(198, 298);
            button6.Name = "button6";
            button6.Size = new Size(70, 70);
            button6.TabIndex = 9;
            button6.TabStop = false;
            button6.Text = "9";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button7.Location = new Point(113, 298);
            button7.Name = "button7";
            button7.Size = new Size(70, 70);
            button7.TabIndex = 8;
            button7.TabStop = false;
            button7.Text = "8";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button8.Location = new Point(26, 298);
            button8.Name = "button8";
            button8.Size = new Size(70, 70);
            button8.TabIndex = 7;
            button8.TabStop = false;
            button8.Text = "7";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.Orange;
            button9.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button9.Location = new Point(284, 127);
            button9.Name = "button9";
            button9.Size = new Size(70, 70);
            button9.TabIndex = 10;
            button9.TabStop = false;
            button9.Text = "+";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.Orange;
            button10.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button10.Location = new Point(284, 355);
            button10.Name = "button10";
            button10.Size = new Size(70, 70);
            button10.TabIndex = 13;
            button10.TabStop = false;
            button10.Text = "÷";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.Orange;
            button11.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button11.Location = new Point(284, 279);
            button11.Name = "button11";
            button11.Size = new Size(70, 70);
            button11.TabIndex = 12;
            button11.TabStop = false;
            button11.Text = "x";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.Orange;
            button12.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button12.Location = new Point(284, 203);
            button12.Name = "button12";
            button12.Size = new Size(70, 70);
            button12.TabIndex = 11;
            button12.TabStop = false;
            button12.Text = "-";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button13.Location = new Point(113, 379);
            button13.Name = "button13";
            button13.Size = new Size(70, 70);
            button13.TabIndex = 14;
            button13.TabStop = false;
            button13.Text = "0";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.Red;
            button14.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button14.ForeColor = Color.White;
            button14.Location = new Point(26, 379);
            button14.Name = "button14";
            button14.Size = new Size(70, 70);
            button14.TabIndex = 15;
            button14.TabStop = false;
            button14.Text = "C";
            button14.UseVisualStyleBackColor = false;
            button14.Click += button14_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.Lime;
            button15.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button15.Location = new Point(284, 431);
            button15.Name = "button15";
            button15.Size = new Size(70, 91);
            button15.TabIndex = 16;
            button15.TabStop = false;
            button15.Text = "=";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button15_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(26, 449);
            button2.Name = "button2";
            button2.Size = new Size(242, 75);
            button2.TabIndex = 17;
            button2.TabStop = false;
            button2.Text = "⌫";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.Transparent;
            button16.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button16.Location = new Point(198, 379);
            button16.Name = "button16";
            button16.Size = new Size(69, 70);
            button16.TabIndex = 18;
            button16.Text = ",";
            button16.TextAlign = ContentAlignment.TopCenter;
            button16.UseVisualStyleBackColor = false;
            button16.Click += button16_Click;
            // 
            // Formcalc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(366, 536);
            Controls.Add(button16);
            Controls.Add(button2);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button9);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(btn3);
            Controls.Add(button1);
            Controls.Add(btn1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            KeyDown += Form1_KeyDown_1;
            KeyPress += Form1_KeyPress;
            PreviewKeyDown += Form1_PreviewKeyDown;
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btn1;
        private Button button1;
        private Button btn3;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button2;
        private Button button16;
    }
}
