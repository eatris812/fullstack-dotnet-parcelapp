using AutoMapper;
using BackendApi.DTOs;
using BackendApi.Models;

public class ShipmentMapper : Profile
{
    public ShipmentMapper()
    {
        CreateMap<ShipmentCreateDTO, Shipment>();
        CreateMap<Shipment, ShipmentDTO>(); 
    }
}
