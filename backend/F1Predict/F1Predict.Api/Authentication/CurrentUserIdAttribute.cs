using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace F1Predict.Api.Authentication;

/// <summary>
/// Подставляет в параметр Id текущего пользователя из JWT-токена
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public class CurrentUserIdAttribute : ModelBinderAttribute
{
    public CurrentUserIdAttribute() : base(typeof(CurrentUserIdBinder))
    {
        BindingSource = BindingSource.Special;
    }
}

public class CurrentUserIdBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var claim = bindingContext.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        bindingContext.Result = int.TryParse(claim, out var userId)
            ? ModelBindingResult.Success(userId)
            : ModelBindingResult.Failed();

        return Task.CompletedTask;
    }
}