using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusteriController : ControllerBase
    {
        private readonly IMusteriService _musteriService;

        public MusteriController(IMusteriService musteriService)
        {
            _musteriService = musteriService;
        }

        [HttpGet("cinsiyetler")]
        public IActionResult GetCinsiyetler()
        {
            return Ok(new[]
            {
                new { value = 1, label = "Kadın" },
                new { value = 2, label = "Erkek" }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var musteriler = await _musteriService.GetAllAsync();
            return Ok(musteriler);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var musteri = await _musteriService.GetByIdAsync(id);

            if (musteri == null)
                return NotFound("Müşteri bulunamadı.");

            return Ok(musteri);
        }

        [HttpGet("{id:int}/detay")]
        public async Task<IActionResult> GetDetay(int id)
        {
            var musteri = await _musteriService.GetDetayAsync(id);
            return musteri == null ? NotFound("Müşteri bulunamadı.") : Ok(musteri);
        }

        [HttpGet("tckn/{tckn}")]
        public async Task<IActionResult> GetByTckn(string tckn)
        {
            var musteri = await _musteriService.GetByTcknAsync(tckn);

            if (musteri == null)
                return NotFound("Müşteri bulunamadı.");

            return Ok(musteri);
        }

        [HttpGet("vkn/{vkn}")]
        public async Task<IActionResult> GetByVkn(string vkn)
        {
            var musteri = await _musteriService.GetByVknAsync(vkn);

            if (musteri == null)
                return NotFound("Müşteri bulunamadı.");

            return Ok(musteri);
        }

        [HttpGet("musteri-no/{musteriNo}")]
        public async Task<IActionResult> GetByMusteriNo(string musteriNo)
        {
            var musteri =
                await _musteriService.GetByMusteriNoAsync(musteriNo);

            if (musteri == null)
                return NotFound("Müşteri bulunamadı.");

            return Ok(musteri);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur(
            [FromBody] MusteriOlusturDto dto,
            [FromQuery] int personelId)
        {
            try
            {
                var musteri =
                    await _musteriService.MusteriOlusturAsync(dto, personelId);

                return Ok(musteri);
            }
            catch (ApiException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Guncelle(
            int id,
            [FromBody] MusteriGuncelleDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _musteriService.MusteriGuncelleAsync(id, dto, personelId);

            if (!sonuc)
                return NotFound("Müşteri bulunamadı.");

            return Ok("Müşteri güncellendi.");
        }

        [HttpPatch("{id:int}/durum")]
        public async Task<IActionResult> DurumDegistir(
            int id,
            [FromBody] MusteriDurumDto dto)
        {
            var sonuc =
                await _musteriService.MusteriDurumDegistirAsync(id, dto);

            if (!sonuc)
                return NotFound("Müşteri bulunamadı.");

            return Ok("Müşteri durumu güncellendi.");
        }
    }
}
