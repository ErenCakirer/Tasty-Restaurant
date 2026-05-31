using ApiWeb.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly ApiContext _context;

        public StatisticsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet("ProductCount")]
        public IActionResult ProductCount()
        {
            var value = _context.Products.Count();
            return Ok(value);
        }
        [HttpGet("ReservationsCount")]
        public IActionResult ReservationsCount()
        {
            var value = _context.Reservations.Count();
            return Ok(value);
        }
        [HttpGet("ChefCount")]
        public IActionResult ChefCount()
        {
            var value = _context.Chefs.Count();
            return Ok(value);
        }
        [HttpGet("GuessCount")]
        public IActionResult GuessCount()
        {
            var value = _context.Reservations.Sum(x => x.CountofPeople);
            return Ok(value);
        }
    }
}
