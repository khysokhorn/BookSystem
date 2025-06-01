using BookSystem.Projects.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BookSystem.Projects;

public abstract class ProjectsController : AbpControllerBase
{
    protected ProjectsController()
    {
        LocalizationResource = typeof(ProjectsResource);
    }
}
