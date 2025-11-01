using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public partial  class ByTechnology
    {

        [Parameter]
        public int Tid { get; set; }

        List<Training> trainings;

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }

        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainingAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            await GetAllTrainingsByTechnology();
        }

        private async Task GetAllTrainingsByTechnology()
        {
            trainings = await client.GetFromJsonAsync<List<Training>>($"ByTechnology/{Tid}");
        }
    }

}

