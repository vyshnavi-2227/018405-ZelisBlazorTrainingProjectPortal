using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Security.Cryptography;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public partial  class TraineeDelete
    {

        [Parameter]
        public int tid { get; set; }

        [Parameter]
        public int empid { get; set; }

        public Trainee trainee { get; set; }

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }

        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Fetch trainee details for confirmation
            trainee = await client.GetFromJsonAsync<Trainee>($"{tid.ToString()}/{empid.ToString()}");
        }

        private async Task DeleteTrainee()
        {
            // Delete trainee using composite key
            await client.DeleteAsync($"{tid.ToString()}/{empid.ToString()}");
            Navigation.NavigateTo($"/traineeindex/{tid}");
        }
    }

}
 
