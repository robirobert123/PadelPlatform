using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PadelPlatform.DTOs;
using PadelPlatform.Services;
using System.Security.Claims;

namespace PadelChain.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezervareController : ControllerBase
    {
        private readonly ReservationService _rezervareService;

        public RezervareController(ReservationService rezervareService)
        {
            _rezervareService = rezervareService;
        }

        // Utilizator autentificat face o rezervare
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateRezervare(ReservationCreateDTO dto)
        {
            var userId = int.Parse(User.FindFirst(
                ClaimTypes.NameIdentifier)!.Value);

            var rezultat = await _rezervareService.CreateReservation(userId, dto);
            if (rezultat == null)
                return BadRequest(new { mesaj = "Court is not available." });

            return Ok(rezultat);
        }

        // Utilizator vede rezervarile lui
        [HttpGet("my-reservations")]
        [Authorize]
        public async Task<IActionResult> GetRezervariMele()
        {
            var userId = int.Parse(User.FindFirst(
                ClaimTypes.NameIdentifier)!.Value);

            var rezervari = await _rezervareService.GetReservationUser(userId);
            return Ok(rezervari);
        }

        // Admin vede toate rezervarile
        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetToate()
        {
            var rezervari = await _rezervareService.GetAllReservations();
            return Ok(rezervari);
        }

        // Admin aproba sau respinge
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizeazaStatus(
            int id, [FromBody] string status)
        {
            if (status != "approved" && status != "declined")
                return BadRequest(new { mesaj = "Invalid status." });

            var rezultat = await _rezervareService
                .UpdateReservationStatus(id, status);

            if (rezultat == null)
                return NotFound(new { mesaj = "Reservation was not found." });

            return Ok(rezultat);
        }
    }
}