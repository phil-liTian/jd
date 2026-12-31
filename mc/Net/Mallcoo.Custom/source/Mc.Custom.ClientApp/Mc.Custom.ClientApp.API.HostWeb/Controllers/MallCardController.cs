using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 消息订阅
    /// </summary>
    public class MallCardController : BaseApiController
    {

        #region 消息订阅接口

        #region ITC
        /// <summary>
        /// 消息订阅 - 会员开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQOpenOrBindingMallCardResponse> MQItcBingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await MallCardService.MQItcBingMallCard(request);
        }
        /// <summary>
        /// ITC积分变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> ItcMQBonusChange(MQBonusChangeRequest request)
        {
            return await ItcService.ItcMQBonusChange(request);
        }

        /// <summary>
        /// ITC积分变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> ItcMQBonusChangeV2(MQBonusChangeModel request)
        {
            return await ItcService.ItcMQBonusChange(new MQBonusChangeRequest
            {
                Data = request
            });
        }


        /// <summary>
        ///  会员积分清零
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQClearItcBonus(CommonRequest request)
        {
            return await ItcService.ClearItcBonus(request);
        }
        #endregion

        /// <summary>
        /// 消息订阅-退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQReturnConsumeBonus(MQReturnConsumeBonusRequest request)
        {
            return await MallCardService.MQReturnConsumeBonus(request);
        }

        /// <summary>
        /// 消息订阅-会员状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQMallCardChangeStatus(MQMallCardChangeStatusRequest request)
        {
            return await MallCardService.MQMallCardChangeStatus(request);
        }

        /// <summary>
        /// 消息订阅-用户状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQUserChangeStatus(MQUserChangeStatusRequest request)
        {
            return await MallCardService.MQUserChangeStatus(request);
        }

        /// <summary>
        /// 消息订阅-用户注销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQUserLoginOff(MQUserLoginOffRequest request)
        {
            return await MallCardService.MQUserLoginOff(request);
        }

        /// <summary>
        /// 消息订阅 - 开绑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            return await MallCardService.MQOpenOrBindingMallCard(request);
        }

        /// <summary>
        /// 消息订阅 - 升降级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQGradeChange(MQGradeChangeRequest request)
        {
            return await MallCardService.MQGradeChange(request);
        }

        /// <summary>
        /// 消息订阅 - 完善会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            return await MallCardService.MQPerfectUserInfo(request);
        }

        /// <summary>
        /// 消息订阅 - 积分变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQBonusChange(MQBonusChangeRequest request)
        {
            return await MallCardService.MQBonusChange(request);
        }


        /// <summary>
        /// 消息订阅 - 积分变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQNoResultResponse> MQBonusChangeV2(MQBonusChangeModel request)
        {

            // 此处需要读取研发配置
            var cache_key = "10000_Custom_MQ_MallCardBonusChange";
            var config_ret = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if (config_ret == null)
            {
                config_ret = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = "Custom_MQ_MallCardBonusChange"
                });
                MemoryCacheManager.Set(cache_key, config_ret, TimeSpan.FromMinutes(5)); // 内存缓存5分钟
            }


            if (config_ret.Code != 1)
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            var _typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(config_ret.Data.ConfigValue);
            foreach (var _typeMallID in _typeMallIDs)
            {
                if (_typeMallID.Value.Contains(request.MallID))
                {
                    var real_request = new MQBonusChangeRequest
                    {
                        Data = request,
                        MallType = _typeMallID.Key
                    };
                    await MallCardService.MQBonusChange(real_request);
                }
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }
        #endregion

        /// <summary>
        /// 获取最新的升降级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public static async Task<GetMallCardGradeChangeResponse> GetLastMallCardGradeChange(GetMallCardGradeChangeRequest request)
        {
            return await MallCardService.GetLastMallCardGradeChange(request);
        }
        #region 变更手机号订阅
        /// <summary>
        /// 变更手机号订阅
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MQUserMobileChangeResponse> MQUserMobileChange(MQUserMobileChangeRequest request)
        {
            return await MallCardService.MQUserMobileChange(request);
        }
        #endregion
    }
}
