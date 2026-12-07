using System.Text.Json.Serialization;

namespace MAX.Bot.Interfaces.Models.Response;

/// <summary>
/// Подробности о пользователях, которых не удалось добавить в чат
/// </summary>
public record FailedUserDetails
{
    /// <summary>
    /// Код ошибки добавления
    /// </summary>
    [JsonPropertyName("error_code")]
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// ID пользователей, которых не удалось добавить по этой причине
    /// </summary>
    [JsonPropertyName("user_ids")]
    public long[] UserIds { get; set; } = Array.Empty<long>();
}
