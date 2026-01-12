using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace GrupoFormula.Polanco.Utilities
{
    public static class Seguridad
    {
        /// <summary>
        /// Encripta la cadena de texto que representa la contraseña
        /// </summary>
        /// <param name="cadenaAencriptar">Cadena a encriptar</param>
        /// <returns>Cadena encriptada</returns>
        public static string EncriptarCadena(this string cadenaAencriptar)
        {
            string result = string.Empty;

            byte[] encriptado = System.Text.Encoding.Unicode.GetBytes(cadenaAencriptar);
            result = Convert.ToBase64String(encriptado);

            return result;
        }

        /// <summary>
        /// Des-Encripta la cadena de texto que represenata la contraseña
        /// </summary>
        /// <param name="cadenaAdesencriptar">Cadena a desencriptar</param>
        /// <returns>Cadena des-encriptada</returns>
        public static string DesEncriptarCadena(this string cadenaAdesencriptar)
        {
            string result = string.Empty;

            byte[] desencriptado = Convert.FromBase64String(cadenaAdesencriptar);
            //result = System.Text.Encoding.Unicode.GetString(decryted, 0, decryted.ToArray().Length);
            result = System.Text.Encoding.Unicode.GetString(desencriptado);

            return result;
        }
    }

    public class UsuarioMembership : MembershipUser
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public DateTime InsertDate { get; set; }
        public string eMail { get; set; }
        public DateTime LastAccess { get; set; }
        public string Preferences { get; set; }
        public string Gender { get; set; }
        public byte[] Photo { get; set; }
        public string Password { get; set; }

        public UsuarioMembership(string providerName, string name, object providerUserKey, string email, string passwordQuestion, string comment, bool isApproved, bool isLockedOut, DateTime creationDate, DateTime lastLoginDate, DateTime lastActivityDate, DateTime lastPasswordChangedDate, DateTime lastLockoutDate) : base(providerName, name, providerUserKey, email, passwordQuestion, comment, isApproved, isLockedOut, creationDate, lastLoginDate, lastActivityDate, lastPasswordChangedDate, lastLockoutDate)
        {
            UserId = "";
            Name = "";
            InsertDate = DateTime.Parse("");
            eMail = "";
            LastAccess = DateTime.Parse("");
            Preferences = "";
            Gender = "";
            Photo = null;
            Password = "";
        }
    }
}
