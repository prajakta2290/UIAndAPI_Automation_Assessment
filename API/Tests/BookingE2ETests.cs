using System.Net;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using NUnit.Framework;
using UIAndAPI_Automation.API.Clients;
using UIAndAPI_Automation.API.Models;

namespace UIAndAPI_Automation.API.Tests
{
    [TestFixture]
    public class BookingE2ETests
    {
        private AuthClient _authClient = null!;
        private BookingClient _bookingClient = null!;


        
        // SETUP 

        [SetUp]
        public void Setup()
        {
            _authClient = new AuthClient();
            _bookingClient = new BookingClient();
        }


        // TEST 1: POST /auth - Create Authentication Token
        

        [Test]
        public async Task CreateToken_ShouldReturnValidToken()
        {
            // Act
            var response = await _authClient.CreateTokenAsync();


            // Print actual API response
            TestContext.Progress.WriteLine(
                "========== AUTH RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {response.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {response.Content}"
            );

            TestContext.Progress.WriteLine(
                $"Error Message: {response.ErrorMessage}"
            );

            TestContext.Progress.WriteLine(
                "==================================="
            );


            // Validate HTTP status code
            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {response.StatusCode}. " +
                $"Actual response: {response.Content}"
            );


            // Validate response body
            Assert.That(
                response.Content,
                Is.Not.Null.And.Not.Empty,
                "Authentication response body should not be empty."
            );


            // Deserialize JSON response
            var authResponse =
                JsonConvert.DeserializeObject<AuthResponse>(
                    response.Content!
                );


            // Validate deserialization
            Assert.That(
                authResponse,
                Is.Not.Null,
                $"Could not deserialize authentication response. " +
                $"Actual response: {response.Content}"
            );


            // Validate token
            Assert.That(
                authResponse!.token,
                Is.Not.Null.And.Not.Empty,
                $"Authentication token should not be empty. " +
                $"Actual API response: {response.Content}"
            );


            TestContext.Progress.WriteLine(
                $"SUCCESS - Token generated: {authResponse.token}"
            );
        }


       
        ///EST 2: POST /booking - Create New Booking
        

        [Test]
        public async Task CreateBooking_ShouldReturnValidBooking()
        {
            // Arrange
            var newBooking = new Booking
            {
                Firstname = "Prajakta",
                Lastname = "Chavan",
                Totalprice = 1500,
                Depositpaid = true,

                Bookingdates = new BookingDates
                {
                    Checkin = "2026-08-01",
                    Checkout = "2026-08-05"
                },

                Additionalneeds = "Breakfast"
            };


            // Act
            var response =
                await _bookingClient.CreateBookingAsync(newBooking);


            // Print actual API response
            TestContext.Progress.WriteLine(
                "========== CREATE BOOKING RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {response.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {response.Content}"
            );

            TestContext.Progress.WriteLine(
                $"Error Message: {response.ErrorMessage}"
            );

            TestContext.Progress.WriteLine(
                "============================================="
            );


            // Validate HTTP status
            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {response.StatusCode}. " +
                $"Actual response: {response.Content}"
            );


            // Validate response body
            Assert.That(
                response.Content,
                Is.Not.Null.And.Not.Empty,
                "Create booking response body should not be empty."
            );


            // Deserialize response
            var createdBooking =
                JsonConvert.DeserializeObject<CreateBookingResponse>(
                    response.Content!
                );


            Assert.That(
                createdBooking,
                Is.Not.Null,
                $"Could not deserialize create booking response. " +
                $"Actual response: {response.Content}"
            );


            // Validate dynamically generated booking ID
            Assert.That(
                createdBooking!.BookingId,
                Is.GreaterThan(0),
                "Booking ID should be greater than zero."
            );


