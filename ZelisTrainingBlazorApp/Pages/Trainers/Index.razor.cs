using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainers
{
    [Authorize]
    public partial class Index
    {
        List<Trainer> trainers;
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
         
            client = ClientFactory.CreateClient("TrainerAPI");

            await GetAllTrainers();
        }
        private async Task GetAllTrainers()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainers = await client.GetFromJsonAsync<List<Trainer>>("");
        }
    }
}
