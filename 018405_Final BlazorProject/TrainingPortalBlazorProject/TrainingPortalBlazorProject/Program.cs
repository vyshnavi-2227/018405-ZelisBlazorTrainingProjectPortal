using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TrainingPortalBlazorProject.Authentication;
using TrainingPortalBlazorProject.Models;

namespace TrainingPortalBlazorProject
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<HttpClient>();
            builder.Services.AddSingleton<ISession, Session>();
            builder.Services.AddScoped<BrowserStorageService>();
            builder.Services.AddScoped<CustomAuthStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthStateProvider>());
            builder.Services.AddHttpClient("AuthAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5057/api/Auth/");
                client.DefaultRequestHeaders.Add("Accept", "application/text");
            });
            builder.Services.AddHttpClient("EmployeeAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5220/api/Employee/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient("TechAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5227/api/Technology/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient("TrainerAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5140/api/Trainer/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient("TrainingAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5133/api/Training/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient("TraineeAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5133/api/Trainee/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddHttpClient("UserAPI", client =>
            {
                client.BaseAddress = new Uri(@"http://localhost:5057/api/User/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
           
            await builder.Build().RunAsync();
        }
    }
}