            // Validate all returned values
            Assert.Multiple(() =>
            {
                Assert.That(
                    createdBooking.Booking.Firstname,
                    Is.EqualTo(newBooking.Firstname),
                    "Firstname does not match."
                );

                Assert.That(
                    createdBooking.Booking.Lastname,
                    Is.EqualTo(newBooking.Lastname),
                    "Lastname does not match."
                );

                Assert.That(
                    createdBooking.Booking.Totalprice,
                    Is.EqualTo(newBooking.Totalprice),
                    "Total price does not match."
                );

                Assert.That(
                    createdBooking.Booking.Depositpaid,
                    Is.EqualTo(newBooking.Depositpaid),
                    "Deposit paid value does not match."
                );

                Assert.That(
                    createdBooking.Booking.Bookingdates.Checkin,
                    Is.EqualTo(newBooking.Bookingdates.Checkin),
                    "Check-in date does not match."
                );

                Assert.That(
                    createdBooking.Booking.Bookingdates.Checkout,
                    Is.EqualTo(newBooking.Bookingdates.Checkout),
                    "Check-out date does not match."
                );

                Assert.That(
                    createdBooking.Booking.Additionalneeds,
                    Is.EqualTo(newBooking.Additionalneeds),
                    "Additional needs do not match."
                );
            });


