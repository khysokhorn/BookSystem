using BookSystem.IdentityService.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BookSystem.IdentityService;

public abstract class IdentityServiceController : AbpControllerBase
{
    protected IdentityServiceController()
    {
        LocalizationResource = typeof(IdentityServiceResource);
    }
}
