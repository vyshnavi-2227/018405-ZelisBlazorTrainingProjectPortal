using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Security.Cryptography;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainers
{
    [Authorize]
    public partial class Edit
    {

        [Parameter]
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainerAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Trainer = await client.GetFromJsonAsync<Trainer>(TrainerId.ToString()); ;
        }
        private async Task UpdateTrainer()
        {
            await client.PutAsJsonAsync<Trainer>(TrainerId.ToString(), Trainer);
            Navigation.NavigateTo(" /trainers");
        }
    }
}
    

