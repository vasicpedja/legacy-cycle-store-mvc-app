
using AdventureWorks.Business;
using AdventureWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.ViewComponents
{
    public class ContentLayoutViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            SiteLayoutModel Header = new SiteLayoutModel();
            Header.ProductCategories = CategoryManager.GetMainCategories();
            return View(Header);
        }
    }
}