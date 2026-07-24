using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Models;
using AdventureWorks.Business;

namespace AdventureWorks.ViewComponents
{
    public class ContentLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel model = new SiteLayoutModel();
            model.ProductCategories = CategoryManager.GetMainCategories();
            return View(model);
        }
    }
}