            TestContext.Progress.WriteLine(
                $"SUCCESS - Booking created with ID: " +
                $"{createdBooking.BookingId}"
            );
        }

        // TEST 3: GET /booking - Get All Booking IDs
        
        [Test]
        public async Task GetAllBookings_ShouldReturnBookingIds()
        {
            // Act
            var response =
                await _bookingClient.GetAllBookingsAsync();


            // Print actual API response
            TestContext.Progress.WriteLine(
                "========== GET ALL BOOKINGS RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {response.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {response.Content}"
            );

            TestContext.Progress.WriteLine(
                $"Error Message: {response.ErrorMessage}"
            );

            TestContext.Progress.WriteLine(
                "================================================"
            );


            // Validate HTTP status
            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {response.StatusCode}. " +
                $"Actual response: {response.Content}"
            );


            // Validate response body
            Assert.That(
                response.Content,
                Is.Not.Null.And.Not.Empty,
                "Get all bookings response body should not be empty."
            );


            // Deserialize JSON array
            var bookingIds =
                JsonConvert.DeserializeObject<List<BookingIdResponse>>(
                    response.Content!
                );


            Assert.That(
                bookingIds,
                Is.Not.Null,
                $"Could not deserialize booking IDs. " +
                $"Actual response: {response.Content}"
            );


            Assert.That(
                bookingIds,
                Is.Not.Empty,
                "Booking IDs list should not be empty."
            );


            Assert.That(
                bookingIds!.All(booking => booking.BookingId > 0),
                Is.True,
                "Every booking ID should be greater than zero."
            );


            TestContext.Progress.WriteLine(
                $"SUCCESS - Total booking IDs received: " +
                $"{bookingIds.Count}"
            );
        }


        
        // TEST 4: GET /booking/{id} - Get Booking by ID
        

        [Test]
        public async Task GetBookingById_ShouldReturnCreatedBooking()
        {
            // Arrange
            var newBooking = new Booking
            {
                Firstname = "Prajakta",
                Lastname = "Chavan",
                Totalprice = 2000,
                Depositpaid = true,

                Bookingdates = new BookingDates
                {
                    Checkin = "2026-09-01",
                    Checkout = "2026-09-05"
                },

                Additionalneeds = "Lunch"
            };


            // STEP 1 - Create new booking
            var createResponse =
                await _bookingClient.CreateBookingAsync(newBooking);


            Assert.That(
                createResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to create booking. " +
                $"Actual response: {createResponse.Content}"
            );


            Assert.That(
                createResponse.Content,
                Is.Not.Null.And.Not.Empty,
                "Create booking response body should not be empty."
            );


            var createdBooking =
                JsonConvert.DeserializeObject<CreateBookingResponse>(
                    createResponse.Content!
                );


            Assert.That(
                createdBooking,
                Is.Not.Null,
                $"Could not deserialize create booking response. " +
                $"Actual response: {createResponse.Content}"
            );


            // Capture dynamic booking ID
            int bookingId = createdBooking!.BookingId;


            Assert.That(
                bookingId,
                Is.GreaterThan(0),
                "Generated Booking ID should be greater than zero."
            );


            // STEP 2 - Fetch same booking using dynamic ID
            var getResponse =
                await _bookingClient.GetBookingByIdAsync(bookingId);


            TestContext.Progress.WriteLine(
                "========== GET BOOKING BY ID RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Booking ID: {bookingId}"
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {getResponse.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {getResponse.Content}"
            );

            TestContext.Progress.WriteLine(
                "================================================"
            );


            Assert.That(
                getResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {getResponse.StatusCode}. " +
                $"Actual response: {getResponse.Content}"
            );


            Assert.That(
                getResponse.Content,
                Is.Not.Null.And.Not.Empty,
                "Get booking by ID response body should not be empty."
            );


            var fetchedBooking =
                JsonConvert.DeserializeObject<Booking>(
                    getResponse.Content!
                );


            Assert.That(
                fetchedBooking,
                Is.Not.Null,
                $"Could not deserialize booking response. " +
                $"Actual response: {getResponse.Content}"
            );


            Assert.Multiple(() =>
            {
                Assert.That(
                    fetchedBooking!.Firstname,
                    Is.EqualTo(newBooking.Firstname)
                );

                Assert.That(
                    fetchedBooking.Lastname,
                    Is.EqualTo(newBooking.Lastname)
                );

                Assert.That(
                    fetchedBooking.Totalprice,
                    Is.EqualTo(newBooking.Totalprice)
                );

                Assert.That(
                    fetchedBooking.Depositpaid,
                    Is.EqualTo(newBooking.Depositpaid)
                );

                Assert.That(
                    fetchedBooking.Bookingdates.Checkin,
                    Is.EqualTo(newBooking.Bookingdates.Checkin)
                );

                Assert.That(
                    fetchedBooking.Bookingdates.Checkout,
                    Is.EqualTo(newBooking.Bookingdates.Checkout)
                );

                Assert.That(
                    fetchedBooking.Additionalneeds,
                    Is.EqualTo(newBooking.Additionalneeds)
                );
            });


            TestContext.Progress.WriteLine(
                $"SUCCESS - Booking ID {bookingId} was successfully fetched."
            );
        }


      
        // TEST 5: PUT /booking/{id} - Complete Update Booking
        

        [Test]
        public async Task UpdateBooking_ShouldUpdateAllBookingDetails()
        {
            // STEP 1 - Original booking data
            var originalBooking = new Booking
            {
                Firstname = "Prajakta",
                Lastname = "Chavan",
                Totalprice = 2000,
                Depositpaid = true,

                Bookingdates = new BookingDates
                {
                    Checkin = "2026-10-01",
                    Checkout = "2026-10-05"
                },

                Additionalneeds = "Breakfast"
            };


            // STEP 2 - Create booking
            var createResponse =
                await _bookingClient.CreateBookingAsync(originalBooking);


            Assert.That(
                createResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to create booking for PUT test. " +
                $"Actual response: {createResponse.Content}"
            );


            var createdBooking =
                JsonConvert.DeserializeObject<CreateBookingResponse>(
                    createResponse.Content!
                );


            Assert.That(
                createdBooking,
                Is.Not.Null,
                $"Could not deserialize create booking response. " +
                $"Actual response: {createResponse.Content}"
            );


            int bookingId = createdBooking!.BookingId;


            // STEP 3 - Generate token
            var tokenResponse =
                await _authClient.CreateTokenAsync();


            Assert.That(
                tokenResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to generate token. " +
                $"Actual response: {tokenResponse.Content}"
            );


            var authentication =
                JsonConvert.DeserializeObject<AuthResponse>(
                    tokenResponse.Content!
                );


            Assert.That(
                authentication!.token,
                Is.Not.Null.And.Not.Empty,
                "Authentication token should not be empty."
            );


            string token = authentication.token;


            // STEP 4 - Prepare completely updated data
            var updatedBooking = new Booking
            {
                Firstname = "Aarav",
                Lastname = "Patel",
                Totalprice = 3500,
                Depositpaid = false,

                Bookingdates = new BookingDates
                {
                    Checkin = "2026-11-10",
                    Checkout = "2026-11-15"
                },

                Additionalneeds = "Dinner"
            };


            // STEP 5 - PUT request
            var updateResponse =
                await _bookingClient.UpdateBookingAsync(
                    bookingId,
                    updatedBooking,
                    token
                );


            TestContext.Progress.WriteLine(
                "========== PUT BOOKING RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Booking ID: {bookingId}"
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {updateResponse.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {updateResponse.Content}"
            );

            TestContext.Progress.WriteLine(
                "=========================================="
            );


            Assert.That(
                updateResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {updateResponse.StatusCode}. " +
                $"Actual response: {updateResponse.Content}"
            );


            var returnedUpdatedBooking =
                JsonConvert.DeserializeObject<Booking>(
                    updateResponse.Content!
                );


            Assert.That(
                returnedUpdatedBooking,
                Is.Not.Null,
                $"Could not deserialize PUT response. " +
                $"Actual response: {updateResponse.Content}"
            );


            Assert.Multiple(() =>
            {
                Assert.That(
                    returnedUpdatedBooking!.Firstname,
                    Is.EqualTo(updatedBooking.Firstname)
                );

                Assert.That(
                    returnedUpdatedBooking.Lastname,
                    Is.EqualTo(updatedBooking.Lastname)
                );

                Assert.That(
                    returnedUpdatedBooking.Totalprice,
                    Is.EqualTo(updatedBooking.Totalprice)
                );

                Assert.That(
                    returnedUpdatedBooking.Depositpaid,
                    Is.EqualTo(updatedBooking.Depositpaid)
                );

                Assert.That(
                    returnedUpdatedBooking.Bookingdates.Checkin,
                    Is.EqualTo(updatedBooking.Bookingdates.Checkin)
                );

                Assert.That(
                    returnedUpdatedBooking.Bookingdates.Checkout,
                    Is.EqualTo(updatedBooking.Bookingdates.Checkout)
                );

                Assert.That(
                    returnedUpdatedBooking.Additionalneeds,
                    Is.EqualTo(updatedBooking.Additionalneeds)
                );
            });


            // STEP 6 - GET again to verify persistence
            var getResponse =
                await _bookingClient.GetBookingByIdAsync(bookingId);


            Assert.That(
                getResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK)
            );


            var fetchedUpdatedBooking =
                JsonConvert.DeserializeObject<Booking>(
                    getResponse.Content!
                );


            Assert.That(
                fetchedUpdatedBooking,
                Is.Not.Null
            );


            Assert.Multiple(() =>
            {
                Assert.That(
                    fetchedUpdatedBooking!.Firstname,
                    Is.EqualTo(updatedBooking.Firstname)
                );

                Assert.That(
                    fetchedUpdatedBooking.Lastname,
                    Is.EqualTo(updatedBooking.Lastname)
                );

                Assert.That(
                    fetchedUpdatedBooking.Totalprice,
                    Is.EqualTo(updatedBooking.Totalprice)
                );

                Assert.That(
                    fetchedUpdatedBooking.Depositpaid,
                    Is.EqualTo(updatedBooking.Depositpaid)
                );

                Assert.That(
                    fetchedUpdatedBooking.Bookingdates.Checkin,
                    Is.EqualTo(updatedBooking.Bookingdates.Checkin)
                );

                Assert.That(
                    fetchedUpdatedBooking.Bookingdates.Checkout,
                    Is.EqualTo(updatedBooking.Bookingdates.Checkout)
                );

                Assert.That(
                    fetchedUpdatedBooking.Additionalneeds,
                    Is.EqualTo(updatedBooking.Additionalneeds)
                );
            });


            TestContext.Progress.WriteLine(
                $"SUCCESS - Booking ID {bookingId} was completely updated " +
                $"and verified successfully."
            );
        }


       
        // TEST 6: PATCH /booking/{id} - Partial Update Booking
        

        [Test]
        public async Task PartialUpdateBooking_ShouldUpdateSelectedFieldsOnly()
        {
            // STEP 1 - Original booking
            var originalBooking = new Booking
            {
                Firstname = "Prajakta",
                Lastname = "Chavan",
                Totalprice = 2500,
                Depositpaid = true,

                Bookingdates = new BookingDates
                {
                    Checkin = "2026-12-01",
                    Checkout = "2026-12-05"
                },

                Additionalneeds = "Breakfast"
            };


            // STEP 2 - Create booking
            var createResponse =
                await _bookingClient.CreateBookingAsync(originalBooking);


            Assert.That(
                createResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to create booking for PATCH test. " +
                $"Actual response: {createResponse.Content}"
            );


            var createdBooking =
                JsonConvert.DeserializeObject<CreateBookingResponse>(
                    createResponse.Content!
                );


            Assert.That(
                createdBooking,
                Is.Not.Null,
                $"Could not deserialize response: {createResponse.Content}"
            );


            int bookingId = createdBooking!.BookingId;


            // STEP 3 - Generate authentication token
            var tokenResponse =
                await _authClient.CreateTokenAsync();


            Assert.That(
                tokenResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to generate token. " +
                $"Actual response: {tokenResponse.Content}"
            );


            var authentication =
                JsonConvert.DeserializeObject<AuthResponse>(
                    tokenResponse.Content!
                );


            Assert.That(
                authentication,
                Is.Not.Null
            );


            Assert.That(
                authentication!.token,
                Is.Not.Null.And.Not.Empty
            );


            string token = authentication.token;


            // STEP 4 - Prepare partial update
            var partialUpdate = new PartialBookingUpdate
            {
                Firstname = "UpdatedPrajakta",
                Additionalneeds = "Dinner"
            };


            // STEP 5 - PATCH request
            var patchResponse =
                await _bookingClient.PartialUpdateBookingAsync(
                    bookingId,
                    partialUpdate,
                    token
                );


            TestContext.Progress.WriteLine(
                "========== PATCH BOOKING RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Booking ID: {bookingId}"
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {patchResponse.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {patchResponse.Content}"
            );

            TestContext.Progress.WriteLine(
                "============================================"
            );


            Assert.That(
                patchResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Expected 200 OK but received {patchResponse.StatusCode}. " +
                $"Actual response: {patchResponse.Content}"
            );


            var patchedBooking =
                JsonConvert.DeserializeObject<Booking>(
                    patchResponse.Content!
                );


            Assert.That(
                patchedBooking,
                Is.Not.Null,
                $"Could not deserialize PATCH response. " +
                $"Actual response: {patchResponse.Content}"
            );


            // Verify changed and unchanged fields
            Assert.Multiple(() =>
            {
                // Changed fields
                Assert.That(
                    patchedBooking!.Firstname,
                    Is.EqualTo(partialUpdate.Firstname)
                );

                Assert.That(
                    patchedBooking.Additionalneeds,
                    Is.EqualTo(partialUpdate.Additionalneeds)
                );


                // Unchanged fields
                Assert.That(
                    patchedBooking.Lastname,
                    Is.EqualTo(originalBooking.Lastname)
                );

                Assert.That(
                    patchedBooking.Totalprice,
                    Is.EqualTo(originalBooking.Totalprice)
                );

                Assert.That(
                    patchedBooking.Depositpaid,
                    Is.EqualTo(originalBooking.Depositpaid)
                );

                Assert.That(
                    patchedBooking.Bookingdates.Checkin,
                    Is.EqualTo(originalBooking.Bookingdates.Checkin)
                );

                Assert.That(
                    patchedBooking.Bookingdates.Checkout,
                    Is.EqualTo(originalBooking.Bookingdates.Checkout)
                );
            });


            // STEP 6 - GET again to verify persistence
            var getResponse =
                await _bookingClient.GetBookingByIdAsync(bookingId);


            Assert.That(
                getResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK)
            );


            var fetchedPatchedBooking =
                JsonConvert.DeserializeObject<Booking>(
                    getResponse.Content!
                );


            Assert.That(
                fetchedPatchedBooking,
                Is.Not.Null
            );


            Assert.Multiple(() =>
            {
                Assert.That(
                    fetchedPatchedBooking!.Firstname,
                    Is.EqualTo(partialUpdate.Firstname)
                );

                Assert.That(
                    fetchedPatchedBooking.Additionalneeds,
                    Is.EqualTo(partialUpdate.Additionalneeds)
                );

                Assert.That(
                    fetchedPatchedBooking.Lastname,
                    Is.EqualTo(originalBooking.Lastname)
                );

                Assert.That(
                    fetchedPatchedBooking.Totalprice,
                    Is.EqualTo(originalBooking.Totalprice)
                );

                Assert.That(
                    fetchedPatchedBooking.Depositpaid,
                    Is.EqualTo(originalBooking.Depositpaid)
                );

                Assert.That(
                    fetchedPatchedBooking.Bookingdates.Checkin,
                    Is.EqualTo(originalBooking.Bookingdates.Checkin)
                );

                Assert.That(
                    fetchedPatchedBooking.Bookingdates.Checkout,
                    Is.EqualTo(originalBooking.Bookingdates.Checkout)
                );
            });


            TestContext.Progress.WriteLine(
                $"SUCCESS - Booking ID {bookingId} was partially updated " +
                $"and verified successfully."
            );
        }


       
        // TEST 7: DELETE /booking/{id} - Delete Booking
        

        [Test]
        public async Task DeleteBooking_ShouldDeleteBookingSuccessfully()
        {
            // STEP 1 - Prepare booking data
            var newBooking = new Booking
            {
                Firstname = "Prajakta",
                Lastname = "Chavan",
                Totalprice = 3000,
                Depositpaid = true,

                Bookingdates = new BookingDates
                {
                    Checkin = "2027-01-01",
                    Checkout = "2027-01-05"
                },

                Additionalneeds = "Breakfast"
            };


            // STEP 2 - Create booking
            var createResponse =
                await _bookingClient.CreateBookingAsync(newBooking);


            Assert.That(
                createResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to create booking for DELETE test. " +
                $"Actual response: {createResponse.Content}"
            );


            Assert.That(
                createResponse.Content,
                Is.Not.Null.And.Not.Empty,
                "Create booking response should not be empty."
            );


            var createdBooking =
                JsonConvert.DeserializeObject<CreateBookingResponse>(
                    createResponse.Content!
                );


            Assert.That(
                createdBooking,
                Is.Not.Null,
                $"Could not deserialize create booking response. " +
                $"Actual response: {createResponse.Content}"
            );


            // STEP 3 - Capture dynamic booking ID
            int bookingId = createdBooking!.BookingId;


            Assert.That(
                bookingId,
                Is.GreaterThan(0),
                "Generated Booking ID should be greater than zero."
            );


            // STEP 4 - Generate authentication token
            var tokenResponse =
                await _authClient.CreateTokenAsync();


            Assert.That(
                tokenResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.OK),
                $"Failed to generate authentication token. " +
                $"Actual response: {tokenResponse.Content}"
            );


            var authentication =
                JsonConvert.DeserializeObject<AuthResponse>(
                    tokenResponse.Content!
                );


            Assert.That(
                authentication,
                Is.Not.Null,
                $"Could not deserialize authentication response. " +
                $"Actual response: {tokenResponse.Content}"
            );


            Assert.That(
                authentication!.token,
                Is.Not.Null.And.Not.Empty,
                "Authentication token should not be empty."
            );


            string token = authentication.token;


            // STEP 5 - DELETE booking
            var deleteResponse =
                await _bookingClient.DeleteBookingAsync(
                    bookingId,
                    token
                );


            TestContext.Progress.WriteLine(
                "========== DELETE BOOKING RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Booking ID: {bookingId}"
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {deleteResponse.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {deleteResponse.Content}"
            );

            TestContext.Progress.WriteLine(
                $"Error Message: {deleteResponse.ErrorMessage}"
            );

            TestContext.Progress.WriteLine(
                "============================================="
            );


            // STEP 6 - Validate DELETE response
            Assert.That(
                deleteResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.Created),
                $"Expected 201 Created after deleting booking, " +
                $"but received {deleteResponse.StatusCode}. " +
                $"Actual response: {deleteResponse.Content}"
            );


            // STEP 7 - Try to GET deleted booking
            var getResponse =
                await _bookingClient.GetBookingByIdAsync(bookingId);


            TestContext.Progress.WriteLine(
                "========== GET AFTER DELETE RESPONSE =========="
            );

            TestContext.Progress.WriteLine(
                $"Booking ID: {bookingId}"
            );

            TestContext.Progress.WriteLine(
                $"Status Code: {getResponse.StatusCode}"
            );

            TestContext.Progress.WriteLine(
                $"Response Content: {getResponse.Content}"
            );

            TestContext.Progress.WriteLine(
                "==============================================="
            );


            // STEP 8 - Verify booking no longer exists
            Assert.That(
                getResponse.StatusCode,
                Is.EqualTo(HttpStatusCode.NotFound),
                $"Expected 404 Not Found after deleting Booking ID " +
                $"{bookingId}, but received {getResponse.StatusCode}. " +
                $"Actual response: {getResponse.Content}"
            );


            TestContext.Progress.WriteLine(
                $"SUCCESS - Booking ID {bookingId} was deleted successfully " +
                $"and confirmed unavailable with 404 Not Found."
            );
        }
    }
}