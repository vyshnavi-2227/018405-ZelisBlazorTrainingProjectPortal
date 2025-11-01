using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Technologies
{
    [Authorize]
    public partial class Index
    {
        List<Technology> Technologies;

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TechAPI");
            await GetAllTechnologies();
        }
        public async Task GetAllTechnologies()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Technologies = await client.GetFromJsonAsync<List<Technology>>("");
        }
    }
}
