using p10_http_client.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace p10_http_client.Db
{
    public class HttpClientHandlerInsecure : HttpClientHandler
    {
        public HttpClientHandlerInsecure()
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
        }
    }

    public class RestService
    {
        private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandlerInsecure())
        {
            // Set your REST service base address and port
            BaseAddress = new Uri("https://localhost:7234/"),
        };

        public async Task<List<Workout>> GetWorkoutsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<Workout>>("workouts") ?? new List<Workout>();
        }

        public async Task<Workout?> GetWorkoutAsync(int id)
        {
            return await httpClient.GetFromJsonAsync<Workout>($"workouts/{id}");
        }

        public async Task CreateWorkoutAsync(Workout workout)
        {
            using HttpResponseMessage response = await httpClient.PostAsJsonAsync("workouts", workout);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateWorkoutAsync(Workout workout)
        {
            using HttpResponseMessage response = await httpClient.PutAsJsonAsync($"workouts/{workout.WorkoutId}", workout);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteWorkoutAsync(int id)
        {
            using HttpResponseMessage response = await httpClient.DeleteAsync($"workouts/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
