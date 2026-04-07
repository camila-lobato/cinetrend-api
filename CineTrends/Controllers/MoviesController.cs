using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using CineTrends.Models;

namespace CineTrends.Controllers;

public class MoviesController : Controller
{
    private readonly HttpClient _httpClient;

    public MoviesController()
    {
        _httpClient = new HttpClient();
    }

    public async Task<IActionResult> Index()
    {
        var url = "https://api.themoviedb.org/3/movie/popular?language=pt-BR&page=1";

        // 🔑 coloque sua API Key aqui
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiJ9.eyJhdWQiOiJjYWIyNjkxNDRhYTg3NjdlNzBjNjEwMGZmNDAwMDc5NiIsIm5iZiI6MTc3NTU2NzA5NC43MzUwMDAxLCJzdWIiOiI2OWQ1MDBmNmFkNzU2YmE5NGUzMTNjY2EiLCJzY29wZXMiOlsiYXBpX3JlYWQiXSwidmVyc2lvbiI6MX0.jQh-QhhnL1jQc57bBfD4FddXJlzmRkMp6Ph1salNnq8");

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return View(new List<Movie>());

        var json = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var data = JsonSerializer.Deserialize<MovieResponse>(json, options);

        return View(data?.Results ?? new List<Movie>());
    }
}