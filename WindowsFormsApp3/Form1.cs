using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private Mutex mutex1 = new Mutex();
        private Mutex mutex2 = new Mutex();
        private int[] array = { 1, 2, 3, 4, 5 };
        private int maxValue;

        public Form1()
        {
            InitializeComponent();
        }

        // Задание 6
        private void Thread1Task()
        {
            mutex1.WaitOne();
            for (int i = 0; i <= 20; i++)
            {
                UpdateTextBox(txtOutput1, $"Поток 1: {i}");
                Thread.Sleep(200);
            }
            mutex1.ReleaseMutex();
        }

        private void Thread2Task()
        {
            mutex1.WaitOne();
            for (int i = 10; i >= 0; i--)
            {
                UpdateTextBox(txtOutput1, $"Поток 2: {i}");
                Thread.Sleep(200);
            }
            mutex1.ReleaseMutex();
        }

        // Задание 7
        private void ModifyArrayTask()
        {
            mutex2.WaitOne();
            Random rand = new Random();
            string arrayStr = "Модифицированный массив: ";

            for (int i = 0; i < array.Length; i++)
            {
                array[i] += rand.Next(1, 10);
                arrayStr += array[i] + " ";
            }

            UpdateTextBox(txtOutput2, arrayStr);
            mutex2.ReleaseMutex();
        }

        private void FindMaxTask()
        {
            mutex2.WaitOne();
            maxValue = array[0];
            foreach (int num in array)
            {
                if (num > maxValue) maxValue = num;
            }
            UpdateTextBox(txtOutput2, $"Максимальное значение: {maxValue}");
            mutex2.ReleaseMutex();
        }

        private void UpdateTextBox(TextBox textBox, string text)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action(() =>
                {
                    textBox.AppendText(text + Environment.NewLine);
                }));
            }
            else
            {
                textBox.AppendText(text + Environment.NewLine);
            }
        }

        private void btnStartTask1_Click(object sender, EventArgs e)
        {
            txtOutput1.Clear();
            Thread t1 = new Thread(Thread1Task);
            Thread t2 = new Thread(Thread2Task);
            t1.Start();
            t2.Start();
        }

        private void btnStartTask2_Click(object sender, EventArgs e)
        {
            txtOutput2.Clear();
            array = new int[] { 1, 2, 3, 4, 5 };
            Thread t3 = new Thread(ModifyArrayTask);
            Thread t4 = new Thread(FindMaxTask);
            t3.Start();
            t4.Start();
        }
    }
}
