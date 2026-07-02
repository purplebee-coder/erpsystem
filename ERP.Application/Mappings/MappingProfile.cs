using AutoMapper;
using ERP.Domain.Entities;
using ERP.Shared.DTOs;

namespace ERP.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Company, CompanyDto>().ReverseMap();
            CreateMap<Branch, BranchDto>().ReverseMap();
            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<Vendor, VendorDto>().ReverseMap();
            CreateMap<Lead, LeadDto>().ReverseMap();

            CreateMap<Product, ProductDto>()
                .ForMember(d => d.ProductCategoryId, opt => opt.MapFrom(s => s.ProductSubCategory != null ? s.ProductSubCategory.ProductCategoryId : 0))
                .ForMember(d => d.ProductCategoryName, opt => opt.MapFrom(s => s.ProductSubCategory != null && s.ProductSubCategory.ProductCategory != null ? s.ProductSubCategory.ProductCategory.Name : ""))
                .ForMember(d => d.ProductSubCategoryName, opt => opt.MapFrom(s => s.ProductSubCategory != null ? s.ProductSubCategory.Name : ""))
                .ForMember(d => d.BrandName, opt => opt.MapFrom(s => s.Brand != null ? s.Brand.Name : ""))
                .ForMember(d => d.UnitCode, opt => opt.MapFrom(s => s.Unit != null ? s.Unit.Code : ""))
                .ForMember(d => d.TaxName, opt => opt.MapFrom(s => s.Tax != null ? s.Tax.Name : ""))
                .ForMember(d => d.TaxPercentage, opt => opt.MapFrom(s => s.Tax != null ? s.Tax.Percentage : 0m))
                .ForMember(d => d.WarehouseName, opt => opt.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : ""));

            CreateMap<ProductDto, Product>()
                .ForMember(d => d.ProductSubCategory, opt => opt.Ignore())
                .ForMember(d => d.Brand, opt => opt.Ignore())
                .ForMember(d => d.Unit, opt => opt.Ignore())
                .ForMember(d => d.Tax, opt => opt.Ignore())
                .ForMember(d => d.Warehouse, opt => opt.Ignore());

            CreateMap<SalesInvoice, SalesInvoiceDto>()
                .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.Customer != null ? s.Customer.CustomerName : ""));

            CreateMap<SalesInvoiceDto, SalesInvoice>()
                .ForMember(d => d.Customer, opt => opt.Ignore());
            
            CreateMap<SalesInvoiceDetail, SalesInvoiceDetailDto>()
                .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product != null ? s.Product.Name : ""))
                .ForMember(d => d.SKU, opt => opt.MapFrom(s => s.Product != null ? s.Product.SKU : ""));

            CreateMap<SalesInvoiceDetailDto, SalesInvoiceDetail>()
                .ForMember(d => d.Product, opt => opt.Ignore());

            CreateMap<PurchaseEntry, PurchaseEntryDto>()
                .ForMember(d => d.VendorName, opt => opt.MapFrom(s => s.Vendor != null ? s.Vendor.VendorName : ""));

            CreateMap<PurchaseEntryDto, PurchaseEntry>()
                .ForMember(d => d.Vendor, opt => opt.Ignore());
            
            CreateMap<PurchaseEntryDetail, PurchaseEntryDetailDto>()
                .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product != null ? s.Product.Name : ""))
                .ForMember(d => d.SKU, opt => opt.MapFrom(s => s.Product != null ? s.Product.SKU : ""));

            CreateMap<PurchaseEntryDetailDto, PurchaseEntryDetail>()
                .ForMember(d => d.Product, opt => opt.Ignore());

            CreateMap<Voucher, VoucherDto>().ReverseMap();
            
            CreateMap<VoucherDetail, VoucherDetailDto>()
                .ForMember(d => d.LedgerName, opt => opt.MapFrom(s => s.Ledger != null ? s.Ledger.Name : ""));

            CreateMap<VoucherDetailDto, VoucherDetail>()
                .ForMember(d => d.Ledger, opt => opt.Ignore());
        }
    }
}
