using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlActivosFijosCec.Repositorys
{
    public interface IRepository
    {
        Task<ResultadoDto> Consultas<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true);
        Task<List<TResponse>> Consultas<TEntity, TResponse>(int pOpciones, TEntity pData, bool pTrycatchActivo = true);
        Task<TResponse> ConsultasSfe<TEntity, TResponse>(TEntity pData, string pRutaSfe, string pTokenSfe = "", bool pTrycatchActivo = true);
        Task<TEntity> GetConsultas<TEntity>(string pRutaUrl, bool pTrycatchActivo = true);
        Task<ResultadoDto> Insert<TEntity>(int pOpciones, TEntity pData, string pDatoExtra, bool pTrycatchActivo = true);
        Task<ResultadoDto> Insert<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true);
        Task<string> PosNit(string token, string captchaValue, string NIT, bool pTrycatchActivo = true);
        Task<string> Token(string pIdEmpresa, bool pTrycatchActivo = true);
        Task<ResultadoDto> Update<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true);
    }
}
