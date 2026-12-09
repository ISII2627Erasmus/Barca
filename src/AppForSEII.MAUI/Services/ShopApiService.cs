using System.Net.Http.Json;
using System.Text.Json;
using AppForSEII.MAUI.Models;

namespace AppForSEII.MAUI.Services;

public record ItemsResult(List<ItemsForPurchaseDTO> Items, string? Error);
public record PurchaseResult(PurchaseDetailDTO? Purchase, List<string> Errors)
{
    public bool Success => Purchase != null;
}

public class ShopApiService
{
    private readonly HttpClient _http;

    public ShopApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ItemsResult> GetItemsAsync()
    {
        try
        {
            var items = await _http.GetFromJsonAsync<List<ItemsForPurchaseDTO>>("api/Items/GetItemsForPurchase") ?? new();
            return new ItemsResult(items, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            System.Diagnostics.Debug.WriteLine($"[ShopApiService] {ex.Message}");
            return new ItemsResult(new(), "Could not load the shop. Is AppForSEII.API running?");
        }
    }

    public async Task<PurchaseResult> CreatePurchaseAsync(PurchaseForCreateDTO purchase)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/Purchases/CreatePurchase", purchase);
            if (response.IsSuccessStatusCode)
                return new PurchaseResult(await response.Content.ReadFromJsonAsync<PurchaseDetailDTO>(), new());

            var body = await response.Content.ReadAsStringAsync();
            return new PurchaseResult(null, ParseErrors(body, (int)response.StatusCode));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            System.Diagnostics.Debug.WriteLine($"[ShopApiService] {ex.Message}");
            return new PurchaseResult(null, new() { "Could not reach the server. Is AppForSEII.API running?" });
        }
    }

    private static List<string> ParseErrors(string body, int statusCode)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("errors", out var errors))
            {
                return errors.EnumerateObject()
                    .SelectMany(e => e.Value.EnumerateArray().Select(v => v.GetString() ?? string.Empty))
                    .Where(m => m.Length > 0)
                    .ToList();
            }
        }
        catch (JsonException)
        {
        }

        return string.IsNullOrWhiteSpace(body)
            ? new() { $"Error {statusCode}" }
            : new() { body.Trim().Trim('"') };
    }
}
