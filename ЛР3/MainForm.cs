using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ЛР3.UsersСlasses;

namespace ЛР3
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxSubject.Text) ||
                string.IsNullOrWhiteSpace(textBoxBody.Text))
            {
                MessageBox.Show("Заполните свое имя");
                return;
            }

            string smtp = "smtp.mail.ru";

            StringPair frominfo = new StringPair("random.mail.456@mail.ru", "Сорокин Владимир");

            string password = "X0oSyuVnsdAe0C5DzdtB";

            StringPair toInfo = new StringPair(textBoxEmail.Text, textBoxName.Text);
            string subject = textBoxSubject.Name;
            string body = $"{DateTime.Now} \n {Dns.GetHostName()} \n" +
                $"{Dns.GetHostAddresses(Dns.GetHostName()).First()} \n" +
                $"{textBoxBody.Text}";

            InfoEmailSending info = new InfoEmailSending(smtp, frominfo, password, toInfo, subject, body);

            SendingEmail sendingEmail = new SendingEmail(info);
            sendingEmail.Send();

            MessageBox.Show("Письмо отправлено");
            foreach (TextBox textbox in Controls.OfType<TextBox>())
            {
                textbox.Text = "";
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
