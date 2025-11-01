using Microsoft.AspNetCore.Components;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages
{
    public partial class Home
    {

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {
            //employees = employeeRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("AuthAPI");
            string username = "vysh@gmail.com";
            string role = "Admin";
            string secretkey = "My name is vyshnavi working in Zelis India at Hyderabad office";
            string token = await client.GetStringAsync($"{username}/{role}/{secretkey}");
            await Session.SetTokenAsync(token);
        }
    }
}
