using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace GrupoFormula.Polanco.Configuracion.Entities
{
    [DataContract]
    public class Usuario
    {
        [DataMember]
        public string UsuarioId { get; set; }
        [DataMember]
        public int Id_Emisora { get; set; }

        [DataMember]
        public string Emisora { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public DateTime FechaAlta { get; set; }

        [DataMember]
        public string CorreoElectronico { get; set; }

        [DataMember]
        public DateTime UltimoAcceso { get; set; }

        [DataMember]
        public string Preferencias { get; set; }

        [DataMember]
        public string Genero { get; set; }

        [DataMember]
        public byte[] Foto { get; set; }

        [DataMember]
        public string Contraseña { get; set; }

        [DataMember]
        public string IdExterno { get; set; }

        [DataMember]
        public string NumEpleado { get; set; }

        [DataMember]
        public int AccesoASistema { get; set; }

        [DataMember]
        public List<RolesPermisosUsuario> RolesPermisos { get; set; }

        [DataMember]
        public List<RolesEnt> listaRoles { get; set; }

        [DataMember]
        public List<RolesEnt> listaRolesUniverso { get; set; }

    }

    [DataContract]
    public class RolesPermisosUsuario
    {
        [DataMember]
        public string UsuarioId { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string DescripcionRol { get; set; }

        [DataMember]
        public int PermisoId { get; set; }

        [DataMember]
        public string DescripcionPermiso { get; set; }

        [DataMember]
        public int GrupoId { get; set; }

        [DataMember]
        public string DescripcionGrupo { get; set; }

        [DataMember]
        public int ModuloId { get; set; }

        [DataMember]
        public string DescripcionModulo { get; set; }

        [DataMember]
        public int ProcesoId { get; set; }

        [DataMember]
        public string DescripcionProceso { get; set; }

       
    }

    [DataContract]
    public class Emisoras
    {
        [DataMember]
        public int Id_Emisora { get; set; }

        [DataMember]
        public string Descripcion { get; set; }
    }
}
