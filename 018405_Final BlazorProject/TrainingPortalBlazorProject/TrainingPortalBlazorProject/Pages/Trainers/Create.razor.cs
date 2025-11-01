using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainers
{
    [Authorize]
    public partial class Create
    {
        public Trainer Trainer { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager Navigation { get; set; }

        [Inject]
        public ISession Session { get; set; }
        string token;

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainerAPI");
             token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainer = new Trainer();
        }
        private async Task SaveTrainer()
        {
            await client.PostAsJsonAsync<Trainer>($"{token}", Trainer);
            Navigation.NavigateTo("/trainers");
        }

    }
}
