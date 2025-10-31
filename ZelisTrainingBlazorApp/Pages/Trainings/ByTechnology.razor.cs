using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainings
{
    [Authorize]
    public partial class ByTechnology
    {
        [Parameter]
        public string techid { get; set; }
        List<Training> trainings;
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TrainingAPI");
            await GetAllTrainingsByTechnology();
        }
        private async Task GetAllTrainingsByTechnology()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainings = await client.GetFromJsonAsync<List<Training>>($"GetByTechId/{techid}");
        }
    }
}
