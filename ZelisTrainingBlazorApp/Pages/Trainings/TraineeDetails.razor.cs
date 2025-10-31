using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainings
{
    [Authorize]
    public partial class TraineeDetails
    {
        [Parameter]
        public string trainingid { get; set; }
        [Parameter]
        public string empid { get; set; }
        public Trainee trainee { get; set; } = new Trainee();
        [Inject]
        //private IEmployeeRepository empRepo {get; set;}
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        //[Inject]
        //public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //employees = empRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = await client.GetFromJsonAsync<Trainee>($"GetByTranIdEmpId/{trainingid}/{empid}");
        }
    }
}
