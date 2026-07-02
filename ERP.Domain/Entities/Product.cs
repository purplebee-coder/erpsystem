using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string SKU { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }

        public int ProductSubCategoryId { get; set; }
        public ProductSubCategory ProductSubCategory { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        public string HSN { get; set; }

        public int TaxId { get; set; }
        public TaxMaster Tax { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal MRP { get; set; }

        public decimal OpeningStock { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal MinimumStock { get; set; }
        public decimal MaximumStock { get; set; }

        public int UnitId { get; set; }
        public Unit Unit { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }

        public string ProductImagePath { get; set; }
    }
}
