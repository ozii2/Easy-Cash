using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.ViewComponents.Customer
{
    public class _CustomerLayoutNavbarPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
