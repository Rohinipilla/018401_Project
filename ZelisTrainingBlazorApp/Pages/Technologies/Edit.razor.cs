using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Technologies
{
    [Authorize]
    public partial class Edit
    {
        [Parameter]
        public string techid { get; set; }
        public Technology technology { get; set; } = new Technology();
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //employees = empRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("TechAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            //employee = new Employee();
            technology = await client.GetFromJsonAsync<Technology>($"GetByTechId/{techid}");
        }
        private async Task UpdateTechnology()
        {
            await client.PutAsJsonAsync<Technology>($"GetByTechId/{techid}", technology);
            technology = new Technology();
            NavManager.NavigateTo("/technologies");
        }
    }
}
