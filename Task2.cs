using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Task2 : Form
    {
        public Task2()
        {
            InitializeComponent();
            label2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = showPasswordStrength(textBox1.Text);
        }

        private bool checkPasswordLenght(string password)
        {
            return password.Length >= 8;
        }

        private bool checkPasswordDigits(string password) {
            string regex = "\\d+";
            return Regex.IsMatch(password, regex);
        }

        private string showPasswordStrength(string password) {
            int power = 0;
            if (checkPasswordLenght(password))
            {
                power++;
            }
            if (checkPasswordDigits(password))
            {
                power++;
            }
            switch (power)
            {
                case 0:
                    return "Слабый";

                case 1:
                    return "Средний";

                case 2:
                    return "Надёжный";

                default:
                    return "";
            }
        }
    }
}
