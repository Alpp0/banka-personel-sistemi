using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnvanController : ControllerBase
    {
        private readonly IUnvanService _unvanService;

        public UnvanController(IUnvanService unvanService)
        {
            _unvanService = unvanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var unvanlar = await _unvanService.GetAllAsync();
            return Ok(unvanlar);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var unvan = await _unvanService.GetByIdAsync(id);

            if (unvan == null)
            {
                return NotFound("Ünvan bulunamadı.");
            }

            return Ok(unvan);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur([FromBody] UnvanOlusturDto dto)
        {
            var unvan = await _unvanService.OlusturAsync(dto);
            return Ok(unvan);
        }
    }
}
