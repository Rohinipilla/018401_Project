using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Technologies
{
    [Authorize]
    public partial class ByLevel
    {
        [Parameter]
        public string level { get; set; }
        List<Technology> technologies;
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //employees = empRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("TechAPI");
            //employees = await client.GetFromJsonAsync<List<Employee>>("");
            await GetAllTechnologiesByLevel();
        }
        private async Task GetAllTechnologiesByLevel()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            technologies = await client.GetFromJsonAsync<List<Technology>>($"GetByLevel/{level}");
        }
    }
}
