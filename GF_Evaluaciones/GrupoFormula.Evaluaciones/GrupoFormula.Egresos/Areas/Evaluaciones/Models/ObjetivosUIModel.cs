using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace GrupoFormula.Evaluaciones.Areas.Evaluaciones.Models
{
    public class ObjetivosUIModel
    {
        public int EvaluacionId { get; set; }
        public int DetalleId { get; set; }
        public int ObjetivoId { get; set; }
        public string Descripcion { get; set; }
        public string Estatus { get; set; }
        public string Como { get; set; }
        public string Medicion { get; set; }
        public int Peso { get; set; }
        public int CalificacionPropia { get; set; }
        public string CalificacionJefe { get; set; }
        public string Comentarios { get; set; }
        public string MisJustificaciones { get; set; }
        public string ComentariosJefe { get; set; }
        public string ComentariosGenerales { get; set; }
        public int NumeroEmpleado { get; set; }
        public DateTime FechaCalificacion { get; set; }
        public string NombreEmpleado { get; set; }
        public int NumeroEmpleadoJefe { get; set; }
        public int RowNum { get; set; }
        public int SumaPeso { get; set; }
        public int NumEvaluador { get; set; }
        public int Tipo { get; set; }
        public decimal Compensacion { get; set; }
        public decimal Bono { get; set; }
        public int Actividades { get; set; }
        public int EstatusId { get; set; }
        public int IdPeriodo { get; set; }
        public int TipoCalif { get; set; }
        public string Area { get; set; }
        public string Departamento { get; set; }
        public string IdTipoObjetivo { get; set; }
        public DateTime FechaCumplimiento { get; set; }
        public int IdTipoRevision { get; set; }
        public int iClavePeriodo { get; set; }
        public string EstatusPeriodo { get; set; }
        public List<SubActividadesUIModel> SubActividadesCont { get; set; }
        public List<ActividadesUIModel> ActividadesCont { get; set; }
        public List<AyudaToltip> listAyudaTooltip { get; set; }
        public List<ComportamientoEvaluacion> listComportamientos { get; set; }
        public string NombreJefe { get; set; }
        public string NombreCorto { get; set; }
        public decimal PromedioObjetivo { get; set; }
        public decimal PromedioComp { get; set; }
        public string Rango { get; set; }
        public string ComentariosJefeFeed { get; set; }

    }



    public class SubActividadesUIModel
    {
        public int ActividadId { get; set; }
        public int ObjetivoId { get; set; }
        public int EvaluacionId { get; set; }
        public int PeriodoId { get; set; }
        public int idPeriodo { get; set; }
        public string PeriodoDesc { get; set; }
        [Required(ErrorMessage = "El campo es obligatorio")]
        public string Descripcion { get; set; }
        public int NumeroEmpleado { get; set; }
        public string Comentarios { get; set; }
        public string Observaciones { get; set; }
        public int RowNum { get; set; }
        public int IdGrupo { get; set; }
        public int EstatusId { get; set; }
        public int Avance { get; set; }
        public int AutoEval { get; set; }
        public int Calificacion { get; set; }
        public List<AyudaToltip> listTooltip { get; set; }

    }

    public class SubObjetivosPeriodoUIModel
    {
        public int RowNum { get; set; }
        public int IdEvalPeriodo { get; set; }
        public int IdEvaluacion { get; set; }
        public int NumEmpleado { get; set; }
        public int idperiodo { get; set; }
        public string vDescripcion { get; set; }
        public decimal CalfPeriodo { get; set; }
        public string ComentPeriodo { get; set; }
        [DataType(DataType.Currency)]
        public decimal Compensacion { get; set; }
        [DataType(DataType.Currency)]
        public decimal Bono { get; set; }
        public int Estatus { get; set; }
        public int Tipo { get; set; }
        public int IdTipoRevision { get; set; }
        public string tipo_evaluacion { get; set; }
        //public static decimal TruncateDecimal(decimal value, int precision)
        //{
        //    decimal dectruncatedecimal = 0;
        //    dectruncatedecimal = ((long)Math.Truncate(((decimal)Math.Pow(10, precision)) * value)) / ((decimal)Math.Pow(10, precision));

        //    return dectruncatedecimal;
        //}
    }

    public class SubObjetivosEvaluarUIModel
    {
        public int RowNum { get; set; }
        public int ObjetivoId { get; set; }
        public string Descripcion { get; set; }
        public int Peso { get; set; }
        public int CalificacionPropia { get; set; }
        public string CalificacionJefe { get; set; }
        public string ComentariosJefe { get; set; }
        public string NombreEmpleado { get; set; }
        public int NumeroEmpleadoJefe { get; set; }
        public string NombreJefe { get; set; }
        public string NombreCorto { get; set; }
        public int IdComportamientoEval { get; set; }
        public int EstatusId { get; set; }
    }

    public class ActividadesUIModel
    {
        public int RowNum { get; set; }
        public int ActividadId { get; set; }
        public int ObjetivoId { get; set; }
        public int EvaluacionId { get; set; }
        [Required(ErrorMessage = "El Combo es obligatorio")]
        public int PeriodoId { get; set; }
        public string PeriodoDesc { get; set; }
        [Required(ErrorMessage = "El campo de Descripcion es obligatorio")]
        public string Descripcion { get; set; }
        public int NumeroEmpleado { get; set; }
        [Required(ErrorMessage = "El campo de calificacion es obligatorio")]
        public int Calificacion { get; set; }
        public string Comentarios { get; set; }
        public string Observaciones { get; set; }
        public int Avance { get; set; }
        public int AutoEval { get; set; }
        public int idPeriodo { get; set; }
        public int Estatus { get; set; }
        public List<AyudaToltip> listAyudaTooltip { get; set; }

    }

    public class ObjetivosMedicionUIModel
    {
        public int EvaluacionId { get; set; }
        public int ObjetivoMedId { get; set; }
        public string Descripcion { get; set; }
        public string Como { get; set; }
        public string Medicion { get; set; }
        public int Peso { get; set; }
        public int NumeroEmpleado { get; set; }
        public int NumeroSupervisor { get; set; }
        public string NombreEmpleado { get; set; }
        public string TipoEvaluador { get; set; }
        public int Eval { get; set; }
        public int RowNum { get; set; }
        public string IdTipoObjetivo { get; set; }
        public DateTime FechaCumplimiento { get; set; }

    }

    public class EvaluacionUIModel
    {
        public int EvaluacionId { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int MinObjetivos { get; set; }
        public int MaxObjetivos { get; set; }
        public int Tipo { get; set; }
        public string TipoDesc { get; set; }
        public int iClavePeriodo { get; set; }
        public int iEval1 { get; set; }
        public int iEval2 { get; set; }
        public int iRH { get; set; }
        public string NombreTipoEval1 { get; set; }
        public string Evaluador1 { get; set; }
        public string NombreTipoEval2 { get; set; }
        public string Evaluador2 { get; set; }
        public string RecursosHumanos { get; set; }
        public string NombreRH { get; set; }
        public DateTime FechaAlta { get; set; }
        public string UsuarioId { get; set; }
        public string Temporal { get; set; }
        public bool Actividades { get; set; }
        public int TipoRevision { get; set; }
        public int IdTipo { get; set; }
        public int Estatus { get; set; }
        public int EstatusEval { get; set; }
    }

    public class EvaluacionDetalleUIModel
    {
        public int EvaluacionId { get; set; }
        public int DetalleId { get; set; }
        public int compania { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string Puesto { get; set; }
        public string Compania { get; set; }
        public string NumeroEmpleadoJefe { get; set; }
        public string NombreJefe { get; set; }
        public string Boton { get; set; }
        public int EstatusId { get; set; }
        public string Estatus { get; set; }
        public int Calificacion { get; set; }
        public string Objetivo { get; set; }
        public string Area { get; set; }
        public string Departamento { get; set; }
        public int Tipo { get; set; }
        public string Bloqueo { get; set; }
        public int BloqueoCalif { get; set; }
        public int Actividades { get; set; }
        public string DescripcionEv { get; set; }
        public int TipoCalif { get; set; }
        public List<SubObjetivosPeriodoUIModel> SubObjetivoPeriodoCont { get; set; }
        public List<ObjetivosUIModel> SubObjetivoEvaluarCont { get; set; }
        public int EstatusEva { get; set; }
        public int IdTipoRevision { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
        public string TipoRevision { get; set; }
        public string ComentariosRechazo { get; set; }
        public int Autorizado { get; set; }
        public string Agregado { get; set; }
        public int IdComportamientoEval { get; set; }
        public string NombreCorto { get; set; }
        public decimal Promedio { get; set; }
        public decimal PromedioComp { get; set; }
        public decimal PromedioObj { get; set; }
        public string Rango { get; set; }
        public int MinObjetivos { get; set; }
        public string Competencia { get; set; }
        public int Row { get; set; }
        public int EstatusPeriodo { get; set; }
        public int Autoevaluacion { get; set; }
        public int TipoDNC { get; set; }
    }

    public class MedicionEmpleadosUIModel
    {
        public int MedEmpid { get; set; }
        public int EvaluacionId { get; set; }
        public int NumEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public int IdPeriodo { get; set; }
        public List<SubObjetivosPeriodoUIModel> SubObjetivoPeriodoCont { get; set; }
        public int EstatusFinal { get; set; }
        public int BloqueoCalif { get; set; }

    }

    public class SupervisorUImodel
    {
        public int NumEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
    }

    public class EvaluadoresUImodel
    {
        public int EvaluadorID { get; set; }
        public string NombreEvaluador { get; set; }
    }

    public class TipoUIModel
    {
        public int TipoId { get; set; }
        public string Descripcion { get; set; }
    }

    public class TemporalidadUImodel
    {
        public int ClavePeriodo { get; set; }
        public string DescripcionClave { get; set; }
    }

    public class AreaUImodel
    {
        public string Id_Area { get; set; }
        public string Area { get; set; }
    }
    public class ListaNoDeseada
    {
        public int NumeroEmpleado { get; set; }
        public string Nombre { get; set; }
    }
    public class DeptoUImodel
    {
        public string Id_Depto { get; set; }
        public string Departamento { get; set; }
        public string Id_Area { get; set; }
    }

    public class PeriodoUImodel
    {
        public int idPeriodo { get; set; }
        public string Descripcion { get; set; }
    }
    public class TipoObjetivoUImodel
    {
        public int IdTipoObjetivo { get; set; }
        public string Descripcion { get; set; }
        public int MaxObjetivos { get; set; }
    }
    public class AyudaToltip
    {
        public int IdToltip { get; set; }
        public string Descripcion { get; set; }
    }

    public class TipoRevision
    {
        public int IdTipo { get; set; }
        public string Descripcion { get; set; }
    }


    public class EstatusObjetivos
    {
        public int EstatusId { get; set; }
        public string Descripcion { get; set; }
    }

    public class ColaboradoresEva
    {
        public int NumeroEmpleado { get; set; }
        public string Nombre { get; set; }
    }


    public class Reporte
    {
        public int NumEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Como { get; set; }
        public string Medicion { get; set; }
        public int Peso { get; set; }
        public DateTime FechaCumplimiento { get; set; }
        public string Autorizado { get; set; }
        public int AutoEvaluacion { get; set; }
        public string JustificacionEmpleado { get; set; }
        public int Calificacion_Jefe { get; set; }
        public string Comentarios_Jefe { get; set; }
        public string Justificacion { get; set; }
        public DateTime FechaAlta { get; set; }
        public int CalificacionAct { get; set; }
        public string Comentarios_JefeAct { get; set; }
        public string Evaluacion { get; set; }
        public decimal Promedio { get; set; }
        public decimal Promedio_jefe { get; set; }
        public decimal Promedio_objetivo { get; set; }
        public decimal Promedio_competencia { get; set; }
        public string Feedback { get; set; }
        public string Rango { get; set; }


    }

    public class RangoCalif
    {
        public string Rango { get; set; }
        public decimal Promedio { get; set; }
    }

    public class ComportamientoEvaluacion
    {
        public int IdComportamiento { get; set; }
        public string DescripcionComportamiento { get; set; }
        public int Respuesta { get; set; }
    }

    public class PuestosJefe
    {
        public string  clave_puesto { get; set; }
        public string  puesto { get; set; }
        public int Conteo { get; set; }
        public int Revision { get; set; }
    }

    public class CompetenciaTecnica_DNC
    {
        public int IdCompetenciaTecnica { get; set; }
        public string Descripcion { get; set; }
    }

    public class HabilidadTecnica_DNC
    {
        public int IdHabildiad { get; set; }
        public string Descripcion { get; set; }
        public int IdCompetenciaTecnica { get; set; }

    }

    public class DesarrollosInternos_DNC
    {
        public int IdDesarrollo { get; set; }
        public string Descripcion { get; set; }
    }

    public class AreaConocimiento_DNC
    {
        public int IdAreaConoc { get; set; }
        public string Descripcion { get; set; }
    }

    public class HabilidadConocimiento_DNC
    {
        public int IdHabilidad { get; set; }
        public string Descripcion { get; set; }
        public int IdAreaConoc { get; set; }

    }
    public class CompetenciaBlanda_DNC
    {
        public int IdCompetenciaBlanda { get; set; }
        public string Descripcion { get; set; }
    }

    public class ComportamientoBlanda_DNC
    {
        public int IdComportamiento { get; set; }
        public string Descripcion { get; set; }
        public int IdCompetencia { get; set; }

    }

    public class ConsecuenciaIdentificada_DNC
    {
        public int IdConsecuencia { get; set; }
        public string Descripcion { get; set; }
        public string Tooltip { get; set; }

    }

    public class NivelDominioActual
    {
        public int IdNivelActual { get; set; }
        public string Descripcion { get; set; }

    }

    public class NivelDominioEsperado
    {
        public int IdNivelEsperado { get; set; }
        public string Descripcion { get; set; }

    }
    public class NivelImportancia
    {
        public int IdNivelImportancia { get; set; }
        public string Descripcion { get; set; }

    }
    public class NivelUrgencia
    {
        public int IdNivelUrgencia { get; set; }
        public string Descripcion { get; set; }

    }


    public class ListadoEspeializacion
    {
        public string clave_puesto { get; set; }
        public int Empleado { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public string Sede { get; set; }

    }

    public class ConocimientosTecnicos_DNC
    {
        public int IdConocmientoTecnico { get; set; }
        public int NumEmpleadoAlta { get; set; }
        public string ClavePuesto { get; set; }
        public string NombreResponsable { get; set; }
        public string Puesto { get; set; }
        public int TieneConoc { get; set; }
        public int IdCompetencia { get; set; }
        public string CompetenciaTecnica { get; set; }
        public string OtroCompetencia { get; set; }
        public int IdHabilidad { get; set; }
        public string HabilidadTecnica { get; set; }
        public string OtroHabilidad { get; set; }
        public int IdDesarrolloInterno { get; set; }
        public string DesarrolloInternos { get; set; }
        public string OtroDesarrolloInterno { get; set; }
        public int IdNivelDominioActual { get; set; }
        public string NivelDominioActual { get; set; }
        public int IdNivelDominioEsperado { get; set; }
        public string NivelDominioEsperado { get; set; }
        public string DetallesAdic { get; set; }
        public int IdNivelImportancia { get; set; }
        public string NivelImportancia { get; set; }
        public int IdNivelUrgencia { get; set; }
        public string NivelUrgencia { get; set; }
        public int Autorizado { get; set; }
        public int Rechazado { get; set; }
    }

    public class ConteoAvancePuestos
    {
        public string clave_puesto { get; set; }
       
    }

    public class ConocimientosEspecializados_DNC
    {
        public int IdConocmientoEspecializado { get; set; }
        public int NumEmpleadoAlta { get; set; }
        public string ClavePuesto { get; set; }
        public int TieneConoc { get; set; }
        public int IdAreaCon { get; set; }
        public string AreaConocimiento { get; set; }
        public int IdHabilidad { get; set; }
        public string HabilidadTecnica { get; set; }
        public string OtroHabilidad { get; set; }
        public int IdNivelDominioActual { get; set; }
        public string NivelDominioActual { get; set; }
        public int IdNivelDominioEsperado { get; set; }
        public string NivelDominioEsperado { get; set; }
        public string DetallesAdic { get; set; }
        public int IdNivelImportancia { get; set; }
        public string NivelImportancia { get; set; }
        public int IdNivelUrgencia { get; set; }
        public string NivelUrgencia { get; set; }
        public int Autorizado { get; set; }
        public int Rechazado { get; set; }
    }

    public class ConocimientosBlandos_DNC
    {
        public int IdConocmientoBlandos { get; set; }
        public int NumEmpleadoAlta { get; set; }
        public string ClavePuesto { get; set; }
        public int TieneConoc { get; set; }
        public int IdCompetenciaBlanda { get; set; }
        public string CompetenciaBlanda { get; set; }
        public int IdComportamientoBlanda { get; set; }
        public string ComportamientoBlanda { get; set; }
        public string OtroComportamientoBlando { get; set; }
        public int IdNivelDominioActual { get; set; }
        public string NivelDominioActual { get; set; }
        public int IdNivelDominioEsperado { get; set; }
        public string NivelDominioEsperado { get; set; }
        public string DetallesAdic { get; set; }
        public int IdNivelImportancia { get; set; }
        public string NivelImportancia { get; set; }
        public int IdNivelUrgencia { get; set; }
        public string NivelUrgencia { get; set; }
        public int IdConsecuencia { get; set; }
        public string Consecuencia { get; set; }
        public int Autorizado { get; set; }
        public int Rechazado { get; set; }

    }

    public class SeguimientoEstatus
    {
        public int IdEstatus { get; set; }
        public string Estatus { get; set; }

    }

    public class ProgramacionFormacionDNC
    {
        public int IdPrograma { get; set; }
        public int NumEmpleadoAlta { get; set; }
        public int Empleado { get; set; }
        public string Clave_puesto { get; set; }
        public string puesto { get; set; }
        public string Nombre_Completo { get; set; }
        public string EspecialistaDetalle { get; set; }
        public int Autorizado { get; set; }
        public int Rechazado { get; set; }

    }

    public class ListotalEmpleadoConcTecnico
    {
        public int IdHabilidad { get; set; }
        public string Habilidad { get; set; }
        public int IdNivelUrgencia { get; set; }
        public string NivelUrgencia { get; set; }
        public int IdCompetencia { get; set; }
        public string Competencia { get; set; }
        public int IdNivelDominioActual { get; set; }
        public int IdNivelDominioEsperado { get; set; }
        public string ClavePuesto { get; set; }
        public string Puestos { get; set; }
        public string IdConocimientos { get; set; }
        public int Autorizado { get; set; }
        public int Rechazado { get; set; }

    }

    public class ListaPuestosDirector
    {
        public string clave_puesto { get; set; }
        public string puesto { get; set; }
        public string nombre_completo { get; set; }
        public int empleado { get; set; }
        public int Estatus { get; set; }
        public int Revision { get; set; }
        public List<PuestosJefe> SubPuestosJefeCont{ get; set; }

    }

    public class ListaGraficaDirector
    {
        public string clave_puesto { get; set; }
        public string puesto { get; set; }
        public int TotalPuestos { get; set; }
        public int TotalHechos { get; set; }
        public int empleado { get; set; }

    }

    public class InfoTrimestralComp
    {
        public string Nombre { get; set; }
        public int NumEmpleado { get; set; }
        public int NumeroEmpleadoJefe { get; set; }
        public int EvaluacionId { get; set; }
        public string Evaluacion { get; set; }
        public int Bono { get; set; }
        public decimal Compensacion { get; set; }
        public int Puntualidad { get; set; }
        public int Asistencia { get; set; }
        public int Desempeño { get; set; }
        public int Herramientas { get; set; }

    }

    public class InfoMensualPresupuesto
    {
        public int NumEmpleado { get; set; }
        public int NumeroEmpleadoJefe { get; set; }
        public decimal Presupuesto { get; set; }
        public decimal PresupuestoCapital { get; set; }
      
    }

}