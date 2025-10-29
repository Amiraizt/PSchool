using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PSchool.Application.ViewModels.Parent;
using PSchool.Services.IServices;

namespace PSchool.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentController : ControllerBase
    {
        private readonly IParentService _service;

        public ParentController(IParentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.Get());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateParentViewModel model)
        {
            return Ok(await _service.Create(model));
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateParentViewModel model)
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
        [HttpGet("Lookup")]
        public async Task<IActionResult> Lookup()
        {
            return Ok(await _service.Lookup());
        }

    }
}
