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
    public partial class Task3 : Form
    {
        public Task3()
        {
            InitializeComponent();
            label4.Text = "";
        }

        private void Task3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                label4.Text = "";
                textBox2.Text = (Convert.ToSingle(textBox1.Text) + 273.15F).ToString();
            }
            catch(Exception ex) {
                label4.Text = "Убедитесь, что температура по Цельсию введена правильно";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                label4.Text = "";
                textBox1.Text = (Convert.ToSingle(textBox2.Text) - 273.15F).ToString();
            }
            catch (Exception ex)
            {
                label4.Text = "Убедитесь, что температура по Кельвину введена правильно";
            }
        }
    }
}
