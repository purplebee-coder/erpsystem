using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApiService _apiService;

        public ReportController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> ExportProductsToExcel()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _apiService.GetAsync<PaginatedResult<ProductDto>>("product?PageNumber=1&PageSize=1000");
            if (!result.Succeeded)
            {
                return BadRequest("Could not load products list.");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Products Catalog");
                
                // Add Headers
                worksheet.Cells[1, 1].Value = "SKU";
                worksheet.Cells[1, 2].Value = "Product Name";
                worksheet.Cells[1, 3].Value = "Sub-Category";
                worksheet.Cells[1, 4].Value = "Brand";
                worksheet.Cells[1, 5].Value = "Purchase Price";
                worksheet.Cells[1, 6].Value = "Selling Price";
                worksheet.Cells[1, 7].Value = "MRP";

                using (var range = worksheet.Cells[1, 1, 1, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                int row = 2;
                foreach (var p in result.Data.Items)
                {
                    worksheet.Cells[row, 1].Value = p.SKU;
                    worksheet.Cells[row, 2].Value = p.Name;
                    worksheet.Cells[row, 3].Value = p.ProductSubCategoryName;
                    worksheet.Cells[row, 4].Value = p.BrandName;
                    worksheet.Cells[row, 5].Value = p.PurchasePrice;
                    worksheet.Cells[row, 6].Value = p.SellingPrice;
                    worksheet.Cells[row, 7].Value = p.MRP;
                    row++;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"ProductCatalog-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}
