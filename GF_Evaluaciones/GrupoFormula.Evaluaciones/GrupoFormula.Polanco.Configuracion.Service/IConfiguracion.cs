using GrupoFormula.Polanco.Configuracion.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace GrupoFormula.Polanco.Configuracion.Service
{

    [ServiceContract]
    public interface IConfiguracion
    {

        // TODO: agregue aquí sus operaciones de servicio
        #region Interfaces de Menu
        // TODO: agregue aquí sus operaciones de servicio
        [OperationContract]
        List<GrupoMenu> ObtieneDatosMenu(string idioma, string idUsuario, int idApp);
        #endregion

        #region Interfaces de Usuarios
        [OperationContract]
        Usuario SeguridadUsuariosObtieneDatos(FiltrosUsuario filtros);

        [OperationContract]
        int SeguridadUsuarioAgrega(Usuario usuario, int opcion);

        [OperationContract]
        int SeguridadUsuariosElimina(Usuario usuario, int opcion);

        [OperationContract]
        int SeguridadUsuariosEdita(Usuario usuario, int opcion);

        [OperationContract]
        List<RolesPermisosUsuario> SeguridadRolesObtieneDatos(FiltrosRoles filtros);

        [OperationContract]
        int SeguridadRolesMaximoPaginasObtiene(FiltrosRoles filtros);
        #endregion

    }
}
