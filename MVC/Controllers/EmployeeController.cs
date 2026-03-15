using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Features.Employees.Queries;
using EmployeeManagement.Application.Features.Departments.Queries;
using EmployeeManagement.Domain.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("Employee")]
    public class EmployeeController : Controller
    {
        private readonly IMediator _mediator;

        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var result = await _mediator.Send(new GetAllEmployeesQuery());
            return View(result);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            var departments = await _mediator.Send(new GetAllDepartmentsQuery());
            ViewBag.Departments = departments;
            return PartialView("_CreateModal");
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeCommand command)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _mediator.Send(command);
                    if (result.Status == "Success")
                        return Json(new { success = true, message = result.MessageText });

                    ModelState.AddModelError("", result.MessageText);
                }
                catch (ValidationException ex)
                {
                    foreach (var error in ex.Errors)
                    {
                        ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    }
                }
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage).ToList();
            return Json(new { success = false, errors });
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _mediator.Send(new GetEmployeeByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return Json(new { success = false, message = result.ErrorMessage });
            }

            var departments = await _mediator.Send(new GetAllDepartmentsQuery());
            ViewBag.Departments = departments;

            var command = new UpdateEmployeeCommand
            {
                Id = result.Data.Id,
                EmployeeName = result.Data.EmployeeName,
                DayOfBirth = result.Data.DayOfBirth,
                DepartmentId = result.Data.DepartmentId,
                Status = result.Data.Status
            };

            return PartialView("_EditModal", command);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateEmployeeCommand command)
        {
            if (id != command.Id)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _mediator.Send(command);
                    if (result.Status == "Success")
                        return Json(new { success = true, message = result.MessageText });

                    if (result.MessageText.Contains("not found"))
                        return Json(new { success = false, message = result.MessageText });

                    ModelState.AddModelError("", result.MessageText);
                }
                catch (ValidationException ex)
                {
                    foreach (var error in ex.Errors)
                    {
                        ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    }
                }
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage).ToList();
            return Json(new { success = false, errors });
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new GetEmployeeByIdQuery { Id = id });
            if (!result.IsSuccess)
            {
                return Json(new { success = false, message = result.ErrorMessage });
            }

            return PartialView("_DeleteModal", result.Data);
        }

        [HttpPost("Delete/{id}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _mediator.Send(new DeleteEmployeeCommand(id));
            if (result.Status == "Success")
                return Json(new { success = true, message = result.MessageText });

            if (result.MessageText.Contains("not found"))
                return Json(new { success = false, message = result.MessageText });

            return Json(new { success = false, message = result.MessageText });
        }
    }
}
