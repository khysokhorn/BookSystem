using BookSystem.WebApp.Localization;
using Volo.Abp.AspNetCore.Components;

namespace BookSystem.WebApp.Blazor.Client;

public abstract class WebAppComponentBase : AbpComponentBase
{
    protected WebAppComponentBase()
    {
        LocalizationResource = typeof(WebAppResource);
    }
}
