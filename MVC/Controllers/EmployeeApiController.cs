using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Features.Employees.Queries;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

[ApiController]
[Route("api/employee")]
public class EmployeeApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// POST /api/employee - Create new employee
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BasicResponce>> Create([FromBody] CreateEmployeeCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.Status == "Success")
            return Ok(result);
        return BadRequest(result);
    }

    /// <summary>
    /// GET /api/employee - Get all employees
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllEmployeesQuery());
        return Ok(result);
    }

    /// <summary>
    /// GET /api/employee/{id} - Get employee by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetEmployeeByIdQuery { Id = id });
        if (!result.IsSuccess)
            return NotFound(new { message = result.ErrorMessage });
        return Ok(result.Data);
    }

    /// <summary>
    /// PUT /api/employee/{id} - Update employee
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<BasicResponce>> Update(int id, [FromBody] UpdateEmployeeCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        if (result.Status == "Success")
            return Ok(result);
        return result.MessageText.Contains("not found") ? NotFound(result) : BadRequest(result);
    }

    /// <summary>
    /// DELETE /api/employee/{id} - Delete employee
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<BasicResponce>> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteEmployeeCommand(id));
        if (result.Status == "Success")
            return Ok(result);
        return result.MessageText.Contains("not found") ? NotFound(result) : BadRequest(result);
    }
}
