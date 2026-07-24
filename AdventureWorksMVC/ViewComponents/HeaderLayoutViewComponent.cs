using Microsoft.AspNetCore.Mvc;
using AdventureWorks.Models;

namespace AdventureWorks.ViewComponents
{
    public class HeaderLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel header = new SiteLayoutModel();
            return View(header);
        }
    }
}
