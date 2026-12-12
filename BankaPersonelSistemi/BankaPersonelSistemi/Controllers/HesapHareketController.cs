using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HesapHareketController : ControllerBase
    {
        private readonly IHesapHareketService _hesapHareketService;

        public HesapHareketController(
            IHesapHareketService hesapHareketService)
        {
            _hesapHareketService = hesapHareketService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hareketler =
                await _hesapHareketService.GetAllAsync();

            return Ok(hareketler);
        }

        [HttpGet("hesap/{hesapId:int}")]
        public async Task<IActionResult> GetByHesapId(
            int hesapId)
        {
            var hareketler =
                await _hesapHareketService
                    .GetByHesapIdAsync(hesapId);

            return Ok(hareketler);
        }

        [HttpPost("para-yatir")]
        public async Task<IActionResult> ParaYatir(
            [FromBody] ParaYatirDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _hesapHareketService
                    .ParaYatirAsync(dto, personelId);

            if (!sonuc)
                return NotFound("Hesap bulunamadı.");

            return Ok("Para yatırma işlemi başarılı.");
        }

        [HttpPost("para-cek")]
        public async Task<IActionResult> ParaCek(
            [FromBody] ParaCekDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _hesapHareketService
                    .ParaCekAsync(dto, personelId);

            if (!sonuc)
                return NotFound("Hesap bulunamadı.");

            return Ok("Para çekme işlemi başarılı.");
        }

        [HttpPost("virman")]
        public async Task<IActionResult> Virman(
            [FromBody] VirmanDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _hesapHareketService
                    .VirmanAsync(dto, personelId);

            if (!sonuc)
                return NotFound(
                    "Kaynak veya hedef hesap bulunamadı.");

            return Ok("Virman işlemi başarılı.");
        }
    }
}
