using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using TestProject2.Models;

namespace TestProject2
{
    [TestFixture]
    public class Tests
    {
        //step 1
        private RestClient client;

        private const string BaseUrl = "http://144.91.123.158:81/";

        private const string Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiJkZDE3MTA0Yy0zNDJjLTRjYTItOTUzMC0yMTU3ZDUyODc2N2QiLCJpYXQiOiIwNC8xNy8yMDI2IDE3OjAyOjExIiwiVXNlcklkIjoiNGJlMDA1ZjYtNmQxNy00NDQ2LTc0YmEtMDhkZTc2OGU4Zjk3IiwiRW1haWwiOiJzb3VwYUBleGFtcGxlLmNvbSIsIlVzZXJOYW1lIjoic291cGExMjMiLCJleHAiOjE3NzY0NjY5MzEsImlzcyI6IkZvb2R5X0FwcF9Tb2Z0VW5pIiwiYXVkIjoiRm9vZHlfV2ViQVBJX1NvZnRVbmkifQ.Yh2x5i80HIBXvP3u-oXKgUWhinKU7mW0qhvWhbhttss";

        private const string userName = "soupa123";

        private const string Password = "soup123";

        // za test 2 
        private static string lastCreatedFoodId;


        [OneTimeSetUp]

        public void Setup()
        {

            string jwtToken;

            if (!string.IsNullOrWhiteSpace(Token))
            {
                jwtToken = Token;
            }
            else
            {
                jwtToken = GetJwtToken(userName, Password);
            }

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            this.client = new RestClient(options);
        }

        private string GetJwtToken(string userName, string password)
        {
            var tempClient = new RestClient(BaseUrl);
            var request = new RestRequest("api/User/Authentication", Method.Post);
            request.AddJsonBody(new { userName, password });
            var response = tempClient.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                var token = content.GetProperty("accessToken").GetString();

                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new InvalidOperationException("Token is null or empty.");
                }
                return token;
            }
            else
            {
                throw new InvalidOperationException($"Failed to authenticate. Status code: {response.StatusCode}, Response: {response.Content}");
            }
        }

        [Order(1)]
        [Test]

        public void CreateFood_ShouldReturnSuccess()
        {
            var request = new RestRequest("api/Food/Create", Method.Post);
            var food = new FoodDTO
            {
                Name = "Test Food",
                Description = "This is a test food item.",
                Url = ""
            };
            request.AddJsonBody(food);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(apiResponse.FoodId, Is.Not.Null.And.Not.Empty);
            lastCreatedFoodId = apiResponse.FoodId;
        }

        [Order(2)]
        [Test]

        public void EditTitleFood_ShouldReturnSuccess()
        {
            var request = new RestRequest($"api/Food/Edit/{lastCreatedFoodId}", Method.Patch);


            var editedFood = new[]
            {
                new
                {
                path = "/name",
                op = "replace",
                value = "Edited Food"
                 }
            };



            request.AddJsonBody(editedFood);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var editResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(editResponse.Msg, Is.EqualTo("Successfully edited"));

        }

        [Order(3)]
        [Test]

        public void GetAllFoods_ShouldReturnSuccess()
        {
            var request = new RestRequest("api/Food/All", Method.Get);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var editResponse = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);
            Assert.That(editResponse, Is.Not.Null.And.Not.Empty);
        }

        [Order(4)]
        [Test]

        public void DeleteFood_ShouldReturnSuccess()
        {
            var request = new RestRequest($"api/Food/Delete/{lastCreatedFoodId}", Method.Delete);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var deleteResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(deleteResponse.Msg, Is.EqualTo("Deleted successfully!"));

        }

        [Order(5)]
        [Test]

        public void TryToCreateFoodWithoutName_ShouldReturnBadRequest()
        {
            var request = new RestRequest("api/Food/Create", Method.Post);
            var food = new FoodDTO
            {
                Name = "",
                Description = "",
                Url = ""
            };
            request.AddJsonBody(food);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Order(6)]
        [Test]

        public void TrytoEditNonExistingFood_ShouldReturnNotFound()
        {
            var request = new RestRequest($"api/Food/Edit/{Guid.NewGuid()}", Method.Patch);
            var editedFood = new[]
            {
                new
                {
                path = "/name",
                op = "replace",
                value = "Edited Food"
                 }
            };
            request.AddJsonBody(editedFood);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            var newResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(newResponse.Msg, Is.EqualTo("No food revues..."));
        }

        [Order(7)]
        [Test]

        public void TryToDeleteNonExistingFood_ShouldReturnBadRequest()
        {
            var request = new RestRequest($"api/Food/Delete/{Guid.NewGuid()}", Method.Delete);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            var deleteResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(deleteResponse.Msg, Is.EqualTo("Unable to delete this food revue!"));

        }
            // step 2
            [OneTimeTearDown]
            public void TearDown()
            {
                this.client.Dispose();
            }
     }

 }


