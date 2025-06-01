using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace BookSystem.Projects.Samples;

public interface ISampleAppService : IApplicationService
{
    Task<SampleDto> GetAsync();

    Task<SampleDto> GetAuthorizedAsync();
}
