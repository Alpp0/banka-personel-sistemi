using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HesapController : ControllerBase
    {
        private readonly IHesapService _hesapService;

        public HesapController(IHesapService hesapService)
        {
            _hesapService = hesapService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hesaplar = await _hesapService.GetAllAsync();

            return Ok(hesaplar);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hesap = await _hesapService.GetByIdAsync(id);

            if (hesap == null)
                return NotFound("Hesap bulunamadı.");

            return Ok(hesap);
        }

        [HttpGet("hesap-no/{hesapNo}")]
        public async Task<IActionResult> GetByHesapNo(string hesapNo)
        {
            var hesap =
                await _hesapService.GetByHesapNoAsync(hesapNo);

            if (hesap == null)
                return NotFound("Hesap bulunamadı.");

            return Ok(hesap);
        }

        [HttpGet("iban/{iban}")]
        public async Task<IActionResult> GetByIban(string iban)
        {
            var hesap =
                await _hesapService.GetByIbanAsync(iban);

            if (hesap == null)
                return NotFound("Hesap bulunamadı.");

            return Ok(hesap);
        }

        [HttpGet("musteri/{musteriId:int}")]
        public async Task<IActionResult> GetByMusteriId(
            int musteriId)
        {
            var hesaplar =
                await _hesapService.GetByMusteriIdAsync(musteriId);

            return Ok(hesaplar);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur(
            [FromBody] HesapOlusturDto dto,
            [FromQuery] int personelId)
        {
            var hesap =
                await _hesapService.HesapOlusturAsync(
                    dto,
                    personelId);

            return Ok(hesap);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Guncelle(
            int id,
            [FromBody] HesapGuncelleDto dto)
        {
            var sonuc =
                await _hesapService.HesapGuncelleAsync(id, dto);

            if (!sonuc)
                return NotFound("Hesap bulunamadı.");

            return Ok("Hesap güncellendi.");
        }

        [HttpPatch("{id:int}/durum")]
        public async Task<IActionResult> DurumDegistir(
            int id,
            [FromBody] HesapDurumDto dto)
        {
            bool sonuc;
            try { sonuc = await _hesapService.HesapDurumDegistirAsync(id, dto); }
            catch (Exception ex) { return BadRequest(ex.Message); }

            if (!sonuc)
                return NotFound("Hesap bulunamadı.");

            return Ok("Hesap durumu güncellendi.");
        }

        [HttpPatch("{id:int}/pasife-al")]
        public async Task<IActionResult> PasifeAl(int id)
        {
            bool sonuc;
            try { sonuc = await _hesapService.HesapPasifeAlAsync(id); }
            catch (Exception ex) { return BadRequest(ex.Message); }

            if (!sonuc)
                return NotFound("Hesap bulunamadı.");

            return Ok("Hesap pasife alındı.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _hesapService.HesapSilAsync(id);

            return sonuc switch
            {
                HesapSilmeSonucu.Basarili => NoContent(),
                HesapSilmeSonucu.Bulunamadi => NotFound("Hesap bulunamadı."),
                HesapSilmeSonucu.BakiyeVar => Conflict("Bakiyesi sıfır olmayan hesap silinemez."),
                HesapSilmeSonucu.IslemGecmisiVar => Conflict("İşlem geçmişi bulunan hesap silinemez."),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
