using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Utilities
{
    public enum NivelesMenu
    {
        Grupo = 2,
        Modulo = 1,
        Proceso = 0
    }

    /// <summary>
    /// TipoDatosUsuario (Consuta de acceso al numero de sistema, roles y permisos)
    /// </summary>
    public enum TipoDatosUsuario
    {
        ConsultaSistema = 0,
        ConsultaAccesoRolesPermisos = 1
    }

    /// <summary>
    /// Datos (maestro y detalle de los usuarios firmados)
    /// </summary>
    public enum DatosUsuario
    {
        InfoUsuario = 0,
        RolesPermisos = 1
    }

    /// <summary>
    /// Campos que componen los datos principales de usuario
    /// </summary>
    public enum CamposUsuario
    {
        UserId = 0,
        Name = 1,
        InsertDate = 2,
        eMail = 3,
        LastAccess = 4,
        Preferences = 5,
        Gender = 6,
        Photo = 7,
        Password = 8,
        IdExterno = 9,
        NumEmpleado= 10


    }


    /// <summary>
    /// Llamada del store procedure que devuelve registros paginados (por bloques)
    /// </summary>
    public enum OpcionesPaginacion
    {
        TotalPaginas = 0,
        BloquesRegistros = 1
    }

}
