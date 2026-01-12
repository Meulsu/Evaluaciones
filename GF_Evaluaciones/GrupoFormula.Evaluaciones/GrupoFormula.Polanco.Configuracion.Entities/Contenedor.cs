using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    public class ContenedorEnt
    {
        [DataMember]
        public int Id_Contenedor { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public bool Active { get; set; }

        [DataMember]
        public string Active_Descripcion { get; set; }

    }
}
