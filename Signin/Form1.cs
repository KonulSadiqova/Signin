using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Signin
{
    public partial class Form1 : Form
    {
        List<string> usernames = new List<string>();
        List<string> passwords = new List<string>();

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            textBox4.UseSystemPasswordChar = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox3.Text.Trim();
            string password = textBox4.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Xanaları tam doldurun!");
            }
            else if (usernames.Contains(username))
            {
                MessageBox.Show("Bu istifadəçi adı artıq mövcuddur!");
            }
            else
            {
                usernames.Add(username);
                passwords.Add(password);
                MessageBox.Show("Qeydiyyat uğurla tamamlandı!");
                textBox3.Clear();
                textBox4.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            int index = usernames.IndexOf(username);

            if (index != -1 && passwords[index] == password)
            {
                MessageBox.Show("Sistemə uğurla daxil oldunuz!");
            }
            else
            {
                MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır!");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            textBox4.UseSystemPasswordChar = !checkBox2.Checked;
        }
    }
}