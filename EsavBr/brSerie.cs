using EsavBe;
using EsavDa;
using System;

namespace EsavBr
{
    public class brSerie : brGenerico
    {
        public bool Guardar(beSerie oSerie)
        {
            bool status = false;

            try
            {
                using (connConfig)
                {
                    connConfig.Open();

                    using (var transaction = connConfig.BeginTransaction())
                    {
                        try
                        {
                            bool esPrimera = true;

                            foreach (var sede in oSerie.sede_id)
                            {
                                var seriePorSede = oSerie;
                                seriePorSede.sede_id = new[] { sede };
                                seriePorSede.EsPrimeraSede = esPrimera;

                                bool guardado = new daSerie()
                                    .Guardar(connConfig, transaction, seriePorSede);

                                if (!guardado)
                                    throw new Exception("Error al guardar serie para la sede: " + sede);

                                esPrimera = false;
                            }

                            transaction.Commit();
                            status = true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("SerieGuardar", ex, this.GetType().ToString());
                status = false;
            }

            return status;
        }
        public bool GuardarSerieUsuario(beSerie oserieUsuario)
        {
            bool status = false;
            try
            {
                connConfig.Open();
                status = new daSerie().GuardarSerieUsuario(connConfig, oserieUsuario);
                connConfig.Dispose();
                connConfig.Close();
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("SerieUsuarioGuardar", ex, this.GetType().ToString());
            }
            finally
            {
                if (connConfig.State == System.Data.ConnectionState.Open) connConfig.Close();
            }
            return status;
        }
    }
}
