using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Utilities
{
    public static class IdiomaHelper
    {

        /// <summary>
        /// Valida idiomas 
        /// </summary>
        private static readonly List<string> _idiomasValidos = new List<string> { "af", "af-ZA", "sq", "sq-AL", "gsw-FR", "am-ET", "ar", "ar-DZ", "ar-BH", "ar-EG", "ar-IQ", "ar-JO", "ar-KW", "ar-LB", "ar-LY", "ar-MA", "ar-OM", "ar-QA", "ar-SA", "ar-SY", "ar-TN", "ar-AE", "ar-YE", "hy", "hy-AM", "as-IN", "az", "az-Cyrl-AZ", "az-Latn-AZ", "ba-RU", "eu", "eu-ES", "be", "be-BY", "bn-BD", "bn-IN", "bs-Cyrl-BA", "bs-Latn-BA", "br-FR", "bg", "bg-BG", "ca", "ca-ES", "zh-HK", "zh-MO", "zh-CN", "zh-Hans", "zh-SG", "zh-TW", "zh-Hant", "co-FR", "hr", "hr-HR", "hr-BA", "cs", "cs-CZ", "da", "da-DK", "prs-AF", "div", "div-MV", "nl", "nl-BE", "nl-NL", "en", "en-AU", "en-BZ", "en-CA", "en-029", "en-IN", "en-IE", "en-JM", "en-MY", "en-NZ", "en-PH", "en-SG", "en-ZA", "en-TT", "en-GB", "en-US", "en-ZW", "et", "et-EE", "fo", "fo-FO", "fil-PH", "fi", "fi-FI", "fr", "fr-BE", "fr-CA", "fr-FR", "fr-LU", "fr-MC", "fr-CH", "fy-NL", "gl", "gl-ES", "ka", "ka-GE", "de", "de-AT", "de-DE", "de-LI", "de-LU", "de-CH", "el", "el-GR", "kl-GL", "gu", "gu-IN", "ha-Latn-NG", "he", "he-IL", "hi", "hi-IN", "hu", "hu-HU", "is", "is-IS", "ig-NG", "id", "id-ID", "iu-Latn-CA", "iu-Cans-CA", "ga-IE", "xh-ZA", "zu-ZA", "it", "it-IT", "it-CH", "ja", "ja-JP", "kn", "kn-IN", "kk", "kk-KZ", "km-KH", "qut-GT", "rw-RW", "sw", "sw-KE", "kok", "kok-IN", "ko", "ko-KR", "ky", "ky-KG", "lo-LA", "lv", "lv-LV", "lt", "lt-LT", "wee-DE", "lb-LU", "mk", "mk-MK", "ms", "ms-BN", "ms-MY", "ml-IN", "mt-MT", "mi-NZ", "arn-CL", "mr", "mr-IN", "moh-CA", "mn", "mn-MN", "mn-Mong-CN", "ne-NP", "no", "nb-NO", "nn-NO", "oc-FR", "or-IN", "ps-AF", "fa", "fa-IR", "pl", "pl-PL", "pt", "pt-BR", "pt-PT", "pa", "pa-IN", "quz-BO", "quz-EC", "quz-PE", "ro", "ro-RO", "rm-CH", "ru", "ru-RU", "smn-FI", "smj-NO", "smj-SE", "se-FI", "se-NO", "se-SE", "sms-FI", "sma-NO", "sma-SE", "sa", "sa-IN", "sr", "sr-Cyrl-BA", "sr-Cyrl-SP", "sr-Latn-BA", "sr-Latn-SP", "nso-ZA", "tn-ZA", "si-LK", "sk", "sk-SK", "sl", "sl-SI", "es", "es-AR", "es-BO", "es-CL", "es-CO", "es-CR", "es-DO", "es-EC", "es-SV", "es-GT", "es-HN", "es-MX", "es-NI", "es-PA", "es-PY", "es-PE", "es-PR", "es-ES", "es-US", "es-UY", "es-VE", "sv", "sv-FI", "sv-SE", "syr", "syr-SY", "tg-Cyrl-TJ", "tzm-Latn-DZ", "ta", "ta-IN", "tt", "tt-RU", "te", "te-IN", "th", "th-TH", "bo-CN", "tr", "tr-TR", "tk-TM", "ug-CN", "uk", "uk-UA", "wen-DE", "ur", "ur-PK", "uz", "uz-Cyrl-UZ", "uz-Latn-UZ", "vi", "vi-VN", "cy-GB", "wo-SN", "sah-RU", "ii-CN", "yo-NG" };

        /// <summary>
        /// _idiomas: Solo incluye los idiomas que se están implementando
        /// </summary>
        private static readonly List<string> _idiomas = new List<string>
        {
            "es", // El primer idioma es el predeterminado
            "en-US", // Inglés, Idioma neutral
        };

        /// <summary>
        /// Devuelve "true" si el idioma es de derecha a izquierda. De lo contrario, "false".
        /// </summary>
        public static bool EsDerechaAIzquierda()
        {
            return System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.IsRightToLeft;
        }

        /// <summary>
        /// Devuelve un nombre de idioma válido basado en el parámetro "nombre". Si "nombre" no es válido, devuelve la cultura predeterminada "en-US"
        /// </summary>
        /// <param name="nombre" />Nombre del idioma (por ejemplo, en-US)</param>
        public static string ObtieneIdiomaImplementado(string nombre)
        {
            // Se segura de que no es nulo
            if (string.IsNullOrEmpty(nombre))
            {
                return ObtieneIdiomaPredeterminado(); // devuelve el idioma predeterminado
            }

            // se asegura de que el primer idioma es válido
            if (_idiomasValidos.Where(c => c.Equals(nombre, StringComparison.InvariantCultureIgnoreCase)).Count() == 0)
            {
                return ObtieneIdiomaPredeterminado(); // Devuelve el Idioma predeterminado si no es válido si se implementa, acepta
            }

            if (_idiomas.Where(c => c.Equals(nombre, StringComparison.InvariantCultureIgnoreCase)).Count() > 0)
            {
                return nombre; // Aceptarlo Encuentra una coincidencia cercana. Por ejemplo, si tiene "en-US" definido y 
                               // el usuario solicita "en-GB", la función devolverá la coincidencia que es "en-US"  
                               // porque al menos el idioma es el mismo (es decir, Inglés).
            }

            var n = ObtieneIdiomaNeutral(nombre);

            foreach (var c in _idiomas)
            {
                if (c.StartsWith(n))
                {
                    return c;
                }
            }

            // de lo contrario 
            // No está implementado
            return ObtieneIdiomaPredeterminado(); // Como no se encontró la coincidencia, devuelve el idioma predeterminado, 
        }

        /// <summary>
        /// ObtieneIdiomaPredeterminado: Busca el idioma predeterminado
        /// </summary>
        /// <returns>Idioma predeteminado</returns>
        public static string ObtieneIdiomaPredeterminado()
        {
            return _idiomas[0]; // devuelve el idioma predeterminado
        }

        /// <summary>
        /// ObtieneIdiomaActual: Busca el idioma selecionado actualmente
        /// </summary>
        /// <returns>Idioma selecionado actualmente</returns>
        public static string ObtieneIdiomaActual()
        {
            return Thread.CurrentThread.CurrentCulture.Name;
        }

        /// <summary>
        /// ObtieneIdiomaNeutralActual: Obtiene el idioma actual que no es predeterminado
        /// </summary>
        /// <returns>Devuelve el idioma seleccionado actual no predeterminado</returns>
        public static string ObtieneIdiomaNeutralActual()
        {
            return ObtieneIdiomaNeutral(Thread.CurrentThread.CurrentCulture.Name);
        }

        /// <summary>
        /// ObtieneIdiomaNeutral: Obtiene el idioma no predetetminado
        /// </summary>
        /// <param name="nombre">Recibe el nombre del leguaje no predetetminado</param>
        /// <returns></returns>
        public static string ObtieneIdiomaNeutral(string nombre)
        {
            if (!nombre.Contains("-"))
            {
                return nombre;
            }

            return nombre.Split('-')[0]; // Lee la primera parte solamente. P.ej. "En", "es"
        }
    }
}
