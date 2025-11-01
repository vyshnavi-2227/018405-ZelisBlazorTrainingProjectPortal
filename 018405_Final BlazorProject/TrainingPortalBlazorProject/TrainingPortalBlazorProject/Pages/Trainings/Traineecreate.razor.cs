using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject.Pages.Trainings
{
    [Authorize]
    public  partial class Traineecreate
    {
        [Parameter]
        public int tid { get; set; }
        public List<Employee> EmployeeList { get; set; }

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

            trainee = new Trainee

            {

                TrainingId = tid,

            };

            EmployeeList = await client.GetFromJsonAsync<List<Employee>>("http://localhost:5220/api/Employee/");

        }

        protected async Task CreateTrainee()

        {

            await client.PostAsJsonAsync<Trainee>("", trainee);

            Navigation.NavigateTo($"traineeindex/{tid}");

        }

    }


}

