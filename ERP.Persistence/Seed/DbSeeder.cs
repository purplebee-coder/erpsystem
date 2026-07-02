using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using ERP.Domain.Entities;
using ERP.Persistence.Context;
using ERP.Persistence.Identity;

namespace ERP.Persistence.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ERPDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Seed Roles
            var roles = new[] { "Super Admin", "Admin", "Manager", "Accountant", "Store Manager", "Sales Executive", "Purchase Executive", "Cashier", "Employee" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Admin User
            var adminEmail = "admin@erp.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@erp.com",
                    Email = adminEmail,
                    FullName = "Super Administrator",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Super Admin");
                }
            }

            // 3. Seed Country, State, City
            if (!context.Countries.Any())
            {
                var country = new Country { Name = "India" };
                await context.Countries.AddAsync(country);
                await context.SaveChangesAsync();

                var states = new List<State>
                {
                    new State { CountryId = country.Id, Name = "Maharashtra", Code = "MH" },
                    new State { CountryId = country.Id, Name = "Delhi", Code = "DL" },
                    new State { CountryId = country.Id, Name = "Karnataka", Code = "KA" }
                };
                await context.States.AddRangeAsync(states);
                await context.SaveChangesAsync();

                var cities = new List<City>
                {
                    new City { StateId = states[0].Id, Name = "Mumbai" },
                    new City { StateId = states[0].Id, Name = "Pune" },
                    new City { StateId = states[1].Id, Name = "New Delhi" },
                    new City { StateId = states[2].Id, Name = "Bengaluru" }
                };
                await context.Cities.AddRangeAsync(cities);
                await context.SaveChangesAsync();
            }

            // 4. Seed Taxes
            if (!context.TaxMasters.Any())
            {
                var taxes = new List<TaxMaster>
                {
                    new TaxMaster { Name = "GST 18%", Percentage = 18.00m },
                    new TaxMaster { Name = "GST 12%", Percentage = 12.00m },
                    new TaxMaster { Name = "GST 5%", Percentage = 5.00m },
                    new TaxMaster { Name = "Exempt", Percentage = 0.00m }
                };
                await context.TaxMasters.AddRangeAsync(taxes);
                await context.SaveChangesAsync();
            }

            // 5. Seed Units
            if (!context.Units.Any())
            {
                var units = new List<Unit>
                {
                    new Unit { Name = "Pieces", Code = "PCS" },
                    new Unit { Name = "Kilograms", Code = "KG" },
                    new Unit { Name = "Boxes", Code = "BOX" }
                };
                await context.Units.AddRangeAsync(units);
                await context.SaveChangesAsync();
            }

            // 6. Seed Company and Branch
            if (!context.Companies.Any())
            {
                var company = new Company
                {
                    Name = "Enterprise ERP Corp",
                    GSTNumber = "27AAAAA1111A1Z1",
                    PAN = "AAAAA1111A",
                    Address = "101, Tech Park, Sector 5",
                    Phone = "+91 9999999999",
                    Email = "info@erpcrop.com",
                    LogoPath = "/images/logo.png",
                    FinancialYearStart = new DateTime(DateTime.UtcNow.Year, 4, 1),
                    FinancialYearEnd = new DateTime(DateTime.UtcNow.Year + 1, 3, 31)
                };
                await context.Companies.AddAsync(company);
                await context.SaveChangesAsync();

                var branch = new Branch
                {
                    CompanyId = company.Id,
                    BranchCode = "MUM01",
                    BranchName = "Mumbai Head Office",
                    Address = "101, Tech Park, Mumbai",
                    City = "Mumbai",
                    State = "Maharashtra",
                    Country = "India"
                };
                await context.Branches.AddAsync(branch);
                await context.SaveChangesAsync();

                // Seed Warehouse
                var warehouse = new Warehouse
                {
                    BranchId = branch.Id,
                    Name = "Main Central Warehouse",
                    Address = "Warehouse Complex, Mumbai"
                };
                await context.Warehouses.AddAsync(warehouse);
                await context.SaveChangesAsync();

                // 7. Seed Sample Products
                if (!context.Products.Any())
                {
                    var cat = new ProductCategory { Name = "Electronics" };
                    await context.ProductCategories.AddAsync(cat);
                    await context.SaveChangesAsync();

                    var subCat = new ProductSubCategory { ProductCategoryId = cat.Id, Name = "Computers" };
                    await context.ProductSubCategories.AddAsync(subCat);
                    await context.SaveChangesAsync();

                    var brand = new Brand { Name = "Dell" };
                    await context.Brands.AddAsync(brand);
                    await context.SaveChangesAsync();

                    var defaultUnit = context.Units.First();
                    var defaultTax = context.TaxMasters.First();

                    var products = new List<Product>
                    {
                        new Product
                        {
                            SKU = "DELL-LAT-5420",
                            Barcode = "123456789012",
                            Name = "Dell Latitude 5420",
                            ProductSubCategoryId = subCat.Id,
                            BrandId = brand.Id,
                            HSN = "8471",
                            TaxId = defaultTax.Id,
                            PurchasePrice = 50000.00m,
                            SellingPrice = 65000.00m,
                            MRP = 70000.00m,
                            OpeningStock = 10,
                            ReorderLevel = 2,
                            MinimumStock = 1,
                            MaximumStock = 50,
                            UnitId = defaultUnit.Id,
                            WarehouseId = warehouse.Id,
                            ProductImagePath = "/images/products/dell_5420.png"
                        },
                        new Product
                        {
                            SKU = "DELL-MS-116",
                            Barcode = "987654321098",
                            Name = "Dell Optical Mouse MS116",
                            ProductSubCategoryId = subCat.Id,
                            BrandId = brand.Id,
                            HSN = "8471",
                            TaxId = defaultTax.Id,
                            PurchasePrice = 300.00m,
                            SellingPrice = 500.00m,
                            MRP = 600.00m,
                            OpeningStock = 100,
                            ReorderLevel = 10,
                            MinimumStock = 5,
                            MaximumStock = 500,
                            UnitId = defaultUnit.Id,
                            WarehouseId = warehouse.Id,
                            ProductImagePath = "/images/products/dell_ms116.png"
                        }
                    };
                    await context.Products.AddRangeAsync(products);
                    await context.SaveChangesAsync();
                }
            }

            // 8. Seed Chart of Accounts
            if (!context.AccountGroups.Any())
            {
                var assetsGroup = new AccountGroup { Name = "Assets", Nature = "Asset" };
                var liabilitiesGroup = new AccountGroup { Name = "Liabilities", Nature = "Liability" };
                var equityGroup = new AccountGroup { Name = "Equity", Nature = "Equity" };
                var revenueGroup = new AccountGroup { Name = "Revenue", Nature = "Revenue" };
                var expensesGroup = new AccountGroup { Name = "Expenses", Nature = "Expense" };

                await context.AccountGroups.AddRangeAsync(new[] { assetsGroup, liabilitiesGroup, equityGroup, revenueGroup, expensesGroup });
                await context.SaveChangesAsync();

                var bankGroup = new AccountGroup { Name = "Bank Accounts", Nature = "Asset", ParentGroupId = assetsGroup.Id };
                var cashGroup = new AccountGroup { Name = "Cash Accounts", Nature = "Asset", ParentGroupId = assetsGroup.Id };
                var debtorsGroup = new AccountGroup { Name = "Sundry Debtors", Nature = "Asset", ParentGroupId = assetsGroup.Id };
                var creditorsGroup = new AccountGroup { Name = "Sundry Creditors", Nature = "Liability", ParentGroupId = liabilitiesGroup.Id };
                var salesGroup = new AccountGroup { Name = "Sales", Nature = "Revenue", ParentGroupId = revenueGroup.Id };
                var purchaseGroup = new AccountGroup { Name = "Purchases", Nature = "Expense", ParentGroupId = expensesGroup.Id };

                await context.AccountGroups.AddRangeAsync(new[] { bankGroup, cashGroup, debtorsGroup, creditorsGroup, salesGroup, purchaseGroup });
                await context.SaveChangesAsync();

                var cashLedger = new Ledger { Name = "Cash Account", AccountGroupId = cashGroup.Id, OpeningBalance = 0, OpeningBalanceType = "Dr" };
                var bankLedger = new Ledger { Name = "HDFC Bank A/c", AccountGroupId = bankGroup.Id, OpeningBalance = 0, OpeningBalanceType = "Dr" };
                var salesLedger = new Ledger { Name = "Product Sales A/c", AccountGroupId = salesGroup.Id, OpeningBalance = 0, OpeningBalanceType = "Cr" };
                var purchaseLedger = new Ledger { Name = "Product Purchases A/c", AccountGroupId = purchaseGroup.Id, OpeningBalance = 0, OpeningBalanceType = "Dr" };

                await context.Ledgers.AddRangeAsync(new[] { cashLedger, bankLedger, salesLedger, purchaseLedger });
                await context.SaveChangesAsync();
            }
            else
            {
                var assetsGroup = context.AccountGroups.FirstOrDefault(x => x.Name == "Assets");
                var liabilitiesGroup = context.AccountGroups.FirstOrDefault(x => x.Name == "Liabilities");

                bool changed = false;
                if (assetsGroup != null && !context.AccountGroups.Any(x => x.Name == "Sundry Debtors"))
                {
                    await context.AccountGroups.AddAsync(new AccountGroup { Name = "Sundry Debtors", Nature = "Asset", ParentGroupId = assetsGroup.Id });
                    changed = true;
                }
                if (liabilitiesGroup != null && !context.AccountGroups.Any(x => x.Name == "Sundry Creditors"))
                {
                    await context.AccountGroups.AddAsync(new AccountGroup { Name = "Sundry Creditors", Nature = "Liability", ParentGroupId = liabilitiesGroup.Id });
                    changed = true;
                }
                if (changed)
                {
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
