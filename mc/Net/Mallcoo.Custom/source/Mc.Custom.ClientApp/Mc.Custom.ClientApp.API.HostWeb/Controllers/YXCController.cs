using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.GYYSFZ;
using Mc.Custom.ClientApp.Service.ContractModel.NXYXC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    ///  印象城
    /// </summary>
    public class YXCController : BaseApiController
    {
        private YXCService yxcService => new YXCService();

        #region 漕河泾印象城 根据用户ID 获取 会员标签对应ICON
        /// <summary>
        /// 漕河泾印象城 根据用户ID 获取 会员标签对应ICON
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        ///        
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberTagIconByUserID(Service.ContractModel.BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            var res = await yxcService.GetMemberTagIconByUserID(request);
            return res;
        }
        #endregion


        #region 漕河泾 印象城 获取信息收集配置
        [HttpPost]
        [CheckUserToken]
        public async Task<AncillaryInfoSettingResponse> GetAncillaryInfoSetting(GetAncillaryInfoSettingRequest request)
        {
            request.UID = UID;
            var res = await yxcService.GetAncillaryInfoSetting(request);
            return res;
        }
        #endregion

        #region 漕河泾 印象城 信息收集保存
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> SubmitAncillaryInfo(SubmitInfoRequest request)
        {
            request.UID = UID;
            var res = await yxcService.SubmitAncillaryInfo(request);
            return res;
        }
        #endregion

        #region 漕河泾 印象城 业主会员
        /// <summary>
        /// 创建业主会员Job
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> CreateOwnerMemberJob(Service.ContractModel.BaseRequest request)
        {

            return await yxcService.CreateOwnerMemberJob(request);
        }
        /// <summary>
        /// 漕河泾打标签Job
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AddOwnerTagJob(Service.ContractModel.BaseRequest request)
        {
            return await yxcService.AddOwnerTagJob(request);
        }
        #endregion

        #region 漕河泾 印象城 特邀黑卡活动
        /// <summary>
        /// 获取黑卡活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<BlackCardActivityConfigModel>> GetBlackCardActivityConfig(GetBlackCardActivityConfigRequest request)
        {
            var res = await yxcService.GetBlackCardActivityConfig(request);
            return res;
        }

        /// <summary>
        /// 领取黑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> ReceiveBlackCard(GetBlackCardActivityConfigRequest request)
        {
            var res = await yxcService.ReceiveBlackCard(request);
            return res;
        }

        #endregion
    }


}
