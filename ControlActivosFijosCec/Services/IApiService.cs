using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlActivosFijosCec.Services
{
    public interface IApiService
    {
        Task<Result<string>> DeleteAsync(string endpoint, string pToken = "");
        Task<Result<string>> GetAsync(string endpoint, string pToken = "");
        Task<ResultadoDto> Post<T>(string endpoint, T data, string pToken = "");
        Task<Result<string>> PostAsync<T>(string endpoint, T data, string pToken = "");
        Task<dynamic> PostnitSin(string token, string captchaValue, string NIT);
        Task<Result<string>> PutAsync<T>(string endpoint, T data, string pToken = "");
    }
}
