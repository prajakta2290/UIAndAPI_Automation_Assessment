using RestSharp;
using UIAndAPI_Automation.API.Models;

namespace UIAndAPI_Automation.API.Clients
{
    public class AuthClient
    {
        private readonly RestClient _client;

        public AuthClient()
        {
            _client = new RestClient(
                "https://restful-booker.herokuapp.com"
            );
        }

        public async Task<RestResponse> CreateTokenAsync()
        {
            var request = new RestRequest(
                "/auth",
                Method.Post
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            request.AddHeader(
                "Content-Type",
                "application/json"
            );

           
            var requestBody = new
            {
                username = "admin",
                password = "password123"
            };

            request.AddJsonBody(requestBody);

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }
    }
}