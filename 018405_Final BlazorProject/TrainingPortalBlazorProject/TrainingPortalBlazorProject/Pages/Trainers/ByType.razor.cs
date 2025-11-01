using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Reflection.Emit;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainers
{
    [Authorize]
    public partial  class ByType
    {
        List<Trainer> Trainers;
        [Inject]
        public IHttpClientFactory clientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Parameter]
        public string Type { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = clientFactory.CreateClient("TrainerAPI");
            await GetTrainersByType();
        }
        private async Task GetTrainersByType()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainers = await client.GetFromJsonAsync<List<Trainer>>($"Bytype/{Type}");
           
        }
    }
}
