using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class FiltrosUsuario
    {
        [DataMember]
        public string Usuario { get; set; }

        [DataMember]
        public string Contraseña { get; set; }

        [DataMember]
        public bool ValidaContraseña { get;set;}

        [DataMember]
        public int AplicacionId { get; set; }

        [DataMember]
        public int OpcionConsulta { get; set; }


    }

    [DataContract]
    public class FiltrosRoles
    {
        [DataMember]
        public string Usuario { get; set; }

        [DataMember]
        public string Contraseña { get; set; }

        [DataMember]
        public int NumeroPagina { get; set; }

        [DataMember]
        public int TamañoPagina { get;set; }

        [DataMember]
        public int Opcion { get; set; }
    }
}
