using System.Net;

namespace MAX.Bot.Exceptions;

public class MaxBotClientException : Exception
{
    private readonly bool _isAttachmentNotReady;

    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// Код ошибки API
    /// </summary>
    public string? ErrorCode { get; }

    public MaxBotClientException(
        string message,
        HttpStatusCode statusCode,
        bool isAttachmentNotReady = false,
        string? errorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        _isAttachmentNotReady = isAttachmentNotReady;
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Вложение ещё обрабатывается на стороне MAX и пока недоступно.
    /// </summary>
    public bool IsAttachmentNotReady =>
        _isAttachmentNotReady ||
        string.Equals(ErrorCode, "attachment.not.ready", StringComparison.OrdinalIgnoreCase) ||
        Message.IndexOf("attachment.not.ready", StringComparison.OrdinalIgnoreCase) >= 0 ||
        Message.IndexOf("not.processed", StringComparison.OrdinalIgnoreCase) >= 0;
}
