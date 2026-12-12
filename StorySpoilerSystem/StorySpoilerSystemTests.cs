using RestSharp;
using RestSharp.Authenticators;
using StorySpoilerSystem.DTOs;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StorySpoilerSystem
{
    public class StorySpoilerSystemTests
    {
        private const string BaseUrl = "http://144.91.123.158:100/api";
        private const string UserName = "hristo";
        private const string Password = "SCm5AdP5fRg!";
        private RestClient _client = null!;
        private static string? _storyId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var authenticationClient = new RestClient(BaseUrl);
            var request = new RestRequest("User/Authentication", Method.Post)
                .AddJsonBody(new
                {
                    userName = UserName,
                    password = Password
                });

            RestResponse<AuthenticationDTO> response = await authenticationClient.ExecuteAsync<AuthenticationDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.AccessToken, Is.Not.Null.And.Not.Empty);

            _client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(response.Data!.AccessToken!)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            _client.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateStorySpoilerWithRequiredFields_ReturnsCreatedAndCreatedSuccessMessage()
        {
            var request = new RestRequest("Story/Create", Method.Post)
                .AddJsonBody(new StoryDTO
                {
                    Title = $"Test Story Spoiler {DateTime.UtcNow:yyyyMMddHHmmss}",
                    Description = "Story Spoiler created by the automated API tests"
                });

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
            Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
            _storyId = response.Data!.StoryId;
        }

        [Test, Order(2)]
        public async Task EditCreatedStorySpoiler_ReturnsOkAndEditedSuccessMessage()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);

            var request = new RestRequest($"Story/Edit/{_storyId}", Method.Put)
                .AddJsonBody(new StoryDTO
                {
                    Title = $"Edited Test Story Spoiler {DateTime.UtcNow:yyyyMMddHHmmss}",
                    Description = "Edited Story Spoiler created by the automated API tests"
                });

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public async Task GetAllStorySpoiler_ReturnsOkAndAllStorySpoilers()
        {
            var request = new RestRequest("Story/All", Method.Get);

            RestResponse response = await _client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public async Task DeleteStorySpoiler_ReturnsOkAndDeletedSuccessMessage()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(
                new RestRequest($"Story/Delete/{_storyId}", Method.Delete));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateStorySpoilerWithoutRequiredFields_ReturnsBadRequest()
        {
            var request = new RestRequest("Story/Create", Method.Post)
            .AddJsonBody(new StoryDTO
            {
                Title = string.Empty,
                Description = string.Empty
            });

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNotExistingStorySpoiler_ReturnsNotFoundAndNoSpoilersMessage()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);

            var request = new RestRequest($"Story/Edit/{_storyId}", Method.Put)
                .AddJsonBody(new StoryDTO
                {
                    Title = $"Edited Test Story Spoiler {DateTime.UtcNow:yyyyMMddHHmmss}",
                    Description = "Edited Story Spoiler created by the automated API tests"
                });

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingStorySpoiler_ReturnsBadRequestAndUnableToFindMessage()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);

            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(
                new RestRequest($"Story/Delete/{_storyId}", Method.Delete));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }
    }
}
