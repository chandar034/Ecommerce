using AutoMapper;
using Ecommerce.DTOs.UserDTOs;
using Ecommerce.Model;

namespace Ecommerce.Service
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<RegisterationRequestDTOs, User>();
            CreateMap<User, ReadUserDTO>();

        }
    }
}
