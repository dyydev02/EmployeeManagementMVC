using EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;
using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Features.Departments.Queries;
using EmployeeManagement.Domain.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("Department")]
    public class DepartmentController : Controller
    {
        private readonly IMediator _mediator;

        public DepartmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // No need to load data here - DataTables will load via AJAX
            return View();
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return PartialView("_CreateModal");
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDepartmentCommand command)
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
            var result = await _mediator.Send(new GetDepartmentByIdQuery(id));
            if (!result.IsSuccess) 
            {
                return Json(new { success = false, message = result.ErrorMessage });
            }

            var command = new UpdateDepartmentCommand 
            { 
                Id = result.Data.Id,
                DepartmentName = result.Data.DepartmentName 
            };

            return PartialView("_EditModal", command);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateDepartmentCommand command)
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
            var result = await _mediator.Send(new GetDepartmentByIdQuery(id));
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
            var result = await _mediator.Send(new DeleteDepartmentCommand(id));
            if (result.Status == "Success")
                return Json(new { success = true, message = result.MessageText });

            if (result.MessageText.Contains("not found"))
                return Json(new { success = false, message = result.MessageText });

            return Json(new { success = false, message = result.MessageText });
        }
    }
}
