using AutoMapper;
using lab13_kalinichenkoIKM_724a.Dtos;
using lab13_kalinichenkoIKM_724a.Models;

namespace lab13_kalinichenkoIKM_724a.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Review, ReviewDto>();

        CreateMap<ReviewDto, Review>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}