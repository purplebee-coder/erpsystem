using System;
using System.Collections.Generic;

namespace ERP.Shared.DTOs
{
    public class SalesInvoiceDto
    {
        public int Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? InvoiceType { get; set; }
        public string? PaymentMode { get; set; }
        public decimal CashReceived { get; set; }
        public decimal ChangeReturned { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string? Remarks { get; set; }
        public List<SalesInvoiceDetailDto> Details { get; set; } = new List<SalesInvoiceDetailDto>();
    }

    public class SalesInvoiceDetailDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? SKU { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
    }

    public class PurchaseEntryDto
    {
        public int Id { get; set; }
        public string? SupplierInvoiceNumber { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int VendorId { get; set; }
        public string? VendorName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string? Remarks { get; set; }
        public List<PurchaseEntryDetailDto> Details { get; set; } = new List<PurchaseEntryDetailDto>();
    }

    public class PurchaseEntryDetailDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? SKU { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal TaxPercentage { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
    }

    public class VoucherDto
    {
        public int Id { get; set; }
        public string? VoucherNumber { get; set; }
        public DateTime VoucherDate { get; set; }
        public string? VoucherType { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Narration { get; set; }
        public List<VoucherDetailDto> Details { get; set; } = new List<VoucherDetailDto>();
    }

    public class VoucherDetailDto
    {
        public int Id { get; set; }
        public int LedgerId { get; set; }
        public string? LedgerName { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
    }

    public class DashboardDto
    {
        public decimal TodaySales { get; set; }
        public decimal TodayPurchase { get; set; }
        public decimal TodayCollection { get; set; }
        public decimal TodayExpense { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalVendors { get; set; }
        public int TotalProducts { get; set; }
        public int TotalEmployees { get; set; }
        public int PendingOrders { get; set; }
        public int PendingPayments { get; set; }
        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new List<TopSellingProductDto>();
        public List<MonthlyChartDto> MonthlySalesData { get; set; } = new List<MonthlyChartDto>();
        public List<MonthlyChartDto> MonthlyPurchaseData { get; set; } = new List<MonthlyChartDto>();
    }

    public class TopSellingProductDto
    {
        public string? ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class MonthlyChartDto
    {
        public string? Month { get; set; }
        public decimal Amount { get; set; }
    }

    public class TrialBalanceDto
    {
        public int LedgerId { get; set; }
        public string? LedgerName { get; set; }
        public string? AccountGroupName { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public string? BalanceType { get; set; } // "Dr" or "Cr"
    }
}
