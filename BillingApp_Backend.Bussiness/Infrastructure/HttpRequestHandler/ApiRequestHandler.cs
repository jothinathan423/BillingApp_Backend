using System.Text;
using System.Web;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Data.Repositories.IRepositories;





//using NM_FinishingSchool.Data.DatabaseModels;
//using NM_FinishingSchool.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.ResponseModels;
using Serilog;

namespace BillingApp_Backend.Bussiness.Infrastructure.HttpRequestHandler
{
    public class ApiRequestHandler
    {
        private readonly IExternalApiLogRepo _logRepo;


        public ApiRequestHandler(IExternalApiLogRepo logRepo)
        {
            _logRepo = logRepo;
        }

        public async Task<APIResponse> CallApiAsync(string url, HttpMethod method, string? body = default, Dictionary<string, string>? header = default, string? authType = null, Dictionary<string, string>? queryParams = null, bool IsSoapRequest = false)
        {
            APIResponse apiresponse = new APIResponse();
            ExternalApilog log = new ExternalApilog()
            {
                RequestHttpMethod = method.ToString(),
                RequestBody = body,
                RequestUrl = url,
            };

            try
            {
                //ssl certificate issue
                var httpClientHandler = new HttpClientHandler();
                httpClientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

                using HttpClient _client = new HttpClient(httpClientHandler);
                //using HttpClient _client = new HttpClient();
                _client.Timeout = TimeSpan.FromMinutes(40);

                var request = new HttpRequestMessage
                {
                    Method = method
                };
                if (queryParams != null && queryParams.Count > 0)
                {
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    foreach (var kvp in queryParams)
                    {
                        query[kvp.Key] = kvp.Value;
                    }
                    uriBuilder.Query = query.ToString();
                    request.RequestUri = uriBuilder.Uri;
                }
                else
                    request.RequestUri = new Uri(url);

                if (header != null)
                {
                    foreach (var kvp in header)
                    {
                        request.Headers.Add(kvp.Key, kvp.Value);
                    }
                }

                if (method != HttpMethod.Get && !string.IsNullOrEmpty(body) && !IsSoapRequest)
                {
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                    log.RequestContentType = "application/json";
                }

                if (method != HttpMethod.Get && !string.IsNullOrEmpty(body) && IsSoapRequest)
                {
                    request.Content = new StringContent(body, Encoding.UTF8, "application/soap+xml");
                    log.RequestContentType = "application/soap+xml";
                }

                var response = await _client.SendAsync(request);

                apiresponse.StatusCode = response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    apiresponse.StatusMsg = ApiErrorCodeMessages.SUCCESS;
                    // Read the content as a string
                    string responseContent = await response.Content.ReadAsStringAsync();
                    log.ApiStatus = apiresponse.StatusMsg;
                    log.Response = responseContent;
                    apiresponse.Response = responseContent;
                    return apiresponse;
                }
                else
                {
                    apiresponse.StatusMsg = ApiErrorCodeMessages.FAILURE;
                    log.ApiStatus = apiresponse.StatusMsg;

                    if (response?.Content != null)
                    {
                        apiresponse.ErrorMsg = response.ReasonPhrase;
                        apiresponse.Response = await response.Content.ReadAsStringAsync();
                        log.Response = apiresponse.Response;
                        return apiresponse;
                    }
                    apiresponse.ErrorMsg = "something went wrong in API call";
                    log.Response = apiresponse.Response;
                    await _logRepo.AddAsync(log);
                    return apiresponse;
                }

            }
            catch (Exception ex)
            {
                log.ApiStatus = ApiErrorCodeMessages.FAILURE;
                log.Error = ex.Message;
                await _logRepo.AddAsync(log);
                throw;
            }

        }
    }
}
