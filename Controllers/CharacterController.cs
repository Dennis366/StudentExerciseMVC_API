using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StudentExerciseMVC_API.Models;
using System.Net.Http.Headers;

namespace StudentExerciseMVC_API.Controllers
{
    public class CharacterController : Controller
    {
        // public IActionResult Index()

        public async Task<IActionResult> Index()
        {
            // Fetch the JSON string from URL.
            List<CharacterViewModel> characters = new List<CharacterViewModel>();

            // Characters API
            string url = "https://mocki.io/v1/e2ef3596-b883-48c0-80f9-c3b6b80d989e";

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage getData = await httpClient.GetAsync(url);

                if (getData.IsSuccessStatusCode)
                {
                    string results = await getData.Content.ReadAsStringAsync();
                    characters = JsonConvert.DeserializeObject<List<CharacterViewModel>>(results);
                }
                else
                {
                    Console.WriteLine("Error calling web API.");
                }
            }

            return View(characters);
        }
    }
}