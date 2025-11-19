using MediatR;
using Microsoft.AspNetCore.Mvc;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.Queries;

namespace PermissionManagement.WebAPI.Controllers;

/// <summary>
/// Controller for managing permission types
/// </summary>
[ApiController]
[Route("api/permission-types")]
public class PermissionTypesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionTypesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new permission type
    /// </summary>
    /// <param name="command">Permission type data</param>
    /// <returns>Created permission type ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<int>> Create([FromBody] CreatePermissionTypeCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    /// <summary>
    /// Gets all permission types
    /// </summary>
    /// <returns>List of permission types</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAll()
    {
        var query = new GetPermissionTypesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Gets a permission type by ID
    /// </summary>
    /// <param name="id">Permission type ID</param>
    /// <returns>Permission type data</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetById(int id)
    {
        var query = new GetPermissionTypeByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
        
        return Ok(result);
    }

    /// <summary>
    /// Updates an existing permission type
    /// </summary>
    /// <param name="id">Permission type ID</param>
    /// <param name="command">Updated permission type data</param>
    /// <returns>No content</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdatePermissionTypeCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID in route does not match ID in body");

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Deletes a permission type
    /// </summary>
    /// <param name="id">Permission type ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var command = new DeletePermissionTypeCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
