using AutoMapper;
using DTOs;
using Entities;
using Service;

namespace EF.Mapping;

public sealed class Mapping : Profile
{
    public Mapping()
    {
        /*   CreateMap<User, UserDTO>()
               .ForCtorParam(
                   nameof(UserDTO.FullName),
                   options => options.MapFrom(user => $"{user.FirstName} {user.LastName}"));*/
        CreateMap<Category, CategoryDTOs>().ReverseMap();
       CreateMap<Product, ProductDTOs>().ReverseMap();
        CreateMap<Order, OrderDTOs>().ReverseMap();
    }
}