using FluentValidation;

namespace MyCountries.Web.Helpers;

/// <summary>Endpoint filter that validates the first argument of type <typeparamref name="T"/>.</summary>
public class ValidationFilter<T> : IEndpointFilter where T : class
{
  public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
  {
    var model = context.Arguments.OfType<T>().FirstOrDefault();
    var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();

    if (model is null) { return Results.BadRequest(); }

    if (validator is not null)
    {
      var result = await validator.ValidateAsync(model, context.HttpContext.RequestAborted);
      if (!result.IsValid) { return Results.ValidationProblem(result.ToDictionary()); }
    }

    return await next(context);
  }
}
