using AutoMapper;
using PharmacyManagement.Models;
using PharmacyManagement.DTO;
namespace PharmacyManagement.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<LoginDTO, User>();
            CreateMap<RegisterDTO, User>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Role, opt => opt.Ignore());

        }
        
    }
}