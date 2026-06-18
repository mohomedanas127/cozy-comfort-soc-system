using AutoMapper;
using CozyComfort.ManufacturerApi.DTO;
using CozyComfort.ManufacturerApi.Model;

namespace CozyComfort.ManufacturerApi.Profiles
{
    public class BlanketProfile : Profile
    {
        public BlanketProfile()
        {
            CreateMap<BlanketModel, BlanketReadDTO>();
            CreateMap<BlanketWriteDTO, BlanketModel>();
        }
    }
}
