namespace AppForSEII.MAUI.Services;

public static class ShopIcons
{
    // The API has no product images, so each sport gets a simple picture.
    public static string For(string sportName) => sportName switch
    {
        "Basketball" => "🏀",
        "Football" => "⚽",
        "Futsal" => "🥅",
        "Tennis" => "🎾",
        _ => "🏷️"
    };
}
