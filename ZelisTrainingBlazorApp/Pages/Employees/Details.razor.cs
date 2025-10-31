using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Employees
{
    [Authorize]
    public partial class Details
    {
        [Parameter]
        public string eid { get; set; }
        public Employee Employee { get; set; }
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;

        [Inject]
        public ISession Session { get; set; }

        protected override async Task OnInitializedAsync()
        {

            client = ClientFactory.CreateClient("EmpAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            Employee = await client.GetFromJsonAsync<Employee>($"ByEmpId/{eid}");

        }
    }
}
