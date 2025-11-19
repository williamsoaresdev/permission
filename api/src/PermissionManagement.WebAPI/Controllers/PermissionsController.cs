using MediatR;
using Microsoft.AspNetCore.Mvc;
using PermissionManagement.Application.Commands;
using PermissionManagement.Application.Queries;

namespace PermissionManagement.WebAPI.Controllers;

/// <summary>
/// Controller para gerenciamento de permissões de funcionários
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Solicita uma nova permissão
    /// </summary>
    /// <param name="command">Dados da permissão a ser criada</param>
    /// <returns>ID da permissão criada</returns>
    /// <response code="201">Permissão criada com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    [HttpPost("request")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestPermission([FromBody] RequestPermissionCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetPermissionById), new { id = result }, new { id = result });
    }

    /// <summary>
    /// Modifica uma permissão existente
    /// </summary>
    /// <param name="command">Dados da permissão a ser modificada</param>
    /// <returns>Confirmação da modificação</returns>
    /// <response code="200">Permissão modificada com sucesso</response>
    /// <response code="404">Permissão não encontrada</response>
    /// <response code="400">Dados inválidos</response>
    [HttpPut("modify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ModifyPermission([FromBody] ModifyPermissionCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (!result)
            return NotFound(new { message = "Permission not found" });
        
        return Ok(new { message = "Permission modified successfully" });
    }

    /// <summary>
    /// Obtém todas as permissões
    /// </summary>
    /// <returns>Lista de permissões</returns>
    /// <response code="200">Lista de permissões retornada com sucesso</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPermissions()
    {
        var result = await _mediator.Send(new GetPermissionsQuery());
        return Ok(result);
    }

    /// <summary>
    /// Obtém uma permissão específica por ID
    /// </summary>
    /// <param name="id">ID da permissão</param>
    /// <returns>Dados da permissão</returns>
    /// <response code="200">Permissão encontrada</response>
    /// <response code="404">Permissão não encontrada</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPermissionById(int id)
    {
        var result = await _mediator.Send(new GetPermissionByIdQuery(id));
        
        if (result == null)
            return NotFound(new { message = "Permission not found" });
        
        return Ok(result);
    }

    /// <summary>
    /// Deleta uma permissão
    /// </summary>
    /// <param name="id">ID da permissão a ser deletada</param>
    /// <returns>Confirmação da exclusão</returns>
    /// <response code="204">Permissão deletada com sucesso</response>
    /// <response code="404">Permissão não encontrada</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePermission(int id)
    {
        await _mediator.Send(new DeletePermissionCommand(id));
        return NoContent();
    }
}
