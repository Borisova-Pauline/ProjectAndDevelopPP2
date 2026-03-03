using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Task1 : Form
    {
        float price = 0F;
        public Task1()
        {
            InitializeComponent();
            label2.Text = "";
        }

        private void Task1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                price = Convert.ToSingle(textBox1.Text);
                label2.Text = resultSum(price).ToString();
            }
            catch (Exception ex) {
                label2.Text = "Введите сумму правильно";
            }
        }

        private float resultSum(float sum)
        {
            float res = 0;
            if(sum <= 1000)
            {
                res = sum;
            }else if(sum <= 5000)
            {
                res = sum - (sum / 100 * 5);
            }
            else
            {
                res = sum - (sum / 100 * 10);
            }
            return res;
        }
    }
}
