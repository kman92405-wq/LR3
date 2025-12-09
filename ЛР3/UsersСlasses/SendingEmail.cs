using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace ЛР3.UsersСlasses
{
    internal class SendingEmail
    {
        private InfoEmailSending InfoEmailSending { get; set; }

        public SendingEmail(InfoEmailSending infoEmailSending)
        {
            InfoEmailSending = infoEmailSending ?? throw new ArgumentException(nameof(infoEmailSending));
        }

        public void Send()
        {
            try
            {
                SmtpClient mySmtpClient = new SmtpClient(InfoEmailSending.SmtpClientAdress);
                mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.EnableSsl = true;

                NetworkCredential basicAuthentificationInfo = new NetworkCredential(
                    InfoEmailSending.EmailAdressFrom.EmailAddress,
                    InfoEmailSending.EmailPassword);

                mySmtpClient.Credentials = basicAuthentificationInfo;

                MailAddress from = new MailAddress(
                    InfoEmailSending.EmailAdressFrom.EmailAddress,
                    InfoEmailSending.EmailAdressTo.Name);

                MailAddress to = new MailAddress(
                    InfoEmailSending.EmailAdressTo.EmailAddress,
                    InfoEmailSending.EmailAdressTo.Name);

                MailMessage myMail = new MailMessage(from, to);

                MailAddress replyTo = new MailAddress(
                    InfoEmailSending.EmailAdressFrom.EmailAddress);

                myMail.ReplyToList.Add(replyTo);

                Encoding encoding = Encoding.UTF8;

                myMail.Subject = InfoEmailSending.Subject;
                myMail.SubjectEncoding = encoding;

                myMail.Body = InfoEmailSending.Body;
                myMail.BodyEncoding = encoding;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
