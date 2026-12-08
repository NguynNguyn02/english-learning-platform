using Microsoft.AspNetCore.Mvc;
using EnglishLearning.Api.ViewModels.Topics;
using EnglishLearning.Application.Commands.Topics;
using EnglishLearning.Application.Queries.Topics;
using EnglishLearning.Core.Context;
using EnglishLearning.Core.Mediator;

namespace EnglishLearning.Api.Controllers;

/// <summary>
/// Controller mẫu cho module Topic: Controller -> Command/Query (MediatR) -> Repository -> DbContext.
/// </summary>
public class TopicController : BaseController
{
    public TopicController(
        IMediatorHandler mediator,
        IContextUser context,
        ILogger<TopicController> logger) : base(mediator, context, logger)
    {
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new TopicQueryAll());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new TopicByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] TopicCreateRequest request)
    {
        var command = new CreateTopicCommand(request.Name, request.Description, request.DisplayOrder);
        var result = await _mediator.SendCommandWithResult(command);
        if (!result.IsValid)
            return BadRequest(result);

        return Ok(await _mediator.Send(new TopicByIdQuery(result.Data.Id)));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] TopicUpdateRequest request)
    {
        var command = new UpdateTopicCommand(request.Id, request.Name, request.Description, request.DisplayOrder);
        var result = await _mediator.SendCommandResult(command);
        return result.IsValid ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.SendCommandResult(new DeleteTopicCommand(id));
        return result.IsValid ? Ok(result) : BadRequest(result);
    }
}
