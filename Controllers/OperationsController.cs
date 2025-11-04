using Microsoft.AspNetCore.Mvc;
using MingCompany.Application;
using MingCompany.Domain;
using System;

/**
 * @summary Controller exposing operations endpoints: POST, GET and DELETE.
 * @author Jose Manuel Pariona Lucas (U202119257)
 */
namespace MingCompany.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperationsController : ControllerBase
    {
        private readonly OperationService _service;

        public OperationsController(OperationService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create([FromBody] OperationDto dto)
        {
            try
            {
                var created = _service.CreateOperation(dto);
                return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _service.GetAll();
            return Ok(list);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _service.DeleteOperation(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
