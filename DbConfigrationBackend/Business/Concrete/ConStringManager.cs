using AutoMapper;
using Business.Abstract;
using Core.Contracts.Requests;
using Core.Contracts.Responses;
using Data.Entities;
using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using River.Core.Utilities.Securities.Encryption;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class ConStringManager : IConStringService
    {
        private readonly AppDbContext _db;
        private readonly IEncryptionService _enc;
        private readonly IMapper _mapper;

        public ConStringManager(AppDbContext db, IMapper mapper, IEncryptionService enc)
        {
            _db = db;
            _mapper = mapper;
            _enc = enc;
        }


        public async Task<CreateConStringResponseDto> CreateAsync(CreateConStringRequestDto r)
        {
            Validate(r);

            var plain = Build(r);
            var cipher = _enc.Encrypt(plain);

            var entity = new ConnectionString
            {
                Name = r.Name,
                EncryptedValue = cipher
            };

            _db.ConnectionStrings.Add(entity);
            await _db.SaveChangesAsync();

            return new CreateConStringResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                EncryptedValue = entity.EncryptedValue
            };
        }

        // yalnızca stringi üretir (plain tutulmuyor/saklanmıyor)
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
                // Alternatif: sb.Append("Integrated Security=SSPI;");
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

        private static void Validate(CreateConStringRequestDto r)
        {
            if (string.IsNullOrWhiteSpace(r.Name)) throw new ArgumentException("Name boş olamaz.");
            if (string.IsNullOrWhiteSpace(r.ServerName)) throw new ArgumentException("ServerName boş olamaz.");
            if (string.IsNullOrWhiteSpace(r.Catalog)) throw new ArgumentException("Catalog boş olamaz.");
            if (r.ConnectionTimeout < 0) throw new ArgumentException("ConnectionTimeout negatif olamaz.");
        }


        public async Task<List<CreateConStringResponseDto>> GetAllAsync()
        {
            //var list = await _db.ConnectionStrings.ToListAsync();
            //return _mapper.Map<List<CreateConStringResponseDto>>(list);

            var query = _db.ConnectionStrings.AsQueryable();

            if (query.Provider is IAsyncQueryProvider)
            {
                var listAsync  = await query.ToListAsync();
                return _mapper.Map<List<CreateConStringResponseDto>>(listAsync);
            }

            var list = query.ToList();
            return _mapper.Map<List<CreateConStringResponseDto>>(list);
        }

        public async Task<CreateConStringResponseDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.ConnectionStrings.FindAsync(id);
            if (entity == null) return null;
            return _mapper.Map<CreateConStringResponseDto>(entity);
        }

        public async Task<CreateConStringResponseDto> DeleteById(Guid id)
        {
            var entity = await _db.ConnectionStrings.FindAsync(id);
            if (entity == null) return null;
            _db.ConnectionStrings.Remove(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<CreateConStringResponseDto>(entity);
        }


    }
}
