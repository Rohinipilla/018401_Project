using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainers
{
    [Authorize]
    public partial class Edit
    {
        [Parameter]
        public string trainerid { get; set; }
        public Trainer trainer { get; set; } = new Trainer();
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
            client = ClientFactory.CreateClient("TrainerAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            //employee = new Employee();
            trainer = await client.GetFromJsonAsync<Trainer>($"GetByTrainerId/{trainerid}");
        }
        private async Task UpdateTrainer()
        {
            await client.PutAsJsonAsync<Trainer>($"GetByTrainerId/{trainerid}", trainer);
            trainer = new Trainer();
            NavManager.NavigateTo("/trainers");
        }
    }
}
