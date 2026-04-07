using System.Text.Json.Serialization;

namespace CineTrends.Models;

public class MovieResponse
{
    [JsonPropertyName("results")]
    public List<Movie> Results { get; set; }
}