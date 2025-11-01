using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public partial class ByStatus
    {


        [Parameter]
        public string status { get; set; }

        [Parameter]
        public int tid { get; set; }

        List<Trainee> trainees;

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }

        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            await GetTraineesByStatus();
        }

        private async Task GetTraineesByStatus()
        {
            trainees = await client.GetFromJsonAsync<List<Trainee>>($"status/{status}");
        }
    }

}

