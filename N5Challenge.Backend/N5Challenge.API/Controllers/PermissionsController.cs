using MediatR;
using Microsoft.AspNetCore.Mvc;
using N5Challenge.Application.DTOs;
using N5Challenge.Application.Features.Permissions.Commands;
using N5Challenge.Application.Features.Permissions.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

namespace N5Challenge.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PermissionDto>>> GetPermissions(CancellationToken cancellationToken)
        {
            var query = new GetPermissionsQuery();
            var permissions = await _mediator.Send(query, cancellationToken);
            return Ok(permissions);
        }

        [HttpPost]
        public async Task<ActionResult<PermissionDto>> RequestPermission([FromBody] CreatePermissionDto createPermissionDto, CancellationToken cancellationToken)
        {
            var command = new RequestPermissionCommand(createPermissionDto);
            var permission = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetPermissions), new { id = permission.Id }, permission);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PermissionDto>> ModifyPermission(int id, [FromBody] UpdatePermissionDto updatePermissionDto, CancellationToken cancellationToken)
        {
            var command = new ModifyPermissionCommand(updatePermissionDto);
            var permission = await _mediator.Send(command, cancellationToken);    

            return Ok(permission);
        }
    }
}
