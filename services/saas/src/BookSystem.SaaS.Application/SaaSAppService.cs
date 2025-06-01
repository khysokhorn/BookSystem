using BookSystem.SaaS.Localization;
using Volo.Abp.Application.Services;

namespace BookSystem.SaaS;

public abstract class SaaSAppService : ApplicationService
{
    protected SaaSAppService()
    {
        LocalizationResource = typeof(SaaSResource);
        ObjectMapperContext = typeof(SaaSApplicationModule);
    }
}
