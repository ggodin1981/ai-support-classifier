using DotnetApi.Models;
using DotnetApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotnetApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SupportController : ControllerBase
{
    private readonly AiClassifierClient _aiClient;
    private readonly TicketRoutingService _routingService;

    public SupportController(AiClassifierClient aiClient, TicketRoutingService routingService)
    {
        _aiClient = aiClient;
        _routingService = routingService;
    }

    [HttpPost("classify")]
    public async Task<ActionResult<SupportClassificationResult>> Classify(
        [FromBody] ClassifySupportRequest request,
        CancellationToken cancellationToken)
    {
        var prediction = await _aiClient.PredictAsync(request.Text, cancellationToken);

        var result = new SupportClassificationResult
        {
            Message = request.Text,
            Category = prediction.Category,
            Confidence = prediction.Confidence,
            AssignedTeam = _routingService.GetAssignedTeam(prediction.Category),
            CreatedAtUtc = DateTime.UtcNow
        };

        return Ok(result);
    }
}
