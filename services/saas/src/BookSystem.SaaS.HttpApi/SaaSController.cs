using BookSystem.SaaS.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BookSystem.SaaS;

public abstract class SaaSController : AbpControllerBase
{
    protected SaaSController()
    {
        LocalizationResource = typeof(SaaSResource);
    }
}
