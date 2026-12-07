using System.Text.Json.Serialization;

namespace MAX.Bot.Interfaces.Models.Response;

/// <summary>
/// Стандартный ответ от АПИ
/// </summary>
public record BaseResponse
{
    /// <summary>
    /// true, если запрос был успешным, false в противном случае
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Код ошибки
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>
    /// Объяснительное сообщение, если результат не был успешным
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
