using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;
using EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;
using EmployeeManagement.Application.Features.Departments.Queries;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers;

[ApiController]
[Route("api/department")]
public class DepartmentApiController : ControllerBase
{
    private readonly IMediator _mediator;

    public DepartmentApiController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// POST /api/department - Create new department
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BasicResponce>> Create([FromBody] CreateDepartmentCommand command)
    {
        var result = await _mediator.Send(command);
        if (result.Status == "Success")
            return Ok(result);
        return BadRequest(result);
    }

    /// <summary>
    /// GET /api/department - Get all departments (for DataTables)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllDepartmentsQuery());
        // Return departments list directly for DataTables
        return Ok(result);
    }

    /// <summary>
    /// GET /api/department/list - Alternative endpoint name
    /// </summary>
    [HttpGet("list")]
    public async Task<ActionResult<List<DepartmentDto>>> GetDepartments()
    {
        var result = await _mediator.Send(new GetAllDepartmentsQuery());
        return Ok(result);
    }

    /// <summary>
    /// GET /api/department/{id} - Get department by id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetDepartmentByIdQuery(id));
        if (!result.IsSuccess)
            return NotFound(new { message = result.ErrorMessage });
        return Ok(result.Data);
    }

    /// <summary>
    /// PUT /api/department/{id} - Update department
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<BasicResponce>> Update(int id, [FromBody] UpdateDepartmentCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        if (result.Status == "Success")
            return Ok(result);
        return result.MessageText.Contains("not found") ? NotFound(result) : BadRequest(result);
    }

    /// <summary>
    /// DELETE /api/department/{id} - Delete department
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<BasicResponce>> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteDepartmentCommand(id));
        if (result.Status == "Success")
            return Ok(result);
        return result.MessageText.Contains("not found") ? NotFound(result) : BadRequest(result);
    }
}
