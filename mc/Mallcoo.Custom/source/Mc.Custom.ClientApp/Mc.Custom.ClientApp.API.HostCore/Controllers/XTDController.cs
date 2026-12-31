using Mc.CacheEntity;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class XTDController : BaseApiController
    {

        #region 业主认证
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> IsOwnerCertification(OwnerCertificationRequest request)
        {
            return await XTDService.IsOwnerCertification(request, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> OwnerCertification(OwnerCertificationRequest request)
        {
            return await XTDService.OwnerCertification(request, UID);
        }

        /// <summary>
        /// 临时接口（用于刷数据）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> OwnerCertificationForImport(OwnerCertificationRequest request)
        {
            return await XTDService.OwnerCertificationForImport(request);
        }
        #endregion

        #region 获取邀请活动
        [HttpPost]
        public async Task<InvitingActivityResponse> GetInvitingActivity(InvitingActivityRequest request)
        {
            return await XTDService.GetInvitingActivity(request);
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetInvitingUserName(InvitedUserNameRequest request)
        {
            return await XTDService.GetInvitedUserName(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<InvitedHistoryResponse> GetInvitedHistory(InvitedHistoryRequest request)
        {
            return await XTDService.GetInvitedHistory(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<InviteRewardResponse> GetInviteReward(InvitingRecordRequest request)
        {
            return await XTDService.GetInvitedReward(request);
        }

        /// <summary>
        /// 邀请成功逻辑
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> InviteSuccess(InvitSuccessRequest request)
        {
            return await XTDService.InviteSuccess(request);
        }
        #endregion

        #region 兑换东航积分
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> CeAirBonusExchange(CeAirBonusExchangeRequest request)
        {
            return await XTDService.CeAirBonusExchange(request, UID);
        }
        #endregion

        #region 中国银行积分兑换Token获取
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetBocAuthUrl(CommonRequest request)
        {
            request.UID = UID;
            
            // 缓存处理
            string redisKey = XtdBOCAuth_CE.GetKey(request.MallID + "_" + request.UID);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<XtdBOCAuth_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var authUrlRes = await XTDService.GetBocAuthUrl(request, Util.Config.EnvironmentType);
                if (authUrlRes.Code != 1)
                {
                    return authUrlRes;
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<XtdBOCAuth_CE>(redisKey, new XtdBOCAuth_CE {
                    UID = request.UID,
                    MallID = request.MallID,
                    AuthUrl = authUrlRes.Data
                }, TimeSpan.FromHours(5));
                return authUrlRes;
            }

            return new ResponseModel<string> {
                Data = redisModel.AuthUrl
            };
        }
        #endregion

        /// <summary>
        /// 获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<XTDUserTagResponse> GetUserTags(CommonRequest request)
        {
            request.UID = UID;
            return await XTDService.GetUserTags(request);
        }
    }
}
