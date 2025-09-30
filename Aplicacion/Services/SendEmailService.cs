using Aplicacion.Interfaces;
using ReservaCitasBackend.Repositorios.Interfaces;
using System.Net;
using System.Net.Mail;

namespace ReservaCitasBackend.Services
{
    public class SendEmailService : IEmail
    {
        private readonly string EmailFrom = "jesusandresmoreta@gmail.com";
        private readonly string EPass = "hyts oqdg zfow ybpr";
        private MailMessage mailMessage;

        private readonly IRepoCitas irepocitas;

        private readonly IRepoAcc irepoacc;

        private readonly ILog logger;

        public SendEmailService(IRepoAcc irepoacc, IRepoCitas irepocitas, ILog logger) 
        { 
            this.irepoacc = irepoacc;
            this.irepocitas = irepocitas;
            this.logger = logger;
        }
        
        void IEmail.SendEmail(string emailTo, int idCita)
        {
            var confirmar = irepoacc.VerificarCorreo(emailTo);
            var confirmarCita = irepocitas.VerificarCita(idCita);

            if (!confirmar)
            {
                string mensajeLog = $"Error al enviar correo (Correo no registrado)";
                logger.LogError(mensajeLog);

                throw new Exception("Correo no registrado");
            }
            else if (confirmarCita == null)
            {
                string mensajeLog = $"Error al enviar correo (la cita no existe)";
                logger.LogError(mensajeLog);

                throw new Exception("Cita no existe");
            }
            if (confirmarCita.EstadoCita.Equals("Llena"))
            {
                string mensajeLog = $"Error al enviar correo (Cita llena, no se puede reservar)";
                logger.LogError(mensajeLog);

                throw new Exception("Cita llena, no se puede reservar");
            }

            else
            {
                mailMessage = new MailMessage();

                mailMessage.From = new MailAddress(EmailFrom);
                mailMessage.To.Add(emailTo);
                mailMessage.Subject = "Confirmaccion de cita reservada";
                mailMessage.Body = $"La cita reservada para la fecha {confirmarCita.Fecha.ToString("dd/MM/yyyy")} a las {confirmarCita.Hora}" +
                    $" con un cupo de {confirmarCita.CitasDisponible} fue reservada.";

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.EnableSsl = true;

                smtp.Credentials = new System.Net.NetworkCredential(EmailFrom, EPass);

                smtp.Send(mailMessage);

                string mensajeLog = $"Correo de confirmacion enviado a {emailTo}";
                logger.LogInfo(mensajeLog);
            }
        }
    }
}
