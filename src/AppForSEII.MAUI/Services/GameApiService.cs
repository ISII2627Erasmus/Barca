using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AppForSEII.MAUI.Models;
using Microsoft.Maui.Storage;

namespace AppForSEII.MAUI.Services;

public record GameResult(GetGameDTO? Game, string? Error);
public record GamesResult(
    List<GetGameDTO> Games,
    string? Error,
    bool IsCached = false);

public class GameApiService
{
    // The API has no "list games" endpoint, so the Matches page asks for ids 1..MaxGameId.
    private const int MaxGameId = 20;

    private readonly HttpClient _http;
    private static string CachePath =>
    Path.Combine(FileSystem.AppDataDirectory, "games_cache.json");

    public GameApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<GameResult> GetGameAsync(int id)
    {
        try
        {
            var response = await _http.GetAsync($"api/Games/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return new GameResult(null, $"Match {id} does not exist.");

            response.EnsureSuccessStatusCode();
            var game = await response.Content.ReadFromJsonAsync<GetGameDTO>();
            return new GameResult(game, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            System.Diagnostics.Debug.WriteLine($"[GameApiService] {ex.Message}");
            return new GameResult(null, "Could not load the match. Is AppForSEII.API running?");
        }
    }
    private async Task SaveCacheAsync(List<GetGameDTO> games)
    {
        try
        {
            var json = JsonSerializer.Serialize(games);
            await File.WriteAllTextAsync(CachePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[Games Cache] {ex.Message}");
        }
    }

    private async Task<List<GetGameDTO>?> LoadCacheAsync()
    {
        try
        {
            if (!File.Exists(CachePath))
                return null;

            var json = await File.ReadAllTextAsync(CachePath);

            return JsonSerializer.Deserialize<List<GetGameDTO>>(json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[Games Cache] {ex.Message}");

            return null;
        }
    }
    public async Task<GamesResult> GetGamesAsync()
    {
        var tasks = Enumerable.Range(1, MaxGameId)
            .Select(GetGameAsync).ToList();

        var results = await Task.WhenAll(tasks);

        var games = results
            .Where(r => r.Game != null)
            .Select(r => r.Game!)
            .OrderBy(g => g.Date)
            .ToList();

        var hasErrors = results.Any(r =>
            r.Error != null &&
            !r.Error.EndsWith("does not exist."));

        if (hasErrors)
        {
            var cachedGames = await LoadCacheAsync();

            if (cachedGames != null)
                return new GamesResult(cachedGames, null, true);

            return new GamesResult(
                games,
                "Could not load all matches. No saved data available.");
        }

        await SaveCacheAsync(games);

        return new GamesResult(games, null);
    }
}
