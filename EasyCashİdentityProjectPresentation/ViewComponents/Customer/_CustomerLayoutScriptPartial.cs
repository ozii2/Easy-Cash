using Microsoft.AspNetCore.Mvc;

namespace EasyCashIdentityProjectPresentation.ViewComponents.Customer
{
    public class _CustomerLayoutScriptPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
