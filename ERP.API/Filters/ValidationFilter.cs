using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FluentValidation;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument == null) continue;

                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
                var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

                if (validator != null)
                {
                    var validationContext = new ValidationContext<object>(argument);
                    var validationResult = await validator.ValidateAsync(validationContext);

                    if (!validationResult.IsValid)
                    {
                        var modelState = context.ModelState;
                        foreach (var error in validationResult.Errors)
                        {
                            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
                        }
                        
                        // Return standard ValidationProblemDetails response
                        var problemDetails = new ValidationProblemDetails(modelState)
                        {
                            Status = 400,
                            Title = "One or more validation errors occurred."
                        };
                        context.Result = new BadRequestObjectResult(problemDetails);
                        return;
                    }
                }
            }

            await next();
        }
    }
}
