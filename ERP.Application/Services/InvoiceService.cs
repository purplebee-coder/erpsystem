using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InvoiceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<SalesInvoiceDto>> CreateInvoiceAsync(SalesInvoiceDto invoiceDto)
        {
            try
            {
                // Validate customer exists
                var customerRepo = _unitOfWork.Repository<Customer>();
                var customer = await customerRepo.GetByIdAsync(invoiceDto.CustomerId);
                if (customer == null)
                {
                    return Result<SalesInvoiceDto>.Failure("Customer not found.");
                }

                var productRepo = _unitOfWork.Repository<Product>();
                var stockRepo = _unitOfWork.Repository<StockLedger>();

                // Check and validate stock levels for each item
                foreach (var detail in invoiceDto.Details)
                {
                    var product = await productRepo.GetByIdAsync(detail.ProductId);
                    if (product == null)
                    {
                        return Result<SalesInvoiceDto>.Failure($"Product ID {detail.ProductId} not found.");
                    }

                    // Stock calculation
                    var inwardStock = await stockRepo.GetQueryable()
                        .Where(x => x.ProductId == detail.ProductId)
                        .SumAsync(x => x.Quantity);
                    var currentStock = product.OpeningStock + inwardStock;

                    if (currentStock < detail.Quantity)
                    {
                        return Result<SalesInvoiceDto>.Failure($"Insufficient stock for {product.Name}. Available: {currentStock}, Requested: {detail.Quantity}");
                    }
                }

                // Map and save invoice
                var invoice = _mapper.Map<SalesInvoice>(invoiceDto);
                invoice.InvoiceNumber = "INV-" + DateTime.UtcNow.Ticks.ToString().Substring(10);
                invoice.InvoiceDate = DateTime.UtcNow;

                var invoiceRepo = _unitOfWork.Repository<SalesInvoice>();
                await invoiceRepo.AddAsync(invoice);
                await _unitOfWork.SaveChangesAsync(); // Save to get the Invoice ID

                // Adjust stock ledger and accumulate totals
                foreach (var detail in invoice.Details)
                {
                    var stockLedger = new StockLedger
                    {
                        ProductId = detail.ProductId,
                        WarehouseId = 1, // Default warehouse
                        Quantity = -detail.Quantity, // Outward stock is negative
                        TransactionType = "Sales",
                        TransactionHeaderId = invoice.Id,
                        TransactionDate = DateTime.UtcNow,
                        ReferenceNumber = invoice.InvoiceNumber
                    };
                    await stockRepo.AddAsync(stockLedger);
                }

                // Customer outstanding update
                customer.Outstanding += invoice.NetAmount;
                customerRepo.Update(customer);

                // Double Entry Accounting Posting
                var ledgerRepo = _unitOfWork.Repository<Ledger>();
                var voucherRepo = _unitOfWork.Repository<Voucher>();

                // Get ledgers or set default names
                var customerLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == customer.CustomerName);
                if (customerLedger == null)
                {
                    // Create dynamic customer ledger
                    customerLedger = new Ledger
                    {
                        Name = customer.CustomerName,
                        AccountGroupId = 6, // Customers group (Assets subgroup)
                        OpeningBalance = customer.OpeningBalance,
                        OpeningBalanceType = "Dr",
                        CurrentBalance = customer.OpeningBalance
                    };
                    await ledgerRepo.AddAsync(customerLedger);
                    await _unitOfWork.SaveChangesAsync();
                }

                // Update ledger balance
                customerLedger.CurrentBalance += invoice.NetAmount;
                ledgerRepo.Update(customerLedger);

                var salesLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == "Product Sales A/c");
                if (salesLedger != null)
                {
                    salesLedger.CurrentBalance += invoice.TotalAmount;
                    ledgerRepo.Update(salesLedger);
                }

                // Generate voucher
                var voucher = new Voucher
                {
                    VoucherNumber = "JV-INV-" + invoice.InvoiceNumber.Substring(4),
                    VoucherDate = DateTime.UtcNow,
                    VoucherType = "Journal",
                    ReferenceNumber = invoice.InvoiceNumber,
                    Narration = $"Sales invoice billing to {customer.CustomerName}"
                };

                // Debit Customer
                voucher.Details.Add(new VoucherDetail
                {
                    LedgerId = customerLedger.Id,
                    DebitAmount = invoice.NetAmount,
                    CreditAmount = 0
                });

                // Credit Sales
                if (salesLedger != null)
                {
                    voucher.Details.Add(new VoucherDetail
                    {
                        LedgerId = salesLedger.Id,
                        DebitAmount = 0,
                        CreditAmount = invoice.TotalAmount
                    });
                }

                await voucherRepo.AddAsync(voucher);
                await _unitOfWork.SaveChangesAsync();

                // Return back mapped DTO
                var resultDto = _mapper.Map<SalesInvoiceDto>(invoice);
                return Result<SalesInvoiceDto>.Success(resultDto, "Invoice created successfully.");
            }
            catch (Exception ex)
            {
                return Result<SalesInvoiceDto>.Failure(ex.Message);
            }
        }

        public async Task<Result<PurchaseEntryDto>> CreatePurchaseEntryAsync(PurchaseEntryDto purchaseDto)
        {
            try
            {
                var vendorRepo = _unitOfWork.Repository<Vendor>();
                var vendor = await vendorRepo.GetByIdAsync(purchaseDto.VendorId);
                if (vendor == null)
                {
                    return Result<PurchaseEntryDto>.Failure("Vendor not found.");
                }

                var productRepo = _unitOfWork.Repository<Product>();
                var stockRepo = _unitOfWork.Repository<StockLedger>();

                var purchase = _mapper.Map<PurchaseEntry>(purchaseDto);
                purchase.PurchaseDate = DateTime.UtcNow;

                var purchaseRepo = _unitOfWork.Repository<PurchaseEntry>();
                await purchaseRepo.AddAsync(purchase);
                await _unitOfWork.SaveChangesAsync();

                // Inward stock ledger update
                foreach (var detail in purchase.Details)
                {
                    var stockLedger = new StockLedger
                    {
                        ProductId = detail.ProductId,
                        WarehouseId = 1,
                        Quantity = detail.Quantity, // Inward is positive
                        TransactionType = "Purchase",
                        TransactionHeaderId = purchase.Id,
                        TransactionDate = DateTime.UtcNow,
                        ReferenceNumber = purchase.SupplierInvoiceNumber
                    };
                    await stockRepo.AddAsync(stockLedger);
                }

                // Update Vendor Ledger and double entries
                var ledgerRepo = _unitOfWork.Repository<Ledger>();
                var voucherRepo = _unitOfWork.Repository<Voucher>();

                var vendorLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == vendor.VendorName);
                if (vendorLedger == null)
                {
                    vendorLedger = new Ledger
                    {
                        Name = vendor.VendorName,
                        AccountGroupId = 7, // Vendors Group
                        OpeningBalance = vendor.OpeningBalance,
                        OpeningBalanceType = "Cr",
                        CurrentBalance = vendor.OpeningBalance
                    };
                    await ledgerRepo.AddAsync(vendorLedger);
                    await _unitOfWork.SaveChangesAsync();
                }

                vendorLedger.CurrentBalance += purchase.NetAmount;
                ledgerRepo.Update(vendorLedger);

                var purchaseLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == "Product Purchases A/c");
                if (purchaseLedger != null)
                {
                    purchaseLedger.CurrentBalance += purchase.TotalAmount;
                    ledgerRepo.Update(purchaseLedger);
                }

                var voucher = new Voucher
                {
                    VoucherNumber = "JV-PUR-" + purchase.Id,
                    VoucherDate = DateTime.UtcNow,
                    VoucherType = "Journal",
                    ReferenceNumber = purchase.SupplierInvoiceNumber,
                    Narration = $"Goods purchase entry from {vendor.VendorName}"
                };

                // Debit Purchases
                if (purchaseLedger != null)
                {
                    voucher.Details.Add(new VoucherDetail
                    {
                        LedgerId = purchaseLedger.Id,
                        DebitAmount = purchase.TotalAmount,
                        CreditAmount = 0
                    });
                }

                // Credit Vendor
                voucher.Details.Add(new VoucherDetail
                {
                    LedgerId = vendorLedger.Id,
                    DebitAmount = 0,
                    CreditAmount = purchase.NetAmount
                });

                await voucherRepo.AddAsync(voucher);
                await _unitOfWork.SaveChangesAsync();

                var resultDto = _mapper.Map<PurchaseEntryDto>(purchase);
                return Result<PurchaseEntryDto>.Success(resultDto, "Purchase entry recorded successfully.");
            }
            catch (Exception ex)
            {
                return Result<PurchaseEntryDto>.Failure(ex.Message);
            }
        }

        public async Task<Result<DashboardDto>> GetDashboardMetricsAsync()
        {
            try
            {
                var today = DateTime.UtcNow.Date;

                var invoiceRepo = _unitOfWork.Repository<SalesInvoice>();
                var purchaseRepo = _unitOfWork.Repository<PurchaseEntry>();
                var collectionRepo = _unitOfWork.Repository<CollectionEntry>();
                var voucherRepo = _unitOfWork.Repository<Voucher>();

                var customerRepo = _unitOfWork.Repository<Customer>();
                var vendorRepo = _unitOfWork.Repository<Vendor>();
                var productRepo = _unitOfWork.Repository<Product>();
                var employeeRepo = _unitOfWork.Repository<Employee>();

                // Today metrics
                var sales = await invoiceRepo.GetQueryable()
                    .Where(x => x.InvoiceDate >= today)
                    .SumAsync(x => (decimal?)x.NetAmount) ?? 0m;

                var purchase = await purchaseRepo.GetQueryable()
                    .Where(x => x.PurchaseDate >= today)
                    .SumAsync(x => (decimal?)x.NetAmount) ?? 0m;

                var collection = await collectionRepo.GetQueryable()
                    .Where(x => x.CollectionDate >= today)
                    .SumAsync(x => (decimal?)x.Amount) ?? 0m;

                // Simple expense calculation from voucher entries (Expenses groups ledger debits)
                var expense = await voucherRepo.GetQueryable()
                    .Where(x => x.VoucherDate >= today && x.VoucherType == "Payment")
                    .SelectMany(x => x.Details)
                    .Where(x => x.Ledger.AccountGroup.Nature == "Expense")
                    .SumAsync(x => (decimal?)x.DebitAmount) ?? 0m;

                // Standard master counts
                var totalCustomers = await customerRepo.GetQueryable().CountAsync();
                var totalVendors = await vendorRepo.GetQueryable().CountAsync();
                var totalProducts = await productRepo.GetQueryable().CountAsync();
                var totalEmployees = await employeeRepo.GetQueryable().CountAsync();

                // Construct Dashboard response
                var dashboard = new DashboardDto
                {
                    TodaySales = sales,
                    TodayPurchase = purchase,
                    TodayCollection = collection,
                    TodayExpense = expense,
                    TotalCustomers = totalCustomers,
                    TotalVendors = totalVendors,
                    TotalProducts = totalProducts,
                    TotalEmployees = totalEmployees,
                    PendingOrders = 3, // Dummy seed
                    PendingPayments = 2, // Dummy seed
                };

                // Monthly chart mockups based on seeded dates
                var months = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
                var currentMonth = DateTime.UtcNow.Month;

                for (int i = 5; i >= 0; i--)
                {
                    var targetMonth = DateTime.UtcNow.AddMonths(-i);
                    var monthName = targetMonth.ToString("MMM");

                    var mSales = await invoiceRepo.GetQueryable()
                        .Where(x => x.InvoiceDate.Month == targetMonth.Month && x.InvoiceDate.Year == targetMonth.Year)
                        .SumAsync(x => (decimal?)x.NetAmount) ?? 0m;

                    var mPur = await purchaseRepo.GetQueryable()
                        .Where(x => x.PurchaseDate.Month == targetMonth.Month && x.PurchaseDate.Year == targetMonth.Year)
                        .SumAsync(x => (decimal?)x.NetAmount) ?? 0m;

                    dashboard.MonthlySalesData.Add(new MonthlyChartDto { Month = monthName, Amount = mSales });
                    dashboard.MonthlyPurchaseData.Add(new MonthlyChartDto { Month = monthName, Amount = mPur });
                }

                // Seed top selling product list
                var topProducts = await invoiceRepo.GetQueryable()
                    .SelectMany(x => x.Details)
                    .GroupBy(x => x.Product.Name)
                    .Select(g => new TopSellingProductDto
                    {
                        ProductName = g.Key,
                        Quantity = g.Sum(x => x.Quantity),
                        Revenue = g.Sum(x => x.Total)
                    })
                    .OrderByDescending(x => x.Quantity)
                    .Take(5)
                    .ToListAsync();

                dashboard.TopSellingProducts = topProducts;

                return Result<DashboardDto>.Success(dashboard);
            }
            catch (Exception ex)
            {
                return Result<DashboardDto>.Failure(ex.Message);
            }
        }
    }
}
