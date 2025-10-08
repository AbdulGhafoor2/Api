using Api.Dtos;
using Api.Models.Interfaces;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using RestSharp;
using Newtonsoft.Json;

namespace Api.Servicelayer
{
    public class GliService : GliInterface
    {
       // private readonly HttpClient _httpClient;
        private readonly string _as274BaseUrl = "http://10.1.23.70/";
        private readonly string _username = "LYNX";
        private readonly string _password = "Cashtrans@123";
        private readonly ILogger<GliService> _logger;

        public GliService( ILogger<GliService> logger)
        {
         //   _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<GliResponse> Gli(GliRequest request)
        {
            GliResponse gliResponse = null;
            try
            {
                var url =
                        $"{_as274BaseUrl}api/v1/Vocal/GLI?" +
                              //  $"&vocserveropid={request.VocServerOpId}"+

                              $"usercodeorname={request.UserCodeOrName}" +
                              $"&locknameorserialnumber={request.LockNameOrSerialNumber}";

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
                    gliResponse = JsonConvert.DeserializeObject<GliResponse>(response.Content);
                }
                else
                {
                    _logger.LogWarning("GLI response content is empty.");
                    gliResponse = new GliResponse
                    {
                        Status = "0",
                        ErrorCode = "AS274 API returned empty content."
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in GetLockAndLockGroupInformation");

                gliResponse = new GliResponse
                {
                    Status = "0",
                    ErrorCode = $"Exception: {ex.Message}"
                };
            }

            return gliResponse;
        }

     
    }
}

