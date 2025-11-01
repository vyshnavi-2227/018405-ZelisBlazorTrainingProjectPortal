using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public  partial class TraineeEdit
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
            trainee = await client.GetFromJsonAsync<Trainee>($"{tid.ToString()}/{empid.ToString()}");
        }
           

        private async Task UpdateTrainee()
        {
           
            await client.PutAsJsonAsync(($"{tid.ToString()}/{empid.ToString()}"), trainee);
            Navigation.NavigateTo($"/traineeindex/{tid}");
        }
    }

}

