using AutoMapper;
using ClassLibrary1.DTOs;
using my_erp.DOMAIN.my_erp.DOMAIN.Entities;

namespace ClassLibrary1.Mapper;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ResUser, UserDto>();
        CreateMap<ResPartner, PartnerDto>();

        CreateMap<ProductsDto, ProductProduct>();
        CreateMap<ProductProduct, ProductsDto>();

        CreateMap<StockQuant, InventoriesDto>()
            .ForMember(dest => dest.Products, 
                opt => opt.MapFrom(src => src.Product));
        
        CreateMap<PurchaseDto, PurchaseOrder>();
        CreateMap<PurchaseOrder, PurchaseDto>();
        CreateMap<PurchaseDetailDto, PurchaseOrderLine>();
        CreateMap<PurchaseOrderLine, PurchaseDetailDto>();
        
        CreateMap<AddPurchaseDto, PurchaseOrder>();
        CreateMap<PurchaseOrder, AddPurchaseDto>();
        CreateMap<AddPurchaseDetailDto, PurchaseOrderLine>();
        CreateMap<PurchaseOrderLine, AddPurchaseDetailDto>();

    }
}