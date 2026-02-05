using ControlActivosFijosCec.Formularios;
using ControlActivosFijosCec.Services;
using Microsoft.Extensions.DependencyInjection;
using Models;
using System.Configuration;
using System.Data;
using System.Text.Json;

namespace ControlActivosFijosCec.Repositorys
{
    public class Repository : IRepository
    {
        #region Variables
        private JsonSerializerOptions? _JsonSerializerOptions;

        private IApiService _ApiService;

        private string _Dominio;

        private string _DominioToken;

        private string? _NombreSp;

        private string? _RutaInicialSfe;

        #endregion Variables

        public Repository(string pNombreSp)
        {
            _JsonSerializerOptions = new JsonSerializerOptions
            {
                //Converters = { new StringConverterForUtf8EscapedCharValues() },
                PropertyNamingPolicy = null,
                PropertyNameCaseInsensitive = true,
                WriteIndented = false,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping//Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)//
            };

            _Dominio = ConfigurationManager.AppSettings["UrlWebApi"]! + "WebApi/";

            _DominioToken = ConfigurationManager.AppSettings["UrlWebApi"]! + "api/";

            _RutaInicialSfe = ConfigurationManager.AppSettings["UrlWebApiSfe"]!;

            _ApiService = Program.AppHost.Services.GetRequiredService<IApiService>();

            _NombreSp = pNombreSp;
        }

        #region Consultas
        public async Task<ResultadoDto> Consultas<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true)
        {
            try
            {
                string json = "{}";

                if (pData != null)
                {
                    json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);
                }

                var request = LlenarRequest(pOpciones, json, _NombreSp!);

                var respJson = await _ApiService.PostAsync(_Dominio + "Consultas", request, Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (response!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new InvalidExpressionException("Error Sql Server " + response.MensajeError);
                        else
                            return response!;
                    }
                    else
                        return response;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<TEntity> GetConsultas<TEntity>(string pRutaUrl, bool pTrycatchActivo = true)
        {
            try
            {
                //var respJson = await Principal.ClienteWebApiConsultas!.Get(pRutaUrl);

                var respJson = await _ApiService.GetAsync(_Dominio + "Consultas", Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<TEntity>(respJson.Data, _JsonSerializerOptions);

                    return response!;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return default!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<List<TResponse>> Consultas<TEntity, TResponse>(int pOpciones, TEntity pData, bool pTrycatchActivo = true)
        {
            try
            {
                string json = "{}";

                if (pData != null)
                {
                    json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);
                }

                var request = LlenarRequest(pOpciones, json, _NombreSp!);

                var respJson = await _ApiService.PostAsync(_Dominio + "Consultas", request, Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var resultado = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (resultado!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new Exception("Error Sql Server " + resultado.MensajeError);
                        else
                            return null!;
                    }
                    else
                    {
                        var response = Newtonsoft.Json.JsonConvert.DeserializeObject<List<TResponse>>(resultado.Data!);

                        return response!;
                    }
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<TResponse> ConsultasSfe<TEntity, TResponse>(TEntity pData, string pRutaSfe, string pTokenSfe = "", bool pTrycatchActivo = true)
        {
            try
            {
                string json = "{}";

                var urlSfe = _RutaInicialSfe + _NombreSp + pRutaSfe + (!string.IsNullOrEmpty(pTokenSfe) ? $@"?token={pTokenSfe}" : "");

                if (pData != null)
                {
                    json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);
                }

                var respJson = await _ApiService.PostAsync(urlSfe, pData, pTokenSfe);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<TResponse>(respJson.Data, _JsonSerializerOptions);

                    return response!;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return default!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<string> Token(string pIdEmpresa, bool pTrycatchActivo = true)
        {
            try
            {
                var token = new TokenRequestDto()
                {
                    IdEmpresa = pIdEmpresa,
                    LlaveAutorizacion = Principal.SiadcoSrlId//"HHyc2zkmEOSWDMTZejlGlxC2P69wdZAw"
                };

                var respJson = await _ApiService.PostAsync(_DominioToken + "Token", token);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (response!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new Exception("Error Sql Server" + response.MensajeError);
                        else
                            return response.MensajeError!;
                    }
                    else
                        return response.Data!;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<string> PosNit(string token, string captchaValue, string NIT, bool pTrycatchActivo = true)
        {
            try
            {
                var respJson = await _ApiService.PostnitSin(token, captchaValue, NIT);

                if (respJson != null)
                {
                    return respJson;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception();
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        #endregion

        #region Grabaciones
        public async Task<ResultadoDto> Insert<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true)
        {
            try
            {
                var json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);

                var request = LlenarRequest(pOpciones, json, _NombreSp!);

                var respJson = await _ApiService.PostAsync(_Dominio + "Insert", request, Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (response!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new Exception("Error Sql Server " + response.MensajeError);
                        else
                            return null!;
                    }
                    else
                    {
                        return response!;
                    }
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<ResultadoDto> Insert<TEntity>(int pOpciones, TEntity pData, string pDatoExtra, bool pTrycatchActivo = true)
        {
            try
            {
                var json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);

                pDatoExtra = pDatoExtra.Replace(@"\r\n", "");

                var request = LlenarRequest(pOpciones, json, _NombreSp!);

                var rutaurl = @"Insert2?pDatoExtra=" + pDatoExtra.Replace(@"\\r\\n", "");

                var respJson = await _ApiService.PostAsync(_Dominio + rutaurl, request, Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (response!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new Exception("Error Sql Server " + response.MensajeError);
                        else
                            return response!;
                    }
                    else
                        return response;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public async Task<ResultadoDto> Update<TEntity>(int pOpciones, TEntity pData, bool pTrycatchActivo = true)
        {
            try
            {
                var json = JsonSerializer.Serialize(pData, _JsonSerializerOptions);

                var request = LlenarRequest(pOpciones, json, _NombreSp!);

                var respJson = await _ApiService.PutAsync(_Dominio + "Update", request, Principal.Token!);

                if (respJson.IsSuccess == 0)
                {
                    var response = JsonSerializer.Deserialize<ResultadoDto>(respJson.Data, _JsonSerializerOptions);

                    if (response!.Success != 0)
                    {
                        if (pTrycatchActivo)
                            throw new Exception("Error Sql Server " + response.MensajeError);
                        else
                            return response!;
                    }
                    else
                        return response;
                }
                else
                {
                    if (pTrycatchActivo)
                        throw new Exception(respJson.ErrorMessage);
                    else
                        return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        #endregion Grabaciones

        #region Metodos Privados
        private RequestDto LlenarRequest(int pOpcion, string pJsonData, string pNombreSp)
        {
            return new RequestDto() { Data = pJsonData, Opcion = pOpcion, Sp = pNombreSp };
        }
        #endregion Metodos Privados
    }
}
