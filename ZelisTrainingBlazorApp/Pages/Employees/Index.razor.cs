using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Employees
{
    [Authorize]
    public partial class Index
    {
        List<Employee> employees;
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }

        //[Inject] public AuthenticationStateProvider AuthStateProvider { get; set; }
        [Inject] public NavigationManager NavManager { get; set; }


        protected override async Task OnInitializedAsync()
        {
            
            client = ClientFactory.CreateClient("EmpAPI");
            await GetAllEmployees();
        }
        private async Task GetAllEmployees()
        {
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            employees = await client.GetFromJsonAsync<List<Employee>>("");
        }
    }
}
