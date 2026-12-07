using System.Text.Json.Serialization;

namespace MAX.Bot.Interfaces.Models.Response;

/// <summary>
/// Ответ на добавление участников в чат
/// </summary>
public record AddChatMembersResponse : BaseResponse
{
    /// <summary>
    /// ID пользователей, которых не удалось добавить
    /// </summary>
    [JsonPropertyName("failed_user_ids")]
    public long[]? FailedUserIds { get; set; }

    /// <summary>
    /// Подробности по причинам отказа в добавлении
    /// </summary>
    [JsonPropertyName("failed_user_details")]
    public FailedUserDetails[]? FailedUserDetails { get; set; }
}
