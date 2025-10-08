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
    public class GbcService : GbcInterface
    {
        // private readonly HttpClient _httpClient;
        private readonly string _as274BaseUrl = "http://10.1.23.70/";
        private readonly string _username = "LYNX";
        private readonly string _password = "Cashtrans@123";
        private readonly IConfiguration _config;
        private readonly ILogger<GbcService> _logger;

        public GbcService(IConfiguration config, ILogger<GbcService> logger)
        {
            // _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<GbcResponse> Gbc(GbcRequest request)
        {
            GbcResponse gbcresponse = null;

            try
            {
                var url = $"{_as274BaseUrl}api/v1/Vocal/GBC?" +
                              //  $"&vocserveropid={request.VocServerOpId}" +
                              $"usercodeorname={request.UserCodeOrName}" +
                              $"&locknameorserialnumber={request.LockNameOrSerialNumber}" +
                              $"&lastcloseseal={request.LastCloseSeal}";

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
                    gbcresponse = JsonConvert.DeserializeObject<GbcResponse>(response.Content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in get battery Combinition");

                gbcresponse = new GbcResponse
                {
                    Status = "0",
                    ErrorCode = $"Exception: {ex.Message}"
                };
            }

            return gbcresponse;
        }

       
    }
}
