using AutoMapper;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Features.Auth.Queries;

namespace EduFlow.Infrastructure.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<ApplicationUser, UserDto>();
        }
    }
}