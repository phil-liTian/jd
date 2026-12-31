using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CYDYC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CYDYCController : BaseController<CYDYCService>
    {
        private CYDYCService cydycService => new CYDYCService();


        #region 朝阳大悦城 实名认证
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetIdCheck(request);
            return res;
        }

        #endregion

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetBount(GetBountRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetBount(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetMemberSalesListByTime(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberPlusSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetMemberPlusSalesListByTime(request);
            return res;
        }

        //[HttpPost]
        //public async Task<Service.ContractModel.ResponseModel<string>> UpdatePaymentcard(UpdatePayentardRequest request)
        //{
        //    //request.UID = UID;
        //    var res = await CYDYCService.UpdatePaymentcard(request);
        //    return res;
        //}

        [HttpPost]
        [CheckUserToken]
        public async Task<IsPassIdCheckResponse> IsPassIdCheck(IsPassIdCheckRequest request)
        {
            request.UID = UID;
            var res = await CYDYCService.IsPassIdCheck(request);
            return res;
        }

        #region 发送定制积分变动模板消息
        /// <summary>
        /// 发送定制积分变动模板消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> SendBonusChangeWeChatTemplateMessage(SendBonusChangeWeChatTemplateMessageRequest request)
        {
            return await cydycService.SendBonusChangeWeChatTemplateMessage(request);
        }
        #endregion

        /// <summary>
        /// 定制任务活动配置信息
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CustomTaskActivityConfigResponse>> CustomTaskActivityConfig(CustomTaskActivityConfigRequest request)
        {
           return await GetResult(baseBusiness.CustomTaskActivityConfig, request);
        }


        /// <summary>
        /// 领取奖励
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> CustomTaskActivityReceive(ReceiveRequest request)
        {
            return await GetResult(baseBusiness.Receive, request);
        }

        ///// <summary>
        ///// 初始化完成非进度子任务的数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task<Mc.ClientUser.Service.ContractModel.ResponseModel> initCustomTaskData()
        //{
        //    return await DoService(baseBusiness.initCustomTaskData);
        //}

    }
}
