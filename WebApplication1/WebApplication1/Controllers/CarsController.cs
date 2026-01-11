using Microsoft.AspNetCore.Mvc;
using WebApi.Services;
using WebApi.Models;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public CarsController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/cars
        [HttpGet]
        public IActionResult GetAllCars()
        {
            return Ok(_db.GetCars());
        }

        // GET: api/cars/5
        [HttpGet("{id}")]
        public IActionResult GetCar(int id)
        {
            var car = _db.GetCarById(id);
            if (car == null) return NotFound();

            return Ok(car);
        }

        // POST: api/cars
        [HttpPost]
        public IActionResult CreateCar([FromBody] Car car)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = _db.CreateCar(car);

            // вернём 201 Created и ссылку на GET по этому id
            return CreatedAtAction(nameof(GetCar), new { id = newId }, car);
        }

        // PUT: api/cars/5
        [HttpPut("{id}")]
        public IActionResult UpdateCar(int id, [FromBody] Car car)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // гарантируем, что обновляем именно тот id, что в URL
            car.Id = id;

            var updated = _db.UpdateCar(car);
            if (!updated) return NotFound(); // если записи с таким id нет

            return NoContent();
        }

        // DELETE: api/cars/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCar(int id)
        {
            var deleted = _db.DeleteCar(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
