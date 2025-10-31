using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainings
{
    [Authorize]
    public partial class CreateTrainee
    {
        [Parameter]
        public string trainingid { get; set; }
        public Trainee trainee { get; set; }

        public List<Employee> EmployeeList { get; set; } = new();
        [Inject]
        
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        [Inject]
        public IJSRuntime jsRuntime { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //employees = empRepo.GetAllEmployees();
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = new Trainee
            {
                TrainingId = trainingid
            };
            EmployeeList = await client.GetFromJsonAsync<List<Employee>>("http://localhost:5057/api/Employee/");
        }
        private async Task SaveTrainee()
        {

            await client.PostAsJsonAsync<Trainee>("", trainee);
            NavManager.NavigateTo($"/trainings/trainees/{trainingid}");
           
        }
    }
}
