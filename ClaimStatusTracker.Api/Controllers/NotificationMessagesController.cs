
using System.Text.Json;
using ClaimStatusTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClaimStatusTracker.Api.Controllers;

[ApiController]
[Route("messages")]
public class NotificationMessagesController : ControllerBase
{
    private readonly ILocalNotificationVendor _vendor;

    public NotificationMessagesController(
        ILocalNotificationVendor vendor)
    {
        _vendor = vendor;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(
        [FromBody] SendNotificationRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest(new
            {
                message = "Idempotency-Key header is required."
            });
        }

        if (request.Payload.ValueKind == JsonValueKind.Undefined ||
            request.Payload.ValueKind == JsonValueKind.Null)
        {
            return BadRequest(new
            {
                message = "Notification payload is required."
            });
        }

        var result = await _vendor.SendAsync(
            request.Recipient,
            request.Template,
            request.Payload.GetRawText(),
            idempotencyKey,
            cancellationToken);

        if (result.IsAccepted)
        {
            return Accepted(new
            {
                messageId = result.MessageId,
                duplicate = result.IsDuplicate
            });
        }

        if (result.StatusCode == 429 &&
            result.RetryAfterSeconds.HasValue)
        {
            Response.Headers.RetryAfter =
                result.RetryAfterSeconds.Value.ToString();
        }

        return StatusCode(result.StatusCode, new
        {
            message = result.Error
        });
    }
}

public class SendNotificationRequest
{
    public string Recipient { get; set; } = string.Empty;

    public string Template { get; set; } = string.Empty;

    public JsonElement Payload { get; set; }
}
