namespace lab20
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtYear = new TextBox();
            txtDay = new TextBox();
            txtMonth = new TextBox();
            btnCalc = new Button();
            lblResult = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(113, 55);
            label1.Name = "label1";
            label1.Size = new Size(31, 20);
            label1.TabIndex = 0;
            label1.Text = "Рік:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 102);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 1;
            label2.Text = "Місяць:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(113, 147);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 2;
            label3.Text = "День:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(107, 310);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 3;
            label4.Text = "Результат:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(191, 55);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(215, 27);
            txtYear.TabIndex = 4;
            // 
            // txtDay
            // 
            txtDay.Location = new Point(191, 147);
            txtDay.Name = "txtDay";
            txtDay.Size = new Size(215, 27);
            txtDay.TabIndex = 5;
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(191, 102);
            txtMonth.Name = "txtMonth";
            txtMonth.Size = new Size(215, 27);
            txtMonth.TabIndex = 6;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(113, 214);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(149, 47);
            btnCalc.TabIndex = 7;
            btnCalc.Text = "Обчислити";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(191, 310);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(215, 27);
            lblResult.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 369);
            Controls.Add(lblResult);
            Controls.Add(btnCalc);
            Controls.Add(txtMonth);
            Controls.Add(txtDay);
            Controls.Add(txtYear);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Микитченко вар. 14";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtYear;
        private TextBox txtDay;
        private TextBox txtMonth;
        private Button btnCalc;
        private TextBox lblResult;
    }
}
