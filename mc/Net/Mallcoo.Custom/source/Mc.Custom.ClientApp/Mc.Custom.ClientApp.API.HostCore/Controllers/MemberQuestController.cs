using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberQuest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 会员任务
    /// </summary>
    public class MemberQuestController : BaseApiController
    {
        [HttpPost]
        public async Task<MemberQuestListResponse> GetQuestList(MemberQuestListRequest request)
        {
            return await MemberQuestService.GetQuestList(request);
        }

        [HttpPost]
        public async Task<MemberQuestClearResponse> QuestClear(MemberQuestClearRequest request)
        {
            return await MemberQuestService.QuestClear(request);
        }
    }
}
