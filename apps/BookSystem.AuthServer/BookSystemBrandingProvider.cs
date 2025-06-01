using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace BookSystem;

[Dependency(ReplaceServices = true)]
public class BookSystemBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "BookSystem";
}
