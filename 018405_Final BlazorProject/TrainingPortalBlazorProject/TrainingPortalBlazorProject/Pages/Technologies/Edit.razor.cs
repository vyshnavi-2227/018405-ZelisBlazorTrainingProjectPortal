using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Technologies
{
    [Authorize]
    public  partial class Edit
    {
        [Parameter]
        public int Tid { get; set; }
        public Technology technology { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public NavigationManager NavManager { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TechAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            technology = await client.GetFromJsonAsync<Technology>(Tid.ToString());
        }
        public async Task UpdateTechnology()
        {
            await client.PutAsJsonAsync<Technology>(Tid.ToString(), technology);
            NavManager.NavigateTo("/technologies");
        }
    }
}
