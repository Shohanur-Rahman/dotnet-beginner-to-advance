using AutoMapper;
using JobFinder.Entities.Administration.DTOs.Request;
using JobFinder.Entities.Administration.DTOs.Response;
using JobFinder.Entities.Administration.Models;

namespace JobFinder.Business.Configuration
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<RegisterViewModel, DbUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email.Split('@')[0]))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)));

            CreateMap<DbUser, RegisterResponse>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name));
        }
    }
}
