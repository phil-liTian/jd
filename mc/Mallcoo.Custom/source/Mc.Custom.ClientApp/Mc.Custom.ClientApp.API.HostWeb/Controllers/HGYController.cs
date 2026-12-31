using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MemberCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Newtonsoft.Json;
using Mc.Custom.ClientApp.Service.ContractModel.HGY;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 花果园
    /// </summary>
    public class HGYController : BaseApiController
    {
        /// <summary>
        /// 开卡卡级别
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<OpenCardTypeModel>> OpenCardType(OpenCardTypeRequest request)
        {
            return await HGYService.OpenCardType(request);
        }

        /// <summary>
        /// 奖励规则校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CheckReward(RewardRuleRequest request)
        {
            return await HGYService.CheckReward(request);
        }

        /// <summary>
        /// 注册成功记入record
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> RegSuccess(RegSuccessRequest request)
        {
            return await HGYService.RegSuccess(request);
        }

        /// <summary>
        /// 开卡送奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SendReward(SendRewardRequest request)
        {
            return await HGYService.RegSendReward(request);
        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ClientUser.Service.ContractModel.UserLoginCModel>> Register(RegisterRequest request)
        {
            return await HGYService.Register(request);
        }
        /// <summary>
        /// 通知VIP客服大使
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SendMessageForVIPcustomerService(SendMessageRequest request)
        {
            return await HGYService.SendMessageForVIPcustomerService(request);

        }
        /// <summary>
        /// 花果园会员卡类型以及当前用户卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<HGYCardList>> HGYCards(HGYCardLIstRequest request)
        {
           return await GetResult(HGYService.HGYCrads, request);
        }
        /// <summary>
        /// 花果园卡详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel<List<CardDetail>>> HGYCardDetail(HGYCradDetail request)
        {
            return await GetResult(HGYService.HGYCardDetail, request);
        }
    }
}
 