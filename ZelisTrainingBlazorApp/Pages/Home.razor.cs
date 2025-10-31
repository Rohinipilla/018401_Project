using Microsoft.AspNetCore.Components;
using ZelisTrainingBlazorApp.Models;

namespace ZelisTrainingBlazorApp.Pages
{
    public partial class Home
    {
        [Inject]
        public IHttpClientFactory ClientFactory { get; set; }
        HttpClient client;
        [Inject]
        public ISession Session { get; set; }
        protected override async Task OnInitializedAsync()
        {
            client = ClientFactory.CreateClient("AuthAPI");
            string userName = "rohini@zelis.com";
            string role = "Admin";
            string secretKey = "My name is Rohini Pilla working with Zelis India at Hyderabad office";
            string token = await client.GetStringAsync($"{userName}/{role}/{secretKey}");
            await Session.SetTokenAsync(token);
        }
    }
}
