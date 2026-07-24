namespace AdventureWorks.Business
{
    /// <summary>
    /// Contains methods related to category management.
    /// </summary>
    public class CategoryManager
    {
        /// <summary>
        /// Gets the main product categories.
        /// </summary>
        /// <returns></returns>
        public static List<ProductCategory> GetMainCategories()
        {
            var cats = from cat in Common.DataEntities.ProductCategories
                       select cat;
            return cats.ToList();
        }

        /// <summary>
        /// Gets the category by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public static ProductCategory? GetCategoryByName(string name)
        {
            var cats = from cat in Common.DataEntities.ProductCategories
                       where cat.Name == name
                       select cat;
            return cats.FirstOrDefault();
        }

        /// <summary>
        /// Gets the product subcategory by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns></returns>
        public static ProductSubcategory? GetProductSubcategoryByName(string name)
        {
            var cats = from cat in Common.DataEntities.ProductSubcategories
                       where cat.Name == name
                       select cat;
            return cats.FirstOrDefault();
        }
    }
}
