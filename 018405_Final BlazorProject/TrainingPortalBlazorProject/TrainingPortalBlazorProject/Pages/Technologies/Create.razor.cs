using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Technologies
{
    [Authorize]
    public  partial class Create
    {
        public Technology technology { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager NavManager { get; set; }
        string token;
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TechAPI");
            token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            technology = new Technology();
        }
        public async Task SaveTechnology()
        {
            await client.PostAsJsonAsync<Technology>($"{token}", technology);
            NavManager.NavigateTo("/technologies");
        }
    }
}
