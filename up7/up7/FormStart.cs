using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace up7
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
            radioButtonEasy.Checked = true;
        }

        private void FormStart_Load(object sender, EventArgs e)
        {

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNick.Text))
            {
                MessageBox.Show("Введите ник!", "Ошибка");
                return;
            }

            int size = 4;
            if (radioButtonMedium.Checked) size = 6;
            if (radioButtonHard.Checked) size = 8;

            Form1 gameForm = new Form1(textBoxNick.Text, size);
            gameForm.FormClosed += (s, args) => this.Close();   
            gameForm.Show();
            this.Hide();
        }
    }
}
