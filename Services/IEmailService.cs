using NotificadorSendEmail.Models;

namespace NotificadorSendEmail.Services
{
    public interface IEmailService
    {
        void NotificadorSendEmail(EmailDTO request);
    }
}
