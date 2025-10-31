using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages.Trainings
{
    [Authorize]
    public partial class EditTrainee
    {
        [Parameter]
        public string trainingid { get; set; }
        [Parameter]
        public string empid { get; set; }
        public string status { get; set; }
        public Trainee trainee { get; set; } = new Trainee();
        [Inject]

        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public NavigationManager NavManager { get; set; }
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("TraineeAPI");
            string token = await Session.GetTokenAsync();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            trainee = await client.GetFromJsonAsync<Trainee>($"GetByTranIdEmpId/{trainingid}/{empid}");
        }
        private async Task UpdateTrainee()
        {
            //status = trainee.Status;
            await client.PutAsJsonAsync<Trainee>($"{trainingid}/{empid}", trainee);
            trainee = new Trainee();
            NavManager.NavigateTo($"/trainings/trainees/{trainingid}");
        }
    }
}
