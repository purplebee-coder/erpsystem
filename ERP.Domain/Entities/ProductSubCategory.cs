using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class ProductSubCategory : BaseEntity
    {
        public int ProductCategoryId { get; set; }
        public ProductCategory ProductCategory { get; set; }
        public string Name { get; set; }
    }
}
