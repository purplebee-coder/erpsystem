using System;

namespace ERP.Shared.DTOs
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? GSTNumber { get; set; }
        public string? PAN { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? LogoPath { get; set; }
        public DateTime FinancialYearStart { get; set; }
        public DateTime FinancialYearEnd { get; set; }
    }

    public class BranchDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
    }

    public class CustomerDto
    {
        public int Id { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string? CompanyName { get; set; }
        public string? GST { get; set; }
        public string? PAN { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? BillingAddress { get; set; }
        public string? ShippingAddress { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal Outstanding { get; set; }
        public decimal OpeningBalance { get; set; }
        public string? CustomerType { get; set; }
    }

    public class VendorDto
    {
        public int Id { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string? GST { get; set; }
        public string? PAN { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public decimal OpeningBalance { get; set; }
        public string? PaymentTerms { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public string? Barcode { get; set; }
        public string Name { get; set; }
        public int ProductSubCategoryId { get; set; }
        public string? ProductSubCategoryName { get; set; }
        public int ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public int BrandId { get; set; }
        public string? BrandName { get; set; }
        public string? HSN { get; set; }
        public int TaxId { get; set; }
        public string? TaxName { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal MRP { get; set; }
        public decimal OpeningStock { get; set; }
        public decimal ReorderLevel { get; set; }
        public int UnitId { get; set; }
        public string? UnitCode { get; set; }
        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        public string? ProductImagePath { get; set; }
    }

    public class SimpleMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class LeadDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Source { get; set; }
        public string Status { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
    }
}
