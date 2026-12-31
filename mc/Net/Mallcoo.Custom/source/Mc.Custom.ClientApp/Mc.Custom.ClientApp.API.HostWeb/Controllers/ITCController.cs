using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ITC;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// itc
    /// </summary>
    public class ITCController : BaseApiController
    {
        /// <summary>
        /// ITC会员清零任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ItcClearBonusJob(BaseRequest request)
        {
            new Task(async () =>
            {
                await ItcService.ItcClearBonusJob(request);
            }).Start();
            return new ResponseModel();
        }
        /// <summary>
        /// saveIFCConsumeConfig
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> saveIFCConsumeConfig(BaseMallIdUIDRequest request)
        {
            return await GetResult2(ItcService.saveIFCConsumeConfig, request);
        }

        /// <summary>
        /// 提交用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> PostUserInfo(PostUserInfoRequest request)
        {
            request.UID = UID;
            return await ItcService.PostUserInfo(request);
        }
        /// <summary>
        /// 验证用户是否提交过用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<int>> CheckPost(BaseMallIdRequest request)
        {
            return await ItcService.CheckPost(request, UID);
        }

        /// <summary>
        /// ITC 升降级 规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await ItcService.GetMallCardUpCondition(request);
        }
        /// <summary>
        /// ITC 清零积分时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetBounsClearTime(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await ItcService.GetBounsClearTime(request);
        }
        /// <summary>
        /// 获取商户消费凭证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> GetShopConsumeVoucher(ShopConsumeVoucherRequest request)
        {
            return await GetResult(ItcService.GetShopConsumeVoucher, request);
        }
    }
}
