using Mc.ClientUser.Service.TaskService;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.TaskService.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ConsumeBonusController : ControllerBase
    {
        private readonly ConsumeBonusUnlockedService _consumeBonusUnlockedService;

        public ConsumeBonusController()
        {
            _consumeBonusUnlockedService = new ConsumeBonusUnlockedService();
        }

        [HttpPost]
        public async Task<JobResponse<string>> Unlock(int limit = 200)
        {
            var result = await _consumeBonusUnlockedService.ExecuteAsync(limit);
            return JobResponse<string>.Create("", result.Code, result.Message);
        }
    }
}