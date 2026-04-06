using Avenora.Api.Models;
using Avenora.Api.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Avenora.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToursController : ControllerBase
    {
        private readonly ITourService _tourService;

        public ToursController(ITourService tourService)
        {
            _tourService = tourService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTours()
        {
            var tours = await _tourService.GetAllTours();
            return Ok(tours);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTour(Tour tour)
        {
            var result = await _tourService.AddTour(tour);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTour(int id)
        {
            var result = await _tourService.DeleteTour(id);
            if (!result) return NotFound(new { message = "Tur tapılmadı." });

            return Ok(new { message = "Tur uğurla silindi." });
        }
    }
}