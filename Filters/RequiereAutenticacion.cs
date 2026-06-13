using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GlamApp.Filters;

public class RequiereAutenticacionAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session.GetString("Usuario");
        if (string.IsNullOrEmpty(session))
            context.Result = new RedirectToActionResult("Login", "Auth", null);
    }
}
