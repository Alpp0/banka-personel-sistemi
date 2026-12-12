using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DovizIslemController : ControllerBase
    {
        private readonly IDovizIslemService _dovizIslemService;

        public DovizIslemController(
            IDovizIslemService dovizIslemService)
        {
            _dovizIslemService = dovizIslemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var islemler =
                await _dovizIslemService.GetAllAsync();

            return Ok(islemler);
        }

        [HttpGet("kurlar")]
        public IActionResult GetKurlar() => Ok(_dovizIslemService.GetKurlar());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var islem =
                await _dovizIslemService.GetByIdAsync(id);

            if (islem == null)
                return NotFound("Döviz işlemi bulunamadı.");

            return Ok(islem);
        }

        [HttpGet("musteri/{musteriId:int}")]
        public async Task<IActionResult> GetByMusteriId(
            int musteriId)
        {
            var islemler =
                await _dovizIslemService
                    .GetByMusteriIdAsync(musteriId);

            return Ok(islemler);
        }

        [HttpGet("hesap/{hesapId:int}")]
        public async Task<IActionResult> GetByHesapId(
            int hesapId)
        {
            var islemler =
                await _dovizIslemService
                    .GetByHesapIdAsync(hesapId);

            return Ok(islemler);
        }

        [HttpPost("al")]
        public async Task<IActionResult> DovizAl(
            [FromBody] DovizIslemDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _dovizIslemService
                    .DovizAlAsync(dto, personelId);

            if (!sonuc)
                return BadRequest(
                    "Döviz alım işlemi gerçekleştirilemedi.");

            return Ok("Döviz alım işlemi başarılı.");
        }

        [HttpPost("sat")]
        public async Task<IActionResult> DovizSat(
            [FromBody] DovizIslemDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _dovizIslemService
                    .DovizSatAsync(dto, personelId);

            if (!sonuc)
                return BadRequest(
                    "Döviz satım işlemi gerçekleştirilemedi.");

            return Ok("Döviz satım işlemi başarılı.");
        }
    }
}
