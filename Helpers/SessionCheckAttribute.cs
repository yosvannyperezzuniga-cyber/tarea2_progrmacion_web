using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Tarea2_CentroCuidoAdopciónAnimal.Helpers
{
    public class SessionCheckAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
                  var sessionRole = context.HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(sessionRole))
            {
                // Redirigir al Login si no hay sesión activa
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
            base.OnActionExecuting(context);
        }
    }
}
