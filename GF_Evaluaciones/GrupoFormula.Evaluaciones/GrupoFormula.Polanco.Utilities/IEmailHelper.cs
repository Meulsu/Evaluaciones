using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Utilities
{
    public interface IEmailConfigurador
    {
        IEmailConfigurador De(string from);

        IEmailConfigurador Tema(string subject);

        IEmailConfigurador AgregarA(string from);

        IEmailConfigurador AgregarAttachment(string nombreArchivo);

        IEmailConfigurador AgregarAttachment(string nombreArchivo, string idContenido);

        IEmailEnvio EscribeMensaje(string textoMensaje);
    }

    public interface IEmailEnvio
    {
        void Enviar();
    }
}
