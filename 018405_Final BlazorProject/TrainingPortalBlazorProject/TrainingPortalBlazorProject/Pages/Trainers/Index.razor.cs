using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainers
{
    [Authorize]
    public  partial class Index
    {
        List<Trainer> Trainers;
        [Inject]
        public IHttpClientFactory clientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = clientFactory.CreateClient("TrainerAPI");
            await GetAllTrainers();
        }

        private async Task GetAllTrainers()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainers = await client.GetFromJsonAsync<List<Trainer>>("");
        }
    }
}
