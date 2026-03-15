using AutoMapper;
using BackendApi.Models;
using BackendApi.DTOs;

namespace BackendApi.Mappers
{
    public class LockerMapper : Profile
    {
        public LockerMapper()
        {
            CreateMap<Locker, LockerDTO>();
            CreateMap<LockerDTO, Locker>();
            CreateMap<LockerCreateDTO, Locker>();
        }
    }
}
