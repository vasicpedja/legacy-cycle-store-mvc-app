
using AdventureWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.ViewComponents
{
    public class HeaderLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            return View(Header);
        }
    }
}