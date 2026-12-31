using Mc.ClientUser.Service.TaskService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MemberReimplementationController : ControllerBase
    {
        [HttpPost]
        public async Task<JobResponse<string>> Execute(int batchSize = 100)
        {
            var result = await MemberReimplementationService.ExecuteAsync(batchSize);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}
