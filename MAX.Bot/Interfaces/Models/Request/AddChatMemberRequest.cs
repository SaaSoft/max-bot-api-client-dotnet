using System.Text.Json.Serialization;

namespace MAX.Bot.Interfaces.Models.Request;

/// <summary>
/// Модель запроса на добавление пользователя в чат
/// </summary>
public record AddChatMemberRequest
{
    /// <summary>
    /// ID чата
    /// </summary>
    [JsonPropertyName("chatId")]
    public long ChatId { get; set; }

    /// <summary>
    /// Массив ID пользователей для добавления в чат
    /// </summary>
    [JsonPropertyName("user_ids")]
    required public long[] UserIds { get; set; }

    public void Validate()
    {
        if (UserIds is null || UserIds.Length == 0)
            throw new ArgumentException("Список user_ids не должен быть пустым.", nameof(UserIds));

        if (UserIds.Length > 100)
            throw new ArgumentException("В одном запросе можно передать максимум 100 идентификаторов.", nameof(UserIds));
    }
}
