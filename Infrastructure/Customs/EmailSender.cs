using Microsoft.AspNetCore.Identity.UI.Services;
using Resend;

namespace PersonalTaskManager.Infrastructure.Customs
{
    public class EmailSender : IEmailSender
    {
        private readonly IResend _resend;

        public EmailSender(IResend resend)
        {
            _resend = resend;
        }

        public async Task SendEmailAsync(
            string email,
            string subject,
            string htmlMessage)
        {
            var message = new EmailMessage
            {
                From = "onboarding@resend.dev",
                Subject = subject,
                HtmlBody = htmlMessage
            };

            message.To.Add(email);

            await _resend.EmailSendAsync(message);
        }
    }
}