using AutoMapper;
using CrudUowTest.Api.Dtos;

namespace CrudUowTest.Api.Entities.Mapper
{
    public class AutoMapper : Profile
    {
        public AutoMapper()
        {
            CreateMap<User, UserDto>().ReverseMap();
        }
    }
}
