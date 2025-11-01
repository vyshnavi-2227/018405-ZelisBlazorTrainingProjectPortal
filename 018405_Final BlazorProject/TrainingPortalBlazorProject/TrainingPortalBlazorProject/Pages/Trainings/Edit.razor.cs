using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public partial class Edit
    {

        [Parameter]
        public int trainingid { get; set; }

        public Training Training { get; set; }

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }

        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainingAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            Training = await client.GetFromJsonAsync<Training>(trainingid.ToString());
        }

        private async Task UpdateTraining()
        {
            await client.PutAsJsonAsync(trainingid.ToString(), Training);
            Navigation.NavigateTo("/trainings");
        }
    }
}
    

