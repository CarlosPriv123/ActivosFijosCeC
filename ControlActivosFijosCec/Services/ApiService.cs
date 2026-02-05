using Microsoft.Extensions.Logging;
using Models;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Forms.Design;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace ControlActivosFijosCec.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ApiService> _logger;

        private string _UrlSin;


        public ApiService(IHttpClientFactory httpClientFactory, ILogger<ApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;

            _UrlSin = ConfigurationManager.AppSettings["UrlNitSin"]!;
        }

        public async Task<Result<string>> GetAsync(string endpoint, string pToken = "")
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(pToken))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", pToken);

                var response = await client.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                return Result<string>.Success(content);
            }
            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Error en POST hacia {Endpoint} Api Inaccesible, Red", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + httpEx.Message);
            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                _logger.LogError(exception, "Error en POST hacia {Endpoint} Api Inaccesible, Protocolo", endpoint);

                return Result<string>.Failure("ProtocolViolationException \n" + rawResponse);
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream dataRes = response.GetResponseStream())

                        using (var reader = new StreamReader(dataRes))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return Result<string>.Failure("WebException \n" + resp);
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return Result<string>.Failure("WebException \n" + e.InnerException!.Message);
                }

            }
            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", endpoint);

                return Result<string>.Failure("Error al enviar datos a la API: " + tcEx.Message);
            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado", endpoint);

                return Result<string>.Failure("Error al enviar datos a la API: " + ex.Message);
            }

        }

        public async Task<Result<string>> PostAsync<T>(string endpoint, T data, string pToken = "")
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(pToken))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", pToken); // Reemplaza con tu token real

                var response = await client.PostAsJsonAsync(endpoint, data);

                //response.EnsureSuccessStatusCode();
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {

                    var content = await response.Content.ReadAsStringAsync();

                    return Result<string>.Success(content);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    var res = "{\"success\":-1,\"data\":\"\",\"mensajeError\":\"No exiten datos con los parametros solicitados, por favor revise\"}";

                    return Result<string>.Success(res);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    var res = "{\"success\":-3,\"data\":\"\",\"mensajeError\":\"No autorizado\"}";
                    return Result<string>.Success(res);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    var res = "{\"success\":-2,\"data\":\"\",\"mensajeError\":\"Usuario o Contraseña no validos, por favor revise.\"}";
                    return Result<string>.Success(res);
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Warnig en POST WebException \\n\" {Acción}", content);
                    return string.IsNullOrEmpty(content) ? Result<string>.Failure(response.ToString()) : Result<string>.Warning(content);

                }
                //else {                   
                //    var content = await response.Content.ReadAsStringAsync();
                //    _logger.LogWarning("Warnig en POST WebException \\n\" {Acción}", content);

                //    return string.IsNullOrEmpty(content) ? Result<string>.Failure(response.ToString()) : Result<string>.Warning(content);
                //}
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream dataRes = response.GetResponseStream())

                        using (var reader = new StreamReader(dataRes))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return Result<string>.Failure("WebException \n" + resp);
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return Result<string>.Failure("WebException \n" + e.InnerException!.Message);
                }

            }
            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Error en POST hacia {Endpoint} Api Inaccesible, Red", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + httpEx.Message);

            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                return Result<string>.Failure("ProtocolViolationException \n" + rawResponse);
            }

            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + tcEx.Message);

            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado: {ErrorMessage}", endpoint, ex.Message);

                return Result<string>.Failure("Error al enviar datos a la API: " + ex.Message);
            }
        }

        public async Task<Result<string>> PutAsync<T>(string endpoint, T data, string pToken = "")
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(pToken))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", pToken); // Reemplaza con tu token real

                var response = await client.PutAsJsonAsync(endpoint, data);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {

                    var content = await response.Content.ReadAsStringAsync();

                    return Result<string>.Success(content);
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Warnig en POST WebException \\n\" {Acción}", content);

                    return string.IsNullOrEmpty(content) ? Result<string>.Failure(response.ToString()) : Result<string>.Warning(content);
                }
            }
            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Error en POST hacia {Endpoint} Api Inaccesible, Red", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + httpEx.Message);
            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                return Result<string>.Failure("ProtocolViolationException \n" + rawResponse);
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream dataRes = response.GetResponseStream())

                        using (var reader = new StreamReader(dataRes))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return Result<string>.Failure("WebException \n" + resp);
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return Result<string>.Failure("WebException \n" + e.InnerException!.Message);
                }

            }
            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + tcEx.Message);
            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + ex.Message);
            }
        }

        public async Task<Result<string>> DeleteAsync(string endpoint, string pToken = "")
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(pToken))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", pToken); // Reemplaza con tu token real

                var response = await client.DeleteAsync(endpoint);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    return Result<string>.Success(content);
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Warnig en POST WebException \\n\" {Acción}", content);

                    return string.IsNullOrEmpty(content) ? Result<string>.Failure(response.ToString()) : Result<string>.Warning(content);
                }
            }
            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Error en POST hacia {Endpoint} Api Inaccesible, Red", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + httpEx.Message);
            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                return Result<string>.Failure("ProtocolViolationException \n" + rawResponse);
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream dataRes = response.GetResponseStream())

                        using (var reader = new StreamReader(dataRes))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return Result<string>.Failure("WebException \n" + resp);
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return Result<string>.Failure("WebException \n" + e.InnerException!.Message);
                }

            }
            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + tcEx.Message);
            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado", endpoint);
                return Result<string>.Failure("Error al enviar datos a la API: " + ex.Message);
            }
        }

        public async Task<dynamic> PostnitSin(string token, string captchaValue, string NIT)
        {
            #region Httpclient
            try
            {
                var httpClient = _httpClientFactory.CreateClient();

                var jsonPayload = new
                {
                    nit = NIT,
                    tramite = "0",
                    transicion = "verificar"
                };

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(jsonPayload);

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                httpClient.DefaultRequestHeaders.Clear();

                httpClient.DefaultRequestHeaders.Add("Captcha-Token", token);
                httpClient.DefaultRequestHeaders.Add("Captcha-Value", captchaValue);

                HttpResponseMessage response = await httpClient.PostAsync(_UrlSin, content);

                string responseBody = await response.Content.ReadAsStringAsync();

                return responseBody;

            }

            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Errores de red (API inaccesible, timeouts): {0}", httpEx.Message);

                return Result<string>.Failure("Errores de red (API inaccesible, timeouts): " + httpEx.Message);
            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                return "ProtocolViolationException \n" + rawResponse;
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream data = response.GetResponseStream())

                        using (var reader = new StreamReader(data))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return "WebException \n" + resp;
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return "WebException \n" + e.InnerException!.Message;
                }

            }
            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", tcEx.Message);

                return Result<string>.Failure("Error en POST hacia {Endpoint} Timeout" + tcEx.Message);
            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado: {0}", ex.Message);

                return Result<string>.Failure("Error en POST hacia {Endpoint} Inesperado: " + ex.Message);
            }
            #endregion Httpclient
        }

        #region ResultadoDto
        public async Task<ResultadoDto> Post<T>(string endpoint, T data, string pToken = "")
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                if (!string.IsNullOrEmpty(pToken))
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", pToken); // Reemplaza con tu token real

                var response = await client.PostAsJsonAsync(endpoint, data);

                //response.EnsureSuccessStatusCode();
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    return ResultadoDto.IsSuccess(content);
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Warnig en POST WebException \\n\" {Acción}", content);

                    return ResultadoDto.Warning(content);
                }
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (WebResponse response = e.Response)
                    {
                        var resp = "";

                        HttpWebResponse httpResponse = (HttpWebResponse)response;

                        using (Stream dataRes = response.GetResponseStream())

                        using (var reader = new StreamReader(dataRes))
                        {
                            string text = reader.ReadToEnd();
                            resp += text;
                        }

                        _logger.LogError(e, "Error en POST WebException \\n\" {resp}", resp);

                        return ResultadoDto.Failure("WebException \n" + resp);
                    }
                }
                else
                {
                    _logger.LogError(e, "Error en POST WebException \\n\" {0}", e.InnerException!.Message);

                    return ResultadoDto.Failure("WebException \n" + e.InnerException!.Message);
                }

            }
            catch (HttpRequestException httpEx)
            {
                // Errores de red (API inaccesible, timeouts)
                _logger.LogError(httpEx, "Error en POST hacia {Endpoint} Api Inaccesible, Red", endpoint);
                return ResultadoDto.Failure("Error al enviar datos a la API: " + httpEx.Message);

            }
            catch (ProtocolViolationException exception)
            {
                var webException = exception.InnerException as WebException;
                var rawResponse = string.Empty;

                var alreadyClosedStream = webException!.Response!.GetResponseStream() as MemoryStream;

                using (var brandNewStream = new MemoryStream(alreadyClosedStream!.ToArray()))

                using (var reader = new StreamReader(brandNewStream))
                    rawResponse = reader.ReadToEnd();

                return ResultadoDto.Failure("ProtocolViolationException \n" + rawResponse);
            }

            catch (TaskCanceledException tcEx)
            {
                // Timeout explícito o cancelación
                _logger.LogError(tcEx, "Error en POST hacia {Endpoint} Timeout", endpoint);
                return ResultadoDto.Failure("Error al enviar datos a la API: " + tcEx.Message);

            }
            catch (Exception ex)
            {
                // Otros errores inesperados
                _logger.LogError(ex, "Error en POST hacia {Endpoint} Inesperado", endpoint);

                return ResultadoDto.Failure("Error al enviar datos a la API: " + ex.Message);
            }
        }
        #endregion ResultadoDto
    }
}
