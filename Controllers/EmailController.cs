using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotificadorSendEmail.Services;
using NotificadorSendEmail.Models;



namespace NotificadorSendEmail.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost]
        public IActionResult SendEmail(EmailDTO request)
        {
            _emailService.NotificadorSendEmail(request);
            return Ok();
        }
    }
}
