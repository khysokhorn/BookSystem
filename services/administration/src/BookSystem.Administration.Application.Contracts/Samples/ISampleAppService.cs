using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace BookSystem.Administration.Samples;

public interface ISampleAppService : IApplicationService
{
    Task<SampleDto> GetAsync();

    Task<SampleDto> GetAuthorizedAsync();
}
