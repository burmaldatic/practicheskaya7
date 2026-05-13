using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicheskaya7
{
    public partial class Form1 : Form
    {
        int[] A = new int[30];

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            Random rand = new Random();

            for (int i = 0; i < 30; i++)
            {
                A[i] = rand.Next(-50, 50);

                listBox1.Items.Add("A[" + i.ToString() +
                "] = " + A[i].ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();

            int count = 0;
            int sum = 0;

            for (int i = 0; i < 30; i++)
            {
                if (A[i] % 5 == 0 && A[i] % 7 != 0)
                {
                    count++;
                    sum += A[i];
                }
            }

            listBox2.Items.Add("Количество = " + count);
            listBox2.Items.Add("Сумма = " + sum);
        }
    }
}
