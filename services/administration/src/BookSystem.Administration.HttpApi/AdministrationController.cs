using BookSystem.Administration.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BookSystem.Administration;

public abstract class AdministrationController : AbpControllerBase
{
    protected AdministrationController()
    {
        LocalizationResource = typeof(AdministrationResource);
    }
}
