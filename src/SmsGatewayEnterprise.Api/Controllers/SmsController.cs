using Microsoft.AspNetCore.Mvc;
using SmsGatewayEnterprise.Api.Models;
using SmsGatewayEnterprise.Api.Services;

namespace SmsGatewayEnterprise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SmsController : ControllerBase
{
    private readonly ISmsRepository _repository;

    public SmsController(ISmsRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] SmsInboundMessage message, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message.MessageId) || string.IsNullOrWhiteSpace(message.Sender) || string.IsNullOrWhiteSpace(message.Body))
        {
            return BadRequest("MessageId, sender, and body are required.");
        }

        message.Id = message.Id == Guid.Empty ? Guid.NewGuid() : message.Id;
        message.ReceivedAtUtc = message.ReceivedAtUtc == default ? DateTime.UtcNow : message.ReceivedAtUtc;

        await _repository.SaveAsync(message, cancellationToken);
        return Accepted(new { message = "SMS received and stored successfully.", id = message.Id });
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var messages = await _repository.GetRecentAsync(100, cancellationToken);
        return Ok(messages);
    }
}
