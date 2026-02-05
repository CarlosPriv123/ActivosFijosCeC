using ControlActivosFijosCec.Repositorys;
using ControlActivosFijosCec.Utils;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlActivosFijosCec.Utilitarios
{
    public class EjecutarConsultasSql
    {

        #region Variables

        //private EntidadParamRequestDto _EntidadParamRequestDto;

        //private List<AyudaBusquedaDto> _AyudaBusquedaDtos;

        #endregion Variables

        /// <summary>
        /// Carga entidades para dto AyudaBusquedaDto
        /// </summary>
        public static void InstanciarRepository(ref IRepository pEntida, string pNombreSp)
        {
            Program.NombreSp = pNombreSp;

            pEntida = Program.AppHost.Services.GetRequiredService<IRepository>();

        }

        /// <summary>
        /// Carga entidades genéricas desde el repositorio y devuelve una lista de respuestas.
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="pRepository"></param>
        /// <param name="pOpcion"></param>
        /// <param name="pTrycatchActivar"></param>
        /// <param name="pActivo"></param>
        /// <param name="pId"></param>
        /// <param name="pBusqueda"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task<List<TResponse>> CargarEntidades<TResponse>(IRepository pRepository, int pOpcion, bool pTrycatchActivar, bool pActivo, string pId = "", string pBusqueda = "")
        {
            try
            {
                var paramRequestDto = new EntidadParamRequestDto()
                {
                    Activo = pActivo,
                    Id = pId,
                    Busqueda = pBusqueda
                };

                List<TResponse> response = await pRepository.Consultas<EntidadParamRequestDto, TResponse>(pOpcion, paramRequestDto, pTrycatchActivar);

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Ejecuta una consulta en el repositorio y devuelve una lista de respuestas basadas en la solicitud proporcionada.
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="pRepository"></param>
        /// <param name="pOpcion"></param>
        /// <param name="pRequest"></param>
        /// <param name="pTrycatchActivar"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static async Task<List<TResponse>> EjecutarConsulta<TResponse, TRequest>(IRepository pRepository, int pOpcion, TRequest pRequest, bool pTrycatchActivar = true)
        {
            try
            {
                List<TResponse> response = await pRepository.Consultas<TRequest, TResponse>(pOpcion, pRequest, pTrycatchActivar);

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Arma un objeto de tipo TRequest y asigna valores a sus propiedades en el orden de proiedades del objeto TRequest.
        /// </summary>
        /// <typeparam name="TRequest">Clase que infiere el generico</typeparam>
        /// <param name="pClass">Tipo del generico Class</param>
        /// <param name="valores">parametros enviados en funcion al orden de las propiedades de la clase(Class)</param>
        public static void ArmaRequest<TRequest>(ref TRequest? pClass, params object[] valores) where TRequest : class, new()
        {
            if (pClass == null)
                pClass = new TRequest();

            var props = typeof(TRequest).GetProperties()
                         .Where(p => p.CanWrite)
                         .OrderBy(p => p.MetadataToken) // mantiene orden definido en código
                         .ToArray();

            for (int i = 0; i < valores.Length && i < props.Length; i++)
            {
                try
                {
                    var valorConvertido = Convert.ChangeType(valores[i], props[i].PropertyType);
                    props[i].SetValue(pClass, valorConvertido);
                }
                catch
                {
                    Console.WriteLine($"⚠️ No se pudo asignar '{valores[i]}' a '{props[i].Name}'");
                }
            }
        }
    }
}
