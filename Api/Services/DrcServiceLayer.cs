using Api.Controllers;
using Api.Dtos;
using Api.Models.Interfaces;
using Newtonsoft.Json;
using RestSharp;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Api.Servicelayer
{
    public class DrcService : DrcInterface
    {
       // private readonly HttpClient _httpClient;
        private readonly string _as274BaseUrl = "http://10.1.23.70/";
        private readonly string _username = "LYNX";
        private readonly string _password = "Cashtrans@123";
        private readonly IConfiguration _config;
        private readonly ILogger<DrcService> _logger;

        public DrcService( IConfiguration config, ILogger<DrcService> logger)
        {
           // _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<DrcResponse> Drc(DrcRequest request)
        {
            DrcResponse drcresponse = null;

            try
            {
                var url = $"{_as274BaseUrl}api/v1/Vocal/DRC?" +
                              //  $"&vocserveropid={request.VocServerOpId}" +
                              $"usercodeorname={request.UserCodeOrName}" +
                              $"&locknameorserialnumber={request.LockNameOrSerialNumber}" +
                              $"&requestcomb={request.RequestComb}";

                //  Set Basic Auth header
                var client = new RestClient();
                var requestRest = new RestRequest(url, Method.Get);
                requestRest.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_username}:{_password}")));

                var response = await client.ExecuteAsync(requestRest);
                _logger.LogInformation("Response Data:" + response);
                var responseString = response.Content;

                _logger.LogInformation("Response Content:" + responseString);

                if (!string.IsNullOrEmpty(response.Content))
                {
                    drcresponse = JsonConvert.DeserializeObject<DrcResponse>(response.Content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in DecodeRequestCombinition");

                drcresponse = new DrcResponse
                {
                    Status = "0",
                    ErrorCode = $"Exception: {ex.Message}"
                };
            }

            return drcresponse;
        }
    }
}
