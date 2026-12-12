using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonelController : ControllerBase
    {
        private readonly IPersonelService _personelService;

        public PersonelController(IPersonelService personelService)
        {
            _personelService = personelService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var personeller = await _personelService.GetAllAsync();
            return Ok(personeller);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var personel = await _personelService.GetByIdAsync(id);

            if (personel == null)
            {
                return NotFound("Personel bulunamadi.");
            }

            return Ok(personel);
        }

        [HttpGet("sicil/{sicilNo}")]
        public async Task<IActionResult> GetBySicilNo(string sicilNo)
        {
            var personel = await _personelService.GetBySicilNoAsync(sicilNo);

            if (personel == null)
            {
                return NotFound("Personel bulunamadi.");
            }

            return Ok(personel);
        }

        [HttpPost]
        public async Task<IActionResult> Olustur([FromBody] PersonelOlusturDto dto, [FromQuery] int? islemYapanPersonelId = null)
        {
            var personel = await _personelService.PersonelOlusturAsync(dto, islemYapanPersonelId);
            return Ok(personel);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Sil(int id, [FromQuery] int islemYapanPersonelId)
        {
            await _personelService.PersonelSilAsync(id, islemYapanPersonelId);
            return Ok("Personel pasif duruma alındı.");
        }

        [HttpPut("{id:int}/aktif")]
        public async Task<IActionResult> AktifEt(int id, [FromQuery] int islemYapanPersonelId)
        {
            await _personelService.PersonelAktifEtAsync(id, islemYapanPersonelId);
            return Ok("Personel tekrar aktif edildi.");
        }

        [HttpDelete("{id:int}/kalici")]
        public async Task<IActionResult> KaliciSil(int id, [FromQuery] int islemYapanPersonelId)
        {
            await _personelService.PersonelKaliciSilAsync(id, islemYapanPersonelId);
            return Ok("Personel kalıcı olarak silindi.");
        }

        [HttpPost("giris")]
        public async Task<IActionResult> Giris([FromBody] PersonelGirisDto dto)
        {
            try
            {
                var personel = await _personelService.LoginAsync(dto);

                if (personel == null)
                {
                    return Unauthorized("Sicil numarasi veya sifre hatali.");
                }

                return Ok(personel);
            }
            catch (SqlException)
            {
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    "Veritabani baglantisi kurulamadigi icin giris yapilamadi.");
            }
        }

        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            try
            {
                var testPersonelDto = new PersonelOlusturDto
                {
                    TCKN = "12345678901",
                    SicilNo = "P001",
                    Ad = "Test",
                    Soyad = "Personel",
                    Telefon = "05001234567",
                    Eposta = "test@vakifbank.com",
                    UnvanId = 1,
                    Cinsiyet = "Erkek",
                    SubeId = 1,
                    Sifre = "123456"
                };

                var personel = await _personelService.PersonelOlusturAsync(testPersonelDto);
                return Ok(new { message = "Test verisi basariyla eklendi", personel });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Veri eklenirken hata olustu", error = ex.Message });
            }
        }
    }
}
