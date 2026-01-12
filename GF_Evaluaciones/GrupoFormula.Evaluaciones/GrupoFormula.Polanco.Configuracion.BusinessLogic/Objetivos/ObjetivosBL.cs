using GrupoFormula.Polanco.Configuracion.DataAccess;
using GrupoFormula.Polanco.Configuracion.DataAccess.Objetivos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrupoFormula.Polanco.Configuracion.BusinessLogic.Objetivos
{
    public class ObjetivosBL : IDisposable
    {
        #region Variables y propiedades
        string CadenaConexion { get; set; }
        #endregion
        public ObjetivosBL(string cadenaConexion)
        {
            CadenaConexion = cadenaConexion;
        }

        public DataTable ObtenerEvaluacion(int NumeroEmpleado, int Tipo)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerEvaluacion(NumeroEmpleado, Tipo);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerEvaluacionJefe(int NumeroEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerEvaluacionJefe(NumeroEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerObjetivo(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo, int Bandera)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerObjetivo(NumeroEmpleado, EvaluacionId, IdPeriodo, Bandera);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;
        }

        public DataTable ObtenerEmpleado(int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerEmpleado(NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerListaColaboradores(int NumEmpleado, int EvaluacionId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerListaColaboradores(NumEmpleado, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }
            return dt;

        }


        public string ObjetivosCRUD(int Action, int ObjetoId, int EvalucionId, string Descripcion, string Como, string Medicion, int Peso, int Calificacion, int CalificacionJefe, string Comentarios, int NumEmpleado, string Comentarios_Jefe, int Bandera, int EstatusMed, int NumEvaluador, int ValBandera, int IdPeriodo, string TipoObj, string FechaCumpl, int TipoCal, int ActualizadoPor, string MiJusti)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.ObjetivosCRUD(Action, ObjetoId, EvalucionId, Descripcion, Como, Medicion, Peso, Calificacion, CalificacionJefe, Comentarios, NumEmpleado, Comentarios_Jefe, Bandera, EstatusMed, NumEvaluador, ValBandera, IdPeriodo, TipoObj, FechaCumpl, TipoCal, ActualizadoPor, MiJusti);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string UpdateListadoColb(int Action, int NumEmpleado, int EvaluacionId, string Comentarios_Jefe, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.UpdateListadoColb(Action, NumEmpleado, EvaluacionId, Comentarios_Jefe, CalJefe, idPeriodo, Bono);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerEvaluadores_Jefes(int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerEvaluadores_Jefes(NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtieneSubObjetivosPeriodo(int NumEmpleado, int EvaluacionId)
        {

            DataTable dt = new DataTable();


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtieneSubObjetivosPeriodo(NumEmpleado, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string ObtenerBloqueoCalob(string NumEmpleado, int EvaluacionId)
        {

            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {

                    Resultado = logic.ObtenerBloqueoCalob(NumEmpleado, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string ObtenerNombre(int NumeroEmpleado, int Año)
        {
            string Resultado = string.Empty;


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.ObtenerNombre(NumeroEmpleado, Año);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerTooltip()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerTooltip();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerTipoRevision()
        {
            DataTable dt = new DataTable();


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerTipoRevision();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string MandarMensajeCancel(int NumEmpleado, int EvaluacionId, string Observaciones)
        {
            string Resultado = string.Empty;


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.MandarMensajeCancel(NumEmpleado, EvaluacionId, Observaciones);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }


            return Resultado;

        }
        public string MandarMensaAutoEval(int NumEmpleado, int EvaluacionId)
        {
            string Resultado = string.Empty;


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.MandarMensaAutoEval(NumEmpleado, EvaluacionId);
                }
            }

            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }



        public string AutorizadoEmpleados(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.AutorizadoEmpleados(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;


        }

        public DataTable ObtenerReporte(int EvaluacionId, int Tipo, int PeriodoId)
        {

            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerReporte(EvaluacionId, Tipo, PeriodoId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }


        public string AddUpdCalificacionRango(int EvaluacionId, int NumJefe, int Numempleado, decimal Promedio, decimal PromedioComp, string Rango, decimal PromedioObj, int Idcomportamiento, List<ComportamientoResEval> lstresp, List<ObjetivosResEval> lstrespObj)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AddUpdCalificacionRango(EvaluacionId, NumJefe, Numempleado, Promedio, PromedioComp, Rango, PromedioObj, Idcomportamiento, lstresp, lstrespObj);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerColabRango(string Rango, int EvaluacionId, int NumJefe)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerColabRango(Rango, EvaluacionId, NumJefe);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;


        }

        public DataTable ObtenerCuestionarioEvalJefe_2(int NumEmpleado, int EvaluacionId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerCuestionarioEvalJefe_2(NumEmpleado,EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerRespuestaComportamiento(int NumEmpleado, int IdEval, int IdComportamiento)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerRespuestaComportamiento(NumEmpleado, IdEval, IdComportamiento);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public string GuardarEvalNuevo(int NumEmpleado, int ObjetivoId, int Calif, string Comentarios)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.GuardarEvalNuevo(NumEmpleado,ObjetivoId,Calif,Comentarios);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerInfoTrimestralCompetencia(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerInfoTrimestralCompetencia(NumeroEmpleado, EvaluacionId, IdPeriodo);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;
        }

        public DataTable ObtenerMensualPresupuesto(int NumeroEmpleado, int EvaluacionId, Nullable<int> IdPeriodo)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerMensualPresupuesto(NumeroEmpleado, EvaluacionId, IdPeriodo);
                }

            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;
        }


        public string UpdateListadoColbTrimestralPm(int NumEmpleado, int EvaluacionId, Nullable<decimal> CalJefe, Nullable<int> idPeriodo, Nullable<decimal> Bono, int Puntualidad, int Asistencia, int Desempeño, int Herramientas)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.UpdateListadoColbTrimestralPm(NumEmpleado, EvaluacionId, CalJefe, idPeriodo, Bono,Puntualidad,Asistencia,Desempeño,Herramientas);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        #region DNC
        public DataTable ObtenerPuestosJefe(int NumeroEmpleadoAlta, int EstatusDNC)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerPuestosJefe(NumeroEmpleadoAlta, EstatusDNC);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerCompetenciaTenica_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerCompetenciaTenica_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerHabilidadTecnica_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerHabilidadTecnica_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerDesarrollosInternos_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerDesarrollosInternos_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerAreaConocimiento_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerAreaConocimiento_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerHabilidadConocimiento_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerHabilidadConocimiento_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerCompetenciaBlanda_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerCompetenciaBlanda_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerComportamientoBlanda_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerComportamientoBlanda_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerConsecuenciaIdentificada_DNC()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerConsecuenciaIdentificada_DNC();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerNivelDominioActual()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerNivelDominioActual();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenernNivelDominioEsperado()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenernNivelDominioEsperado();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerNivelImportancia()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerNivelImportancia();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerNivelUrgencia()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerNivelUrgencia();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerConocimientosTecnicos_DNC(string ClavePuesto, int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerConocimientosTecnicos_DNC(ClavePuesto, NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public string AddConocimientoTecnico(int NomEmpleadoAlta, string ClavePuesto, int TieneConoc, List<ConocimientosTecnicos_DNC_Table> lstresp)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AddConocimientoTecnico(NomEmpleadoAlta, ClavePuesto, TieneConoc, lstresp);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public string CRUDConocimientoTecnico(int Action, int IdConocmientoTecnico, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia, string Puesto, int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.CRUDConocimientoTecnico(Action, IdConocmientoTecnico, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdCompetencia, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, Puesto, BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public string CRUDConocimientoEspecializado(int Action, int IdConocmientoEspecializado, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdAreaConoc, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia, string Puesto, int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.CRUDConocimientoEspecializado(Action, IdConocmientoEspecializado, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdAreaConoc, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, Puesto, BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public string CRUDConocimientoBlando(int Action, int IdConocmientoBlandos, int NomEmpleadoAlta, int NumJefe, string ClavePuesto, int TieneConoc, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, string DetallesAdic, int IdNivelImportancia, int IdNivelUrgencia, int IdConsecuencia, string Puesto, int BanderaDirec)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.CRUDConocimientoBlando(Action, IdConocmientoBlandos, NomEmpleadoAlta, NumJefe, ClavePuesto, TieneConoc, IdCompetenciaBlanda, IdComportamientoBlando, OtroComportamientoBlando, IdNivelDominioActual, IdNivelDominioEsperado, DetallesAdic, IdNivelImportancia, IdNivelUrgencia, IdConsecuencia, Puesto, BanderaDirec);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        public DataTable ObtenerConocimientosEspecializados_DNC(string ClavePuesto, int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerConocimientosEspecializados_DNC(ClavePuesto, NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerConocimientosBlandos_DNC(string ClavePuesto, int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerConocimientosBlandos_DNC(ClavePuesto, NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerListadoEspecializacion(int NumEmpleado, int EstatusDNC)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerListadoEspecializacion(NumEmpleado, EstatusDNC);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerConteoAvancePuestos(int tipo, int NumEmpleadoAlta)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerConteoAvancePuestos(tipo, NumEmpleadoAlta);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string TerminarEspecialista(int NumEmpleadoAlta, int TipoDNC)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.TerminarEspecialista(NumEmpleadoAlta, TipoDNC);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public DataTable ObtenerSeguimientoEstatus(int NumEmpleadoAlta)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerSeguimientoEstatus(NumEmpleadoAlta);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string AddUpdateSeguimientoSolDNC(int NumEmpleadoAlta, int IdEstatus)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AddUpdateSeguimientoSolDNC(NumEmpleadoAlta, IdEstatus);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerProgramacionFormacion(int NumEmpleadoAlta)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerProgramacionFormacion(NumEmpleadoAlta);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string AddUpdateProgramaFormacion_DNC(int Action, int IdPrograma, int NuEmpleadoAlta, int idEmpleado, string NombreCompleto, string EspecialistaDetalle)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AddUpdateProgramaFormacion_DNC(Action, IdPrograma, NuEmpleadoAlta, idEmpleado, NombreCompleto, EspecialistaDetalle);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerListatotalconocTenicos(int NumJefe, string ClavePuesto)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerListatotalconocTenicos(NumJefe, ClavePuesto);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string AutRecConocTecnicos_Direc(int Action, int IdConocmientoTecnico, int IdCompetencia, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AutRecConocTecnicos_Direc(Action, IdConocmientoTecnico, IdCompetencia, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string AutRecConocEspecializacion_Direc(int Action, int IdConocmientoEspecializado, int IdAreaConoc, int IdHabilidad, string OtroHabilidad, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AutRecConocEspecializacion_Direc(Action, IdConocmientoEspecializado, IdAreaConoc, IdHabilidad, OtroHabilidad, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string AutRecConocBlandos_Direc(int Action, int IdConocmientoBlandos, int IdCompetenciaBlanda, int IdComportamientoBlando, string OtroComportamientoBlando, int IdNivelDominioActual, int IdNivelDominioEsperado, int IdNivelImportancia, int IdNivelUrgencia, int IdConsecuencia, string DetallesAdic)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AutRecConocBlandos_Direc(Action, IdConocmientoBlandos, IdCompetenciaBlanda, IdComportamientoBlando, OtroComportamientoBlando, IdNivelDominioActual, IdNivelDominioEsperado, IdNivelImportancia, IdNivelUrgencia, IdConsecuencia, DetallesAdic);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        public DataTable ObtenerListaPuestosDirector(int NumEmpleadoDir)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerListaPuestosDirector(NumEmpleadoDir);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable InfoGraficaPuestos(int NumEmpleadoDir)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.InfoGraficaPuestos(NumEmpleadoDir);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string MandarRecordatorioDNC(int NumEmpleado)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.MandarRecordatorioDNC(NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }
        public string AprobarTodasNecesidades_Direc(string ClavePuesto)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.AprobarTodasNecesidades_Direc(ClavePuesto);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string NotificacionLiderDNC(int TipoNecesidad, int NumEmpleadoAlta, int Id, string Comentarios)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.NotificacionLiderDNC(TipoNecesidad, NumEmpleadoAlta, Id, Comentarios);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        #endregion

        #region MedicionSupervisor
        public DataTable ObtenerObjetivoMedicion(int EvaluacionId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerObjetivoMedicion(EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;


        }
        public DataTable ObtenerMedicionEmpleados(int EvaluacionId, string Id_Area, string Id_Depto)
        {
            DataTable dt = new DataTable();

            try
            {

                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerMedicionEmpleados(EvaluacionId, Id_Area, Id_Depto);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public string ObjetivosMedicionCRUD(int Action, int ObjetivoMedId, int EvaluacionId, string Descripcion, string Como, string Medicion, int Peso, int NumSupervisor, string TipoEval, int TipoCal, string TipoObj, string FechaCumpl)
        {
            string Resultado = string.Empty;

            try
            {

                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.ObjetivosMedicionCRUD(Action, ObjetivoMedId, EvaluacionId, Descripcion, Como, Medicion, Peso, NumSupervisor, TipoEval, TipoCal, TipoObj, FechaCumpl);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;


        }
        public DataTable ObtenerEvaluadorCalificar()
        {
            using (var logic = new ObjetivosDAL(CadenaConexion))
            {
                return logic.ObtenerEvaluadorCalificar();
            }
        }

        public DataTable ObtenerTodosColaboradores(string idArea, string idDepto, int EvaluacionId)
        {
            DataTable dt = new DataTable();


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerTodosColaboradores(idArea, idDepto, EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerTodosColaboradoresEval(int EvaluacionId, string NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerTodosColaboradoresEval(EvaluacionId, NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }


            return dt;
        }


        public DataTable ObtenerArea(int Tipo)
        {

            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerArea(Tipo);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerListaNoDeseada()
        {
            using (var logic = new ObjetivosDAL(CadenaConexion))
            {
                return logic.ObteneListaNodeseada();
            }
        }
        public DataTable ObtenerDepto()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerDepto();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }
        public DataTable ObtenerPeriodo(int EvaluacionId, int Estatus, int NumEmpleado)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerPeriodo(EvaluacionId, Estatus, NumEmpleado);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerPeriodoTotal(int EvaluacionId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerPeriodoTotal(EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }

        public DataTable ObtenerEstatusObjetivos(int Opcion)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerEstatusObjetivos(Opcion);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;
        }


        public DataTable ObtenerColaboradorEva()
        {
            DataTable dt = new DataTable();


            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    dt = logic.ObtenerColaboradorEva();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }


        public DataTable ObtenerPeriodoSubActividades(int EvaluacionId, int ObjetivoId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerPeriodoSubActividades(EvaluacionId, ObjetivoId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;

        }


        public string InsertEmpledosMed(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.InsertEmpledosMed(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public string InsertEmpledosEv(int EvaluacionId, string Id_Empleados)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.InsertEmpledosEv(EvaluacionId, Id_Empleados);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }


        public string InsertObjetivosMed(int EvaluacionId)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    Resultado = logic.InsertObjetivosMed(EvaluacionId);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;


        }

        public string ActualizarEstatus(int Tipo, int NumEmpleado, int EstatusId, int EvaluacionId, int PeriodoId, int NumeroEmpleadoAct)
        {
            string Resultado = string.Empty;

            try
            {
                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ActualizarEstatus(Tipo, NumEmpleado, EstatusId, EvaluacionId, PeriodoId, NumeroEmpleadoAct);
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return Resultado;

        }

        public DataTable ObtenerTipoObjetivo()
        {
            DataTable dt = new DataTable();

            try
            {

                using (var logic = new ObjetivosDAL(CadenaConexion))
                {
                    return logic.ObtenerTipoObjetivo();
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine(ex.Message);
            }

            return dt;
        }



        #endregion

        public void Dispose()
        {
            GC.Collect();
        }

    }
}
