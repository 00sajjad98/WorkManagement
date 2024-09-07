namespace WorkManagement.Services.Interfaces
{
	public interface IEmailSender
	{
		void SendEmail(string To, string Subject, string Body);
	}
}
