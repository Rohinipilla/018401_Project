using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainers
{
    [Authorize]
    public partial class ByType
    {
        [Parameter]
        public string trainerid { get; set; }
        List<Trainer> trainers;
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //employees = empRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("TrainerAPI");
            //employees = await client.GetFromJsonAsync<List<Employee>>("");
            await GetAllTrainersByType();
        }
        private async Task GetAllTrainersByType()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainers = await client.GetFromJsonAsync<List<Trainer>>($"ByType/{trainerid}");
        }
    }
}
