using AutoMapper;
using BackendApi.Models;
using BackendApi.DTOs;

namespace BackendApi.Mappers
{
    public class BoxMapper : Profile
    {
        public BoxMapper()
        {

            CreateMap<BoxCreateDTO, Box>();
            CreateMap<Box, BoxDTO>();
            CreateMap<BoxDTO, Box>();


    }
}
}
