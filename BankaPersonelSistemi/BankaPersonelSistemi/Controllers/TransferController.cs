using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankaPersonelSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransferController(
            ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transferler =
                await _transferService.GetAllAsync();

            return Ok(transferler);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transfer =
                await _transferService.GetByIdAsync(id);

            if (transfer == null)
                return NotFound("Transfer bulunamadı.");

            return Ok(transfer);
        }

        [HttpGet("hesap/{hesapId:int}")]
        public async Task<IActionResult> GetByHesapId(
            int hesapId)
        {
            var transferler =
                await _transferService
                    .GetByHesapIdAsync(hesapId);

            return Ok(transferler);
        }
        [HttpPost]
        public async Task<IActionResult>TransferYap(
            [FromBody] TransferDto dto,
            [FromQuery] int personelId)
        {
            var sonuc =
                await _transferService
                    .TransferYapAsync(dto, personelId);

            if (!sonuc)
                return NotFound(
                    "Gönderen veya alıcı hesap bulunamadı.");

            return Ok("Transfer işlemi başarılı.");
        }
    }
}

