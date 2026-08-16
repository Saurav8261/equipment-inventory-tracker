using Microsoft.AspNetCore.Mvc;
using EquipmentTracker.Models;
using EquipmentTracker.Services;

namespace EquipmentTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // -> api/equipment
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentService _equipmentService;

        // Service is injected by the DI container (registered in Program.cs)
        public EquipmentController(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        // GET api/equipment
        [HttpGet]
        public ActionResult<List<Equipment>> GetAll()
        {
            return Ok(_equipmentService.GetAll());
        }

        // GET api/equipment/5
        [HttpGet("{id}")]
        public ActionResult<Equipment> GetById(int id)
        {
            var item = _equipmentService.GetById(id);
            if (item is null) return NotFound();
            return Ok(item);
        }

        // POST api/equipment
        [HttpPost]
        public ActionResult<Equipment> Add([FromBody] Equipment equipment)
        {
            var created = _equipmentService.Add(equipment);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT api/equipment/5
        [HttpPut("{id}")]
        public ActionResult<Equipment> Update(int id, [FromBody] Equipment equipment)
        {
            var updated = _equipmentService.Update(id, equipment);
            if (updated is null) return NotFound();
            return Ok(updated);
        }

        // DELETE api/equipment/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _equipmentService.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
