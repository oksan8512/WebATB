using AutoMapper;
using WebATB.Data.Entities;
using WebATB.Models.Product;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebATB.Mappers;

public class ProductMapper : Profile
{
    public ProductMapper()
    {
        CreateMap<ProductCreateModel, ProductEntity>();
    }
}