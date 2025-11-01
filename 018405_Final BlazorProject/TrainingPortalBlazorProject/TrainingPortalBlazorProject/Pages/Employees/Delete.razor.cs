using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Employees
{
    [Authorize]
    public  partial class Delete
    {
        [Parameter]
        public int eid { get; set; }
        public Employee Employee { get; set; } = new Employee();

        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        [Inject]
        public NavigationManager Navigation { get; set; }

        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("EmployeeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Employee = await client.GetFromJsonAsync<Employee>(eid.ToString());

        }

        private async Task DeleteEmployee()
        {
            await client.DeleteAsync(eid.ToString());
            Navigation.NavigateTo("/employees");
        }
    }
}

