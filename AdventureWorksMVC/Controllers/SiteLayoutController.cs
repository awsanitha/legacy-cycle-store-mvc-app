using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Models;
using AdventureWorks.Business;

namespace AdventureWorks.Controllers
{
    public class SiteLayoutController : Controller
    {
        public ActionResult HeaderLayout()
        {
            SiteLayoutModel header = new SiteLayoutModel();
            return View(header);
        }

        public ActionResult FooterLayout()
        {
            SiteLayoutModel footer = new SiteLayoutModel();
            footer.ProductCategories = CategoryManager.GetMainCategories();
            return View(footer);
        }

        public ActionResult ContentLayout()
        {
            SiteLayoutModel header = new SiteLayoutModel();
            header.ProductCategories = CategoryManager.GetMainCategories();
            return View(header);
        }
    }
}
