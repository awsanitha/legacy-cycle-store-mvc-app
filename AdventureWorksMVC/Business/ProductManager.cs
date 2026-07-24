using AdventureWorks.Business;

namespace AdventureWorks.Business
{
    /// <summary>
    /// Contains methods related to product management.
    /// </summary>
    public class ProductManager
    {
        /// <summary>
        /// Get Products by SubCategory
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public static List<ProductCategory> GetCategory(int categoryId)
        {
            // Filtered category lookup - returns categories for the given id
            var catList = (from cat in Common.DataEntities.ProductCategories
                           where cat.ProductCategoryID == categoryId
                           select cat).ToList();
            return catList;
        }

        /// <summary>
        /// Gets the product by name.
        /// </summary>
        /// <param name="name">The product name.</param>
        /// <returns></returns>
        public static Product? GetProductByName(string name)
        {
            var product = from p in Common.DataEntities.Products
                          where p.Name == name
                          select p;
            return product.FirstOrDefault();
        }

        /// <summary>
        /// Get products by subcategory
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        public static IQueryable<Product> GetProductByCategory(ProductSubcategory category)
        {
            IQueryable<Product> prodList;
            prodList = from p in Common.DataEntities.Products
                       where p.ProductSubcategoryID == category.ProductSubcategoryID
                       select p;
            return prodList;
        }

        /// <summary>
        /// Get product by ProductId
        /// </summary>
        /// <param name="prodId"></param>
        /// <returns></returns>
        public static Product? GetProductByProductId(int prodId)
        {
            var prods = from p in Common.DataEntities.Products
                        where p.ProductID == prodId
                        select p;
            return prods.FirstOrDefault();
        }

        /// <summary>
        /// Get Product's Colors By subcategory
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public static List<string> GetProductColor(int categoryId)
        {
            List<string> colorList;
            colorList = (from p in Common.DataEntities.Products
                         where p.Color != null && p.ProductSubcategoryID == categoryId
                         orderby p.Color
                         select p.Color!).Distinct().ToList();
            return colorList;
        }

        /// <summary>
        /// Get Product's Weights By subcategory
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public static List<decimal?> GetProductWeight(int categoryId)
        {
            List<decimal?> weightList;
            weightList = (from p in Common.DataEntities.Products
                          where p.ProductSubcategoryID == categoryId && p.Weight != null
                          orderby p.Weight
                          select p.Weight).Distinct().ToList();
            return weightList;
        }

        public static List<string> GetProductWeightString(int categoryId)
        {
            List<string> weightListStr = new List<string>();
            var weightList = (from p in Common.DataEntities.Products
                              where p.ProductSubcategoryID == categoryId && p.Weight != null
                              orderby p.Weight
                              select p.Weight).Distinct().ToList();
            weightListStr = weightList.Select(w => w.HasValue ? w.Value.ToString() : string.Empty).ToList();
            return weightListStr;
        }

        /// <summary>
        /// Get Product's Sizes By subcategory
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public static List<string> GetProductSize(int categoryId)
        {
            List<string> sizeList;
            sizeList = (from p in Common.DataEntities.Products
                        where p.Size != null && p.ProductSubcategoryID == categoryId
                        orderby p.Size
                        select p.Size!).Distinct().ToList();
            return sizeList;
        }
    }
}
