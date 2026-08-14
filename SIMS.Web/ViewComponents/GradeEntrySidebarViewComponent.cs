using Microsoft.AspNetCore.Mvc;

namespace SIMS.Web.ViewComponents;

public class GradeEntrySidebarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
