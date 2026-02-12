using System;
using System.Net;
using System.Net.Mail;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase para enviar notificaciones por email y SMS
    /// </summary>
    public class ServicioNotificaciones
    {
        // ═══════════════════════════════════════════════════════════════
        // CONFIGURACIÓN DE TWILIO PARA SMS REAL
        // ═══════════════════════════════════════════════════════════════
        // Obtén tus credenciales en: https://www.twilio.com/console
        
        private string twilioAccountSid = "TU_ACCOUNT_SID_AQUI";      // Reemplazar con tu Account SID
        private string twilioAuthToken = "TU_AUTH_TOKEN_AQUI";         // Reemplazar con tu Auth Token
        private string twilioPhoneNumber = "+1234567890";               // Reemplazar con tu número Twilio
        
        // Nota: El número de Twilio debe estar en formato E.164: +[código país][número]
        // Ejemplo: +593987654321 (Ecuador), +12345678900 (USA)
        
        // ═══════════════════════════════════════════════════════════════
        // CONFIGURACIÓN DE EMAIL
        // ═══════════════════════════════════════════════════════════════
        private string smtpServer = "smtp.gmail.com";
        private int smtpPort = 587;
        private string emailOrigen = "tu_email@gmail.com";             // Cambiar por tu email
        private string passwordEmail = "tu_contraseña_app";            // Cambiar por contraseña de aplicación

        public bool EnviarEmail(string destinatario, string asunto, string mensaje)
        {
            try
            {
                Console.WriteLine("\n═══════════════════════════════════════");
                Console.WriteLine("SIMULACIÓN DE ENVÍO DE EMAIL");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"De: {emailOrigen}");
                Console.WriteLine($"Para: {destinatario}");
                Console.WriteLine($"Asunto: {asunto}");
                Console.WriteLine($"\nMensaje:\n{mensaje}");
                Console.WriteLine("═══════════════════════════════════════");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Email enviado exitosamente (SIMULADO)");
                Console.ResetColor();
                Console.WriteLine("\nNOTA: Para envío real, descomentar el código de envío SMTP");

                // Descomentar para envío real de email:
                /*
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(emailOrigen);
                    mail.To.Add(destinatario);
                    mail.Subject = asunto;
                    mail.Body = mensaje;
                    mail.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient(smtpServer, smtpPort))
                    {
                        smtp.Credentials = new NetworkCredential(emailOrigen, passwordEmail);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Email enviado exitosamente (REAL)");
                Console.ResetColor();
                */

                return true;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Error al enviar email: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }

        public bool EnviarSMS(string numeroTelefono, string mensaje)
        {
            try
            {
                // Validar que las credenciales de Twilio estén configuradas
                if (twilioAccountSid == "TU_ACCOUNT_SID_AQUI" || 
                    twilioAuthToken == "TU_AUTH_TOKEN_AQUI" ||
                    twilioPhoneNumber == "+1234567890")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n⚠ ADVERTENCIA: Credenciales de Twilio no configuradas");
                    Console.WriteLine("═══════════════════════════════════════════════════════════");
                    Console.WriteLine("Para enviar SMS reales, debes:");
                    Console.WriteLine("1. Crear cuenta en: https://www.twilio.com/try-twilio");
                    Console.WriteLine("2. Obtener Account SID y Auth Token del dashboard");
                    Console.WriteLine("3. Obtener un número de teléfono Twilio");
                    Console.WriteLine("4. Configurar las credenciales en ServicioNotificaciones.cs");
                    Console.WriteLine("═══════════════════════════════════════════════════════════");
                    Console.ResetColor();
                    
                    // Mostrar simulación
                    Console.WriteLine("\n═══════════════════════════════════════");
                    Console.WriteLine("SIMULACIÓN DE ENVÍO DE SMS");
                    Console.WriteLine("═══════════════════════════════════════");
                    Console.WriteLine($"Número: {numeroTelefono}");
                    Console.WriteLine($"\nMensaje:\n{mensaje}");
                    Console.WriteLine("═══════════════════════════════════════");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n✓ SMS enviado exitosamente (SIMULADO)");
                    Console.ResetColor();
                    
                    return true;
                }

                // ═══════════════════════════════════════════════════════════
                // ENVÍO REAL DE SMS CON TWILIO
                // ═══════════════════════════════════════════════════════════
                
                Console.WriteLine("\n═══════════════════════════════════════");
                Console.WriteLine("ENVIANDO SMS REAL VÍA TWILIO...");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine($"Número destino: {numeroTelefono}");
                Console.WriteLine($"Desde: {twilioPhoneNumber}");
                Console.WriteLine($"Mensaje: {mensaje}");
                Console.WriteLine("═══════════════════════════════════════");

                // Inicializar cliente de Twilio
                TwilioClient.Init(twilioAccountSid, twilioAuthToken);

                // Enviar el mensaje
                var messageResource = MessageResource.Create(
                    body: mensaje,
                    from: new PhoneNumber(twilioPhoneNumber),
                    to: new PhoneNumber(numeroTelefono)
                );

                // Verificar estado del envío
                Console.WriteLine($"\nEstado: {messageResource.Status}");
                Console.WriteLine($"SID del mensaje: {messageResource.Sid}");
                Console.WriteLine($"Fecha de envío: {messageResource.DateCreated}");
                
                if (messageResource.ErrorCode.HasValue)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Código de error: {messageResource.ErrorCode}");
                    Console.WriteLine($"Mensaje de error: {messageResource.ErrorMessage}");
                    Console.ResetColor();
                    return false;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ ¡SMS enviado exitosamente! (REAL)");
                Console.WriteLine("El destinatario debería recibir el mensaje en unos segundos.");
                Console.ResetColor();

                return true;
            }
            catch (Twilio.Exceptions.ApiException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Error de API de Twilio: {ex.Message}");
                Console.WriteLine($"Código: {ex.Code}");
                Console.WriteLine($"Detalles: {ex.MoreInfo}");
                Console.ResetColor();
                return false;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Error al enviar SMS: {ex.Message}");
                Console.WriteLine($"Tipo de error: {ex.GetType().Name}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Error interno: {ex.InnerException.Message}");
                }
                Console.ResetColor();
                return false;
            }
        }
    }
}
