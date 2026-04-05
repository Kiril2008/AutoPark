using Microsoft.AspNetCore.Mvc;
using AutoPark.Models;
using AutoPark.Services;

namespace AutoPark.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            var created = _service.CreateUser(user);
            return CreatedAtAction(nameof(GetUser), new { id = created.Id }, created);
        }

        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _service.GetUser(id);
            if (user == null) return NotFound();

            return Ok(user);
        }

        [HttpPost("{userId}/cars")]
        public IActionResult AddCar(int userId, Car car)
        {
            var created = _service.AddCar(userId, car);
            if (created == null) return NotFound();

            return Created("", created);
        }

        [HttpGet("{userId}/cars")]
        public IActionResult GetCars(int userId)
        {
            var cars = _service.GetUserCars(userId);
            if (cars == null) return NotFound();

            return Ok(cars);
        }

        [HttpDelete("cars/{carId}")]
        public IActionResult DeleteCar(int carId)
        {
            var result = _service.DeleteCar(carId);
            if (!result) return NotFound();

            return NoContent();
        }

        [HttpDelete("{userId}")]
        public IActionResult DeleteUser(int userId)
        {
            var result = _service.DeleteUser(userId);
            if (!result) return NotFound();

            return NoContent();
        }
    }
}