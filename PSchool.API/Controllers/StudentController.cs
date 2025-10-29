using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PSchool.Application.IServices;
using PSchool.Application.ViewModels.Parent;
using PSchool.Services.IServices;

namespace PSchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.Get());
        }
        [HttpGet("GetStudentByParentId")]
        public async Task<IActionResult> GetStudentByParentId(int parentId)
        {
            return Ok(await _service.GetStudensByParentId(parentId));
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentViewModel model)
        {
            return Ok(await _service.Create(model));
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateStudentViewModel model)
        {
            return Ok(await _service.Update(model));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _service.Delete(id));
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }
    }
}
