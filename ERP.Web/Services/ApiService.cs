using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ERP.Shared.Models;

namespace ERP.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, IConfiguration config)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            
            var apiBaseUrl = config["ApiSettings:BaseUrl"] ?? "https://localhost:7196/api/v1/";
            _httpClient.BaseAddress = new Uri(apiBaseUrl);
        }

        private void AddAuthHeader()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null && context.Request.Cookies.TryGetValue("jwt_token", out var token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<Result<T>> GetAsync<T>(string uri)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Result<T>>();
                }
                return await HandleErrorResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Failure(ex.Message);
            }
        }

        public async Task<Result<T>> PostAsync<T, TBody>(string uri, TBody body)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, body);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Result<T>>();
                }
                return await HandleErrorResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return Result<T>.Failure(ex.Message);
            }
        }

        public async Task<Result> PostAsync<TBody>(string uri, TBody body)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, body);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Result>();
                }
                return await HandleErrorResponseAsync(response);
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public async Task<Result> PutAsync<TBody>(string uri, TBody body)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.PutAsJsonAsync(uri, body);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Result>();
                }
                return await HandleErrorResponseAsync(response);
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public async Task<Result> DeleteAsync(string uri)
        {
            AddAuthHeader();
            try
            {
                var response = await _httpClient.DeleteAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Result>();
                }
                return await HandleErrorResponseAsync(response);
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        private async Task<Result<T>> HandleErrorResponseAsync<T>(HttpResponseMessage response)
        {
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    return Result<T>.Failure($"Request failed with status code: {response.StatusCode}");
                }

                // 1. Try deserializing as Result<T>
                try
                {
                    var result = System.Text.Json.JsonSerializer.Deserialize<Result<T>>(content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (result != null && (result.Errors?.Count > 0 || !string.IsNullOrEmpty(result.Message)))
                    {
                        return result;
                    }
                }
                catch { }

                // 2. Try deserializing as standard Result (non-generic) and map to Result<T>
                try
                {
                    var resultObj = System.Text.Json.JsonSerializer.Deserialize<Result>(content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (resultObj != null && (resultObj.Errors?.Count > 0 || !string.IsNullOrEmpty(resultObj.Message)))
                    {
                        return Result<T>.Failure(resultObj.Errors ?? new System.Collections.Generic.List<string> { resultObj.Message });
                    }
                }
                catch { }

                // 3. Try deserializing as ValidationProblemDetails (ASP.NET Core validation schema)
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(content);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("errors", out var errorsProp))
                    {
                        var errorsList = new System.Collections.Generic.List<string>();
                        if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Object)
                        {
                            foreach (var prop in errorsProp.EnumerateObject())
                            {
                                if (prop.Value.ValueKind == System.Text.Json.JsonValueKind.Array)
                                {
                                    foreach (var err in prop.Value.EnumerateArray())
                                    {
                                        errorsList.Add(err.GetString());
                                    }
                                }
                                else if (prop.Value.ValueKind == System.Text.Json.JsonValueKind.String)
                                {
                                    errorsList.Add(prop.Value.GetString());
                                }
                            }
                        }
                        else if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                        {
                            foreach (var err in errorsProp.EnumerateArray())
                            {
                                errorsList.Add(err.GetString());
                            }
                        }

                        if (errorsList.Count > 0)
                        {
                            return Result<T>.Failure(errorsList, "Validation failed.");
                        }
                    }

                    if (root.TryGetProperty("title", out var titleProp))
                    {
                        return Result<T>.Failure(titleProp.GetString() ?? "Validation failed.");
                    }
                }
                catch { }

                return Result<T>.Failure($"Request failed with status code: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return Result<T>.Failure($"Error processing response: {ex.Message}");
            }
        }

        private async Task<Result> HandleErrorResponseAsync(HttpResponseMessage response)
        {
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    return Result.Failure($"Request failed with status code: {response.StatusCode}");
                }

                // 1. Try deserializing as Result
                try
                {
                    var resultObj = System.Text.Json.JsonSerializer.Deserialize<Result>(content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (resultObj != null && (resultObj.Errors?.Count > 0 || !string.IsNullOrEmpty(resultObj.Message)))
                    {
                        return resultObj;
                    }
                }
                catch { }

                // 2. Try deserializing as ValidationProblemDetails
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(content);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("errors", out var errorsProp))
                    {
                        var errorsList = new System.Collections.Generic.List<string>();
                        if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Object)
                        {
                            foreach (var prop in errorsProp.EnumerateObject())
                            {
                                if (prop.Value.ValueKind == System.Text.Json.JsonValueKind.Array)
                                {
                                    foreach (var err in prop.Value.EnumerateArray())
                                    {
                                        errorsList.Add(err.GetString());
                                    }
                                }
                                else if (prop.Value.ValueKind == System.Text.Json.JsonValueKind.String)
                                {
                                    errorsList.Add(prop.Value.GetString());
                                }
                            }
                        }
                        else if (errorsProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                        {
                            foreach (var err in errorsProp.EnumerateArray())
                            {
                                errorsList.Add(err.GetString());
                            }
                        }

                        if (errorsList.Count > 0)
                        {
                            return Result.Failure(errorsList, "Validation failed.");
                        }
                    }

                    if (root.TryGetProperty("title", out var titleProp))
                    {
                        return Result.Failure(titleProp.GetString() ?? "Validation failed.");
                    }
                }
                catch { }

                return Result.Failure($"Request failed with status code: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return Result.Failure($"Error processing response: {ex.Message}");
            }
        }
    }
}
