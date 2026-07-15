using RestSharp;
using UIAndAPI_Automation.API.Models;

namespace UIAndAPI_Automation.API.Clients
{
    public class BookingClient
    {
        private readonly RestClient _client;

        public BookingClient()
        {
            _client = new RestClient(
                "https://restful-booker.herokuapp.com"
            );
        }


        // POST /booking - Create New Booking
        // ============================================================

        public async Task<RestResponse> CreateBookingAsync(
            Booking booking)
        {
            var request = new RestRequest(
                "/booking",
                Method.Post
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            request.AddJsonBody(booking);

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }


         // GET /booking - Get All Booking IDs
        // ============================================================

        public async Task<RestResponse> GetAllBookingsAsync()
        {
            var request = new RestRequest(
                "/booking",
                Method.Get
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }


        // GET /booking/{id} - Get Booking by ID
        // ============================================================

        public async Task<RestResponse> GetBookingByIdAsync(
            int bookingId)
        {
            var request = new RestRequest(
                $"/booking/{bookingId}",
                Method.Get
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }


        
        // PUT /booking/{id} - Complete Update Booking
        // ============================================================

        public async Task<RestResponse> UpdateBookingAsync(
            int bookingId,
            Booking updatedBooking,
            string token)
        {
            var request = new RestRequest(
                $"/booking/{bookingId}",
                Method.Put
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            request.AddHeader(
                "Content-Type",
                "application/json"
            );

            request.AddHeader(
                "Cookie",
                $"token={token}"
            );

            request.AddJsonBody(updatedBooking);

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }


        // PATCH /booking/{id} - Partial Update Booking
        // ============================================================

        public async Task<RestResponse> PartialUpdateBookingAsync(
            int bookingId,
            PartialBookingUpdate partialUpdate,
            string token)
        {
            var request = new RestRequest(
                $"/booking/{bookingId}",
                Method.Patch
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            request.AddHeader(
                "Content-Type",
                "application/json"
            );

            request.AddHeader(
                "Cookie",
                $"token={token}"
            );

            request.AddJsonBody(partialUpdate);

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }


        
        // DELETE /booking/{id} - Delete Booking
        // ============================================================

        public async Task<RestResponse> DeleteBookingAsync(
            int bookingId,
            string token)
        {
            var request = new RestRequest(
                $"/booking/{bookingId}",
                Method.Delete
            );

            request.AddHeader(
                "Accept",
                "application/json"
            );

            request.AddHeader(
                "Cookie",
                $"token={token}"
            );

            RestResponse response =
                await _client.ExecuteAsync(request);

            return response;
        }
    }
}