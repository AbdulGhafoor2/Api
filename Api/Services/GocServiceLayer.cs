using Api.Dtos;
using Api.Models.Interfaces;
using Newtonsoft.Json;
using RestSharp;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Api.Servicelayer
{
    public class GocService : GocInterface
    {
     //   private readonly HttpClient _httpClient;
        private readonly string _as274BaseUrl = "http://10.1.23.70/";
        private readonly string _username = "LYNX";
        private readonly string _password = "Cashtrans@123";
        private readonly IConfiguration _config;
        private readonly ILogger<DrcService> _logger;
        public GocService( IConfiguration config, ILogger<DrcService> logger)
        {
          //  _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<GocResponse> Goc(GocRequest request)
        {
            GocResponse gocResponse = null;
            try
            {
                var url = $"{_as274BaseUrl}api/v1/Vocal/GOC?" +
                  $"usercodeorname={request.UserCodeOrName}" +
                  $"&locknameorserialnumber={request.LockNameOrSerialNumber}" +
                  $"&openingmode={request.OpeningMode}" +
                  $"&requestcomb={request.RequestComb}";

                // Optional parameters
                //if (!string.IsNullOrEmpty(request.RandomUserCode))
                //    url += $"&randomusercode={request.RandomUserCode}";

                //if (!string.IsNullOrEmpty(request.UserCodeOrName2))
                //    url += $"&usercodeorname2={request.UserCodeOrName2}";

                //if (!string.IsNullOrEmpty(request.RandomUserCode2))
                //    url += $"&randomusercode2={request.RandomUserCode2}";

                // Set Basic Auth header
                var client = new RestClient();
                var requestRest = new RestRequest(url, Method.Get);
                requestRest.AddHeader("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_username}:{_password}")));

                var response = await client.ExecuteAsync(requestRest);
                _logger.LogInformation("Response Data:" + response);
                var responseString = response.Content;

                _logger.LogInformation("Response Content:" + responseString);

                if (!string.IsNullOrEmpty(response.Content))
                {
                    gocResponse = JsonConvert.DeserializeObject<GocResponse>(response.Content);
                   
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in GetLockInfoAsync");

                gocResponse = new GocResponse
                {
                    Status = "0",
                    ErrorCode = $"Exception: {ex.Message}"
                };
            }

            return gocResponse;
        }
    }
}
