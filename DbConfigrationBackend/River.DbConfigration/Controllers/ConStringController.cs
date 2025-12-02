using AutoMapper;
using Business.Abstract;
using Business.Abstract;
using Business.Concrete;
using Core.Contracts.Requests;
using Core.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using River.Core.Utilities.Securities.Encryption;
using System.Text;


namespace River.DbConfigration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ConStringController : ControllerBase
    {
       private readonly IConStringService _conStringService;
        private readonly IEncryptionService _enc;   //kaldırılacak test için eklendi

        private readonly IMapper _mapper;

        public ConStringController(IConStringService conStringService, IMapper mapper, IEncryptionService enc)
        {
            _conStringService = conStringService;
            _mapper = mapper;
            _enc = enc;          //kaldırılacak test için eklendi

        }

        [HttpPost]
        [Route("CreateConString")]
        public async Task <ActionResult<CreateConStringResponseDto>> CreateAsync([FromBody] CreateConStringRequestDto dto) 
        {
            if (dto == null || !ModelState.IsValid) return BadRequest(ModelState);

            try 
            {
                var result = await _conStringService.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpGet]
        [Route("GetAllConStrings")]
        public async Task<ActionResult<List<CreateConStringResponseDto>>> GetAllAsync() 
        {
            try 
            {
                var result = await _conStringService.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetConStringById/{id}")]
        public async Task<ActionResult<CreateConStringResponseDto>> GetByIdAsync(Guid id) 
        {
            var result = await _conStringService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Route("PreviewConString")]          //kaldırılacak test için eklendi

        public ActionResult<CreateConStringResponseDto> PreviewConstring(
            [FromBody] CreateConStringRequestDto dto)
        {
            if (dto == null || !ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                Validate(dto);
                var plain = Build(dto);

                var cipher = _enc.Encrypt(plain);

                return Ok(new CreateConStringResponseDto
                {
                    Id = Guid.Empty,
                    Name = dto.Name,
                    EncryptedValue = cipher
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        //kaldırılacak test için eklendi
        private static void Validate(CreateConStringRequestDto r)
        {
            if (string.IsNullOrWhiteSpace(r.Name))
                throw new ArgumentException("Name boş olamaz.");
            if (string.IsNullOrWhiteSpace(r.ServerName))
                throw new ArgumentException("ServerName boş olamaz.");
            if (string.IsNullOrWhiteSpace(r.Catalog))
                throw new ArgumentException("Catalog boş olamaz.");
            if (r.ConnectionTimeout < 0)
                throw new ArgumentException("ConnectionTimeout negatif olamaz.");
        }

        // --- Manager'daki Build fonksiyonunun birebir kopyası ---
        private static string Build(CreateConStringRequestDto cs)
        {
            var sb = new StringBuilder();
            sb.Append($"Server={cs.ServerName};");
            sb.Append($"Database={cs.Catalog};");
            sb.Append($"Connection Timeout={cs.ConnectionTimeout};");
            sb.Append($"MultipleActiveResultSets={(cs.MultipleActiveResultSets ? "True" : "False")};");

            if (cs.TrustedConnection)
            {
                sb.Append("Trusted_Connection=True;");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(cs.IdPart) || string.IsNullOrWhiteSpace(cs.Password))
                    throw new ArgumentException("TrustedConnection=false iken IdPart ve Password zorunlu.");

                sb.Append("Trusted_Connection=False;");
                sb.Append($"User Id={cs.IdPart};");
                sb.Append($"Password={cs.Password};");
            }

            return sb.ToString();
        }

    }
}
