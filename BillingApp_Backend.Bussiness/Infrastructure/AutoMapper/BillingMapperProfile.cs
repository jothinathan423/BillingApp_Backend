using AutoMapper;
using BillingApp_Backend.Bussiness.Infrastructure.CommonServices;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using Microsoft.Extensions.Configuration;

namespace BillingApp_Backend.Bussiness.Infrastructure.AutoMapper
{
    public class BillingMapperProfile : Profile
    {
        public BillingMapperProfile(IConfiguration configuration)
        {

            CreateMap<AppUser, AppUserRespDto>().ForMember(dest => dest.ProfilePic,
                opt => opt.MapFrom(x => CommonServiceMethods.ConstructDocumentUrl(x.Document, configuration)));
            CreateMap<Organization, OrganizationRespDto>().ReverseMap();
            CreateMap<OrganizationReqDto, Organization>().ReverseMap();
            CreateMap<CategoryReqDto, Category>().ReverseMap();
            CreateMap<CategoryRespDto, Category>().ReverseMap();
            CreateMap<RoleRespDto, AppRole>().ReverseMap();
            CreateMap<Document, DocUploadReqDto>().ReverseMap();
            CreateMap<Document, DocumentRespDto>().ForMember(dest => dest.Url,
                opt => opt.MapFrom(x => CommonServiceMethods.ConstructDocumentUrl(x, configuration)));
            CreateMap<AppUser, UserReqDto>().ReverseMap();
            CreateMap<Category, CategoryReqDto>().ReverseMap();
            CreateMap<Category, CategoryRespDto>()
                .ForMember(dest => dest.CategoryImage,
                opt => opt.MapFrom(x => CommonServiceMethods.ConstructDocumentUrl(x.Document, configuration)));
            CreateMap<MenuItem, MenuItemReqDto>().ReverseMap();
            CreateMap<MenuItem, MenuItemRespDto>().ForMember(dest => dest.MenuImage,
                opt => opt.MapFrom(x => CommonServiceMethods.ConstructDocumentUrl(x.Document, configuration)))
                .ForMember(dest => dest.CategoryCode, opt => opt.MapFrom(x => x.Category.CategoryCode));
            CreateMap<Billing,BillingRespDto>();
            CreateMap<Order,OrderRespDto>()
                .ForMember(dest=>dest.MenuItemName,
                opt=>opt.MapFrom(x => x.MenuItem != null ? x.MenuItem.ItemName : null));
        }
    }
}
