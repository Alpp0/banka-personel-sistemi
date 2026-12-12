using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubeController : ControllerBase
    {
        private readonly ISubeService _subeService;

        public SubeController(ISubeService subeService)
        {
            _subeService = subeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subeler = await _subeService.GetAllAsync();
            return Ok(subeler);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sube = await _subeService.GetByIdAsync(id);

            if (sube == null)
            {
                return NotFound("Şube bulunamadı.");
            }

            return Ok(sube);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur([FromBody] SubeOlusturDto dto, [FromQuery] int? islemYapanPersonelId = null)
        {
            try
            {
                var sube = await _subeService.SubeOlusturAsync(dto, islemYapanPersonelId);
                return Ok(sube);
            }
            catch (Exception ex)
            {
                return MapKnownError(ex.Message);
            }
        }

        [HttpPut("{id:int}/pasif")]
        public async Task<IActionResult> PasifEt(int id, [FromQuery] int islemYapanPersonelId)
        {
            try
            {
                await _subeService.SubePasifEtAsync(id, islemYapanPersonelId);
                return Ok("Şube pasif duruma alındı.");
            }
            catch (Exception ex)
            {
                return MapKnownError(ex.Message);
            }
        }

        [HttpPut("{id:int}/aktif")]
        public async Task<IActionResult> AktifEt(int id, [FromQuery] int islemYapanPersonelId)
        {
            try
            {
                await _subeService.SubeAktifEtAsync(id, islemYapanPersonelId);
                return Ok("Şube tekrar aktif edildi.");
            }
            catch (Exception ex)
            {
                return MapKnownError(ex.Message);
            }
        }

        [HttpDelete("{id:int}/kalici")]
        public async Task<IActionResult> KaliciSil(int id, [FromQuery] int islemYapanPersonelId)
        {
            try
            {
                await _subeService.SubeKaliciSilAsync(id, islemYapanPersonelId);
                return Ok("Şube kalıcı olarak silindi.");
            }
            catch (Exception ex)
            {
                return MapKnownError(ex.Message);
            }
        }

        private IActionResult MapKnownError(string message)
        {
            if (message.Contains("bulunamadı", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(message);
            }

            if (message.Contains("yetki", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("yetkili personel", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, message);
            }

            if (message.Contains("aktif müşteri", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("aktif personel", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("bağlı müşteri", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("bağlı personel", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("önce pasif", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(message);
            }

            return BadRequest(message);
        }
    }
}
