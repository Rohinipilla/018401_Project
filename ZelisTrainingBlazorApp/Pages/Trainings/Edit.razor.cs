using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainings
{
    [Authorize]
    public partial class Edit
    {
        [Parameter]
        public string trainingid { get; set; }
        public Training training { get; set; } = new Training();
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
            client = ClientFactory.CreateClient("TrainingAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            training = await client.GetFromJsonAsync<Training>($"GetByTrainingId/{trainingid}");
        }
        private async Task UpdateTraining()
        {
            await client.PutAsJsonAsync<Training>($"GetByTrainingId/{trainingid}", training);
            training = new Training();
            NavManager.NavigateTo("/trainings");
        }
    }
}
