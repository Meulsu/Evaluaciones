using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Utilities
{
    #region Configuración de correo
    public sealed class EmailConfigurador
    {
        private SmtpClient smtp;
        private MailMessage email = new MailMessage();

        internal EmailConfigurador(SmtpClient smtp)
        {
            this.smtp = smtp;
            this.email.IsBodyHtml = true;

            var fromDefaultEmail = ConfigurationManager.AppSettings["FromDefaultEmail"];
            if (!String.IsNullOrEmpty(fromDefaultEmail))
                this.De(fromDefaultEmail);

            this.email.Priority = MailPriority.Normal;
        }

        public EmailConfigurador Tema(string tema)
        {
            this.email.Subject = tema + " ( " + DateTime.Now.ToString("dd / MMM / yyy hh:mm:ss") + " ) ";
            return this;
        }

        public EmailConfigurador De(string from)
        {
            this.email.From = new MailAddress(from);
            return this;
        }

        public EmailConfigurador AgregarA(string from)
        {
            this.email.To.Add(new MailAddress(from));
            return this;
        }

        public EmailConfigurador AgregarAttachment(string nombreArchivo)
        {
            this.email.Attachments.Add(new Attachment(nombreArchivo));
            return this;
        }

        public EmailConfigurador AgregarAttachment(string nombreArchivo, string idContenido)
        {
            this.email.Attachments.Add(new Attachment(nombreArchivo) { ContentId = idContenido });
            return this;
        }

        public EmailEnvio EscribeMensaje(string textoMensaje)
        {
            this.email.Body = textoMensaje;
            return new EmailEnvio(this.smtp, this.email);
        }
    }

    #endregion

    #region Construcción de correo
    public sealed class EmailConstructor
    {
        private static volatile EmailConstructor instance;
        private static object syncRoot = new Object();

        private EmailConstructor() { }

        public static EmailConstructor Instancia
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new EmailConstructor();
                        }
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// Inicializa con SmtpClient proporcionado
        /// </summary>
        /// <returns>Iniciar</returns>
        public EmailConfigurador Iniciar()
        {
            SmtpClient smtp = new SmtpClient();
            smtp.Host = ConfigurationManager.AppSettings["Smtp.Host"];
            smtp.Port = int.Parse(ConfigurationManager.AppSettings["Smtp.Port"]);
            smtp.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["Smtp.EnableSsl"]);
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential(
                ConfigurationManager.AppSettings["Smtp.User"],
                ConfigurationManager.AppSettings["Smtp.Password"]
                );

            return new EmailConfigurador(smtp);
        }

        /// <summary>
        /// Initialize with the SmtpClient given
        /// </summary>
        /// <returns>IEmailConfigurador</returns>
        public EmailConfigurador Iniciar(SmtpClient smtp)
        {
            return new EmailConfigurador(smtp);
        }
    }
    #endregion

    #region Envio de correo
    public sealed class EmailEnvio
    {
        private SmtpClient smtp;
        private MailMessage email;

        public EmailEnvio(SmtpClient smtp, MailMessage email)
        {
            this.smtp = smtp;
            this.email = email;
        }

        public void Enviar()
        {
            this.smtp.Send(email);
            this.email.Dispose();
        }
    }
    #endregion  
}
