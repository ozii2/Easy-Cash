using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.ViewComponents.Customer
{
    public class _CustomerLayoutFooterPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
