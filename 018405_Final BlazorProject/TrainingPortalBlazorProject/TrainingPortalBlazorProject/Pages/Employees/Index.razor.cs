using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Employees
{
    [Authorize]
    public partial  class Index
    {
        List<Employee> Employees;

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("EmployeeAPI");
            await GetAllEmployees();
        }

        private async Task GetAllEmployees()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Employees = await client.GetFromJsonAsync<List<Employee>>("");
        }

    }
}
