using System.Text.Json;
using CustomerServiceSample.Console.Models;

namespace CustomerServiceSample.Console.Services;

public class IntentionService
{
    public static async Task<List<Intention>> LoadIntentionsAsync()
    {
        var intentionJson = await File.ReadAllTextAsync("intentions.json");
        var intentionConfig = JsonSerializer.Deserialize<IntentionConfig>(intentionJson, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        return intentionConfig?.Intentions ?? new List<Intention>();
    }
}
