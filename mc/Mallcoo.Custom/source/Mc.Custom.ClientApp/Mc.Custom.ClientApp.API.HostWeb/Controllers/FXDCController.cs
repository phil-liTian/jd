
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 复星地产
    /// </summary>
    public class FXDCController : BaseApiController
    {
        /// <summary>
        /// 检查是否为缤果会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<JudgeMemberResponse> JudgeMember(JudgeMemberRequest request)
        {
            request.UID = UID;
            return await FXDCService.JudgeMember(request);
        }

        /// <summary>
        /// 成为缤果会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<JudgeMemberResponse> AddMember(JudgeMemberRequest request)
        {
            request.UID = UID;
            return await FXDCService.AddMember(request);
        }

        /// <summary>
        /// 消息订阅-开绑卡处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await FXDCService.MQOpenOrBindingMallCard(request.Data);
        }
    }
}
