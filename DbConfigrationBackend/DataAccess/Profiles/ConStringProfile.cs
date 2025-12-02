using AutoMapper;
using Core.Contracts.Requests;
using Core.Contracts.Responses;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Profiles
{
    public class ConStringProfile : Profile
    {
        public ConStringProfile() 
        {
            CreateMap<CreateConStringRequestDto, ConnectionString>();
            CreateMap<ConnectionString, CreateConStringResponseDto>();
        }







    }
}
