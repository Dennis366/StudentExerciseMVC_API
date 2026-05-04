using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using StudentExerciseMVC_API.Models;
using System.Net.Http.Headers;

public class CocktailController : Controller
{
    // public IActionResult Index()

    public async Task<IActionResult> Index()
    {
        // Fetch the JSON string from URL.
        List<CocktailViewModel> drinks = new List<CocktailViewModel>();

        // Drinks from thecocktaildb.com API
        string url = "https://www.thecocktaildb.com/api/json/v1/1/filter.php?c=Cocktail";

        using (HttpClient httpClient = new HttpClient())
        {
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            HttpResponseMessage getData = await httpClient.GetAsync(url);

            if (getData.IsSuccessStatusCode)
            {
                string results = await getData.Content.ReadAsStringAsync();

                JObject json = JObject.Parse(results);
                JArray drinkArray = (JArray)json["drinks"];

                drinks = drinkArray.ToObject<List<CocktailViewModel>>();
            }
            else
            {
                Console.WriteLine("Error calling web API.");
            }
        }

        return View(drinks);
    }
}