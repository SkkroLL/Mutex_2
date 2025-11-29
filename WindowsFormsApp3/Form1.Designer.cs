using System.Drawing;
using System.Windows.Forms;
using System;

namespace WindowsFormsApp3
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtOutput1 = new TextBox();
            this.txtOutput2 = new TextBox();
            this.btnStartTask1 = new Button();
            this.btnStartTask2 = new Button();
            this.label1 = new Label();
            this.label2 = new Label();

            // Form1
            this.ClientSize = new Size(500, 400);
            this.Text = "Потоки в Windows Forms";

            // txtOutput1
            this.txtOutput1.Location = new Point(20, 40);
            this.txtOutput1.Multiline = true;
            this.txtOutput1.ScrollBars = ScrollBars.Vertical;
            this.txtOutput1.Size = new Size(220, 300);

            // txtOutput2
            this.txtOutput2.Location = new Point(260, 40);
            this.txtOutput2.Multiline = true;
            this.txtOutput2.ScrollBars = ScrollBars.Vertical;
            this.txtOutput2.Size = new Size(220, 300);

            // btnStartTask1
            this.btnStartTask1.Location = new Point(20, 350);
            this.btnStartTask1.Size = new Size(220, 30);
            this.btnStartTask1.Text = "Запуск задания 1";
            this.btnStartTask1.Click += new EventHandler(this.btnStartTask1_Click);

            // btnStartTask2
            this.btnStartTask2.Location = new Point(260, 350);
            this.btnStartTask2.Size = new Size(220, 30);
            this.btnStartTask2.Text = "Запуск задания 2";
            this.btnStartTask2.Click += new EventHandler(this.btnStartTask2_Click);

            // label1
            this.label1.Location = new Point(20, 20);
            this.label1.Size = new Size(220, 20);
            this.label1.Text = "Задание 1: Числа по порядку";

            // label2
            this.label2.Location = new Point(260, 20);
            this.label2.Size = new Size(220, 20);
            this.label2.Text = "Задание 2: Модификация массива";

            this.Controls.AddRange(new Control[] {
            this.txtOutput1, this.txtOutput2, this.btnStartTask1,
            this.btnStartTask2, this.label1, this.label2
        });
        }

        private TextBox txtOutput1;
        private TextBox txtOutput2;
        private Button btnStartTask1;
        private Button btnStartTask2;
        private Label label1;
        private Label label2;
        #region Код, автоматически созданный конструктором форм Windows

        #endregion
    }
}

