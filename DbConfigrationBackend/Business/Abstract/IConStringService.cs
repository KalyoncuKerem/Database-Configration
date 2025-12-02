using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Contracts.Requests;
using Core.Contracts.Responses;


namespace Business.Abstract
{
    public interface IConStringService
    {
        Task <CreateConStringResponseDto> CreateAsync(CreateConStringRequestDto r);
        Task<List<CreateConStringResponseDto>> GetAllAsync();
        Task<CreateConStringResponseDto> GetByIdAsync(Guid id);
        Task<CreateConStringResponseDto> DeleteById(Guid id);
    }
}
