using System.Net.Mail;
using System.Net;

namespace WorkManagement.Services.Interfaces
{
	public class EmailSender:IEmailSender
	{
		public void SendEmail(string To, string Subject, string Body)
		{
			using (MailMessage mail = new MailMessage())
			{
				mail.From = new MailAddress("pc.newlife2003@outlook.com");
				mail.To.Add(To);
				mail.Subject = "برنامه TODO";
				mail.Body = Body;
				mail.IsBodyHtml = true;

				using (SmtpClient smtp = new SmtpClient("smtp.office365.com", 587))
				{
					smtp.Credentials = new NetworkCredential("pc.newlife2003@outlook.com", "Engineer1382");
					smtp.EnableSsl = true;
					smtp.Send(mail);
				}
			}
		}
	}
}
