using System.Drawing;
using System.Windows.Forms;

namespace ComplexCalculatoromplexCalculator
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
            this.box = new System.Windows.Forms.RichTextBox();
            this.num1 = new System.Windows.Forms.Button();
            this.num2 = new System.Windows.Forms.Button();
            this.num3 = new System.Windows.Forms.Button();
            this.sum = new System.Windows.Forms.Button();
            this.diff = new System.Windows.Forms.Button();
            this.num6 = new System.Windows.Forms.Button();
            this.num5 = new System.Windows.Forms.Button();
            this.num4 = new System.Windows.Forms.Button();
            this.multi = new System.Windows.Forms.Button();
            this.num9 = new System.Windows.Forms.Button();
            this.num8 = new System.Windows.Forms.Button();
            this.num7 = new System.Windows.Forms.Button();
            this.div = new System.Windows.Forms.Button();
            this.equals = new System.Windows.Forms.Button();
            this.num0 = new System.Windows.Forms.Button();
            this.dota = new System.Windows.Forms.Button();
            this.mood = new System.Windows.Forms.Button();
            this.sqrt = new System.Windows.Forms.Button();
            this.C = new System.Windows.Forms.Button();
            this.CE = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // box
            // 
            this.box.Location = new System.Drawing.Point(12, 12);
            this.box.Name = "box";
            this.box.Size = new System.Drawing.Size(281, 100);
            this.box.TabIndex = 0;
            this.box.Text = "";
            // 
            // num1
            // 
            this.num1.Location = new System.Drawing.Point(11, 203);
            this.num1.Name = "num1";
            this.num1.Size = new System.Drawing.Size(55, 45);
            this.num1.TabIndex = 1;
            this.num1.Text = "1";
            this.num1.UseVisualStyleBackColor = true;
            // 
            // num2
            // 
            this.num2.Location = new System.Drawing.Point(85, 203);
            this.num2.Name = "num2";
            this.num2.Size = new System.Drawing.Size(55, 45);
            this.num2.TabIndex = 2;
            this.num2.Text = "2";
            this.num2.UseVisualStyleBackColor = true;
            // 
            // num3
            // 
            this.num3.Location = new System.Drawing.Point(160, 203);
            this.num3.Name = "num3";
            this.num3.Size = new System.Drawing.Size(55, 45);
            this.num3.TabIndex = 3;
            this.num3.Text = "3";
            this.num3.UseVisualStyleBackColor = true;
            // 
            // sum
            // 
            this.sum.Location = new System.Drawing.Point(237, 203);
            this.sum.Name = "sum";
            this.sum.Size = new System.Drawing.Size(55, 45);
            this.sum.TabIndex = 4;
            this.sum.Text = "+";
            this.sum.UseVisualStyleBackColor = true;
            // 
            // diff
            // 
            this.diff.Location = new System.Drawing.Point(238, 277);
            this.diff.Name = "diff";
            this.diff.Size = new System.Drawing.Size(55, 45);
            this.diff.TabIndex = 8;
            this.diff.Text = "-";
            this.diff.UseVisualStyleBackColor = true;
            // 
            // num6
            // 
            this.num6.Location = new System.Drawing.Point(161, 277);
            this.num6.Name = "num6";
            this.num6.Size = new System.Drawing.Size(55, 45);
            this.num6.TabIndex = 7;
            this.num6.Text = "6";
            this.num6.UseVisualStyleBackColor = true;
            // 
            // num5
            // 
            this.num5.Location = new System.Drawing.Point(86, 277);
            this.num5.Name = "num5";
            this.num5.Size = new System.Drawing.Size(55, 45);
            this.num5.TabIndex = 6;
            this.num5.Text = "5";
            this.num5.UseVisualStyleBackColor = true;
            // 
            // num4
            // 
            this.num4.Location = new System.Drawing.Point(12, 277);
            this.num4.Name = "num4";
            this.num4.Size = new System.Drawing.Size(55, 45);
            this.num4.TabIndex = 5;
            this.num4.Text = "4";
            this.num4.UseVisualStyleBackColor = true;
            // 
            // multi
            // 
            this.multi.Location = new System.Drawing.Point(237, 352);
            this.multi.Name = "multi";
            this.multi.Size = new System.Drawing.Size(55, 45);
            this.multi.TabIndex = 12;
            this.multi.Text = "x";
            this.multi.UseVisualStyleBackColor = true;
            // 
            // num9
            // 
            this.num9.Location = new System.Drawing.Point(160, 352);
            this.num9.Name = "num9";
            this.num9.Size = new System.Drawing.Size(55, 45);
            this.num9.TabIndex = 11;
            this.num9.Text = "9";
            this.num9.UseVisualStyleBackColor = true;
            // 
            // num8
            // 
            this.num8.Location = new System.Drawing.Point(85, 352);
            this.num8.Name = "num8";
            this.num8.Size = new System.Drawing.Size(55, 45);
            this.num8.TabIndex = 10;
            this.num8.Text = "8";
            this.num8.UseVisualStyleBackColor = true;
            // 
            // num7
            // 
            this.num7.Location = new System.Drawing.Point(11, 352);
            this.num7.Name = "num7";
            this.num7.Size = new System.Drawing.Size(55, 45);
            this.num7.TabIndex = 9;
            this.num7.Text = "7";
            this.num7.UseVisualStyleBackColor = true;
            // 
            // div
            // 
            this.div.Location = new System.Drawing.Point(237, 429);
            this.div.Name = "div";
            this.div.Size = new System.Drawing.Size(55, 45);
            this.div.TabIndex = 16;
            this.div.Text = "/";
            this.div.UseVisualStyleBackColor = true;
            // 
            // equals
            // 
            this.equals.Location = new System.Drawing.Point(160, 429);
            this.equals.Name = "equals";
            this.equals.Size = new System.Drawing.Size(55, 45);
            this.equals.TabIndex = 15;
            this.equals.Text = "=";
            this.equals.UseVisualStyleBackColor = true;
            // 
            // num0
            // 
            this.num0.Location = new System.Drawing.Point(85, 429);
            this.num0.Name = "num0";
            this.num0.Size = new System.Drawing.Size(55, 45);
            this.num0.TabIndex = 14;
            this.num0.Text = "0";
            this.num0.UseVisualStyleBackColor = true;
            // 
            // dota
            // 
            this.dota.Location = new System.Drawing.Point(11, 429);
            this.dota.Name = "dota";
            this.dota.Size = new System.Drawing.Size(55, 45);
            this.dota.TabIndex = 13;
            this.dota.Text = ".";
            this.dota.UseVisualStyleBackColor = true;
            // 
            // mood
            // 
            this.mood.Location = new System.Drawing.Point(238, 137);
            this.mood.Name = "mood";
            this.mood.Size = new System.Drawing.Size(55, 45);
            this.mood.TabIndex = 24;
            this.mood.Text = "%";
            this.mood.UseVisualStyleBackColor = true;
            // 
            // sqrt
            // 
            this.sqrt.Location = new System.Drawing.Point(161, 137);
            this.sqrt.Name = "sqrt";
            this.sqrt.Size = new System.Drawing.Size(55, 45);
            this.sqrt.TabIndex = 23;
            this.sqrt.Text = "Sqrt";
            this.sqrt.UseVisualStyleBackColor = true;
            // 
            // C
            // 
            this.C.Location = new System.Drawing.Point(86, 137);
            this.C.Name = "C";
            this.C.Size = new System.Drawing.Size(55, 45);
            this.C.TabIndex = 22;
            this.C.Text = "C";
            this.C.UseVisualStyleBackColor = true;
            // 
            // CE
            // 
            this.CE.Location = new System.Drawing.Point(12, 137);
            this.CE.Name = "CE";
            this.CE.Size = new System.Drawing.Size(55, 45);
            this.CE.TabIndex = 21;
            this.CE.Text = "CE";
            this.CE.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(307, 488);
            this.Controls.Add(this.mood);
            this.Controls.Add(this.sqrt);
            this.Controls.Add(this.C);
            this.Controls.Add(this.CE);
            this.Controls.Add(this.div);
            this.Controls.Add(this.equals);
            this.Controls.Add(this.num0);
            this.Controls.Add(this.dota);
            this.Controls.Add(this.multi);
            this.Controls.Add(this.num9);
            this.Controls.Add(this.num8);
            this.Controls.Add(this.num7);
            this.Controls.Add(this.diff);
            this.Controls.Add(this.num6);
            this.Controls.Add(this.num5);
            this.Controls.Add(this.num4);
            this.Controls.Add(this.sum);
            this.Controls.Add(this.num3);
            this.Controls.Add(this.num2);
            this.Controls.Add(this.num1);
            this.Controls.Add(this.box);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "+-`1";
            this.ResumeLayout(false);

        }

        #endregion

        private RichTextBox box;
        private Button num1;
        private Button num2;
        private Button num3;
        private Button sum;
        private Button diff;
        private Button num6;
        private Button num5;
        private Button num4;
        private Button multi;
        private Button num9;
        private Button num8;
        private Button num7;
        private Button div;
        private Button equals;
        private Button num0;
        private Button dota;
        private Button mood;
        private Button sqrt;
        private Button C;
        private Button CE;
    }
}