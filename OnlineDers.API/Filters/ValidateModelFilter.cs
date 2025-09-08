using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineDers.API.Filters
{
    public class ValidateModelFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(kvp => kvp.Value != null && kvp.Value.Errors.Any())
                    .Select(kvp => new
                    {
                        Field = kvp.Key,
                        Errors = kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    });

                context.Result = new BadRequestObjectResult(new { message = "Validation failed", errors });
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}


