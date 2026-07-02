using System.Collections.Generic;
using ERP.Domain.Common;

namespace ERP.Domain.Entities
{
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<ProductSubCategory> SubCategories { get; set; } = new List<ProductSubCategory>();
    }
}
