using AutoMapper;
using BackendApi.DTOs;
using BackendApi.Models;

namespace BackendApi.Helpers
{
    public class AuthMapper : Profile
    {
        public AuthMapper()
        {
            CreateMap<RegisterDTO, User>(); 
            CreateMap<LoginDTO, User>();
            CreateMap<User, RoleDTO>();
        }
    }
}
