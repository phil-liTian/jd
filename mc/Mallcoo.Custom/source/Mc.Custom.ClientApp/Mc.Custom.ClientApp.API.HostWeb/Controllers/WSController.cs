using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 武商 定制api接口
    /// </summary>
    public class WSController : BaseApiController
    {
        private WSService wsService => new WSService();
        // GET: WS
        /// <summary>
        /// 武商-积点签约
        /// </summary>
        /// <param name="signupRequest"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<WSConvertMemSignupResponse> WSConvertMemSignupMethod(WSConvertMemSignupRequest signupRequest)
        {
            signupRequest.UID = UID;
            var res = await wsService.WSConvertMemSignupMethod(signupRequest);
            return res;
        }

        /// <summary>
        /// 武商-积点列表
        /// </summary>
        /// <param name="valueListRequest"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<WSConvertGetValueListResponse> WSConvertGetValueListMethod(WSConvertGetValueListRequest valueListRequest)
        {
            valueListRequest.UID = UID;
            valueListRequest.Starttime = DateTime.Now.AddMonths(-3).ToString("yyyyMMddHHmmss");
            valueListRequest.Endtime = DateTime.Now.ToString("yyyyMMddHHmmss");
            var res = await wsService.WSConvertGetValueListMethod(valueListRequest);
            return res;
        }

        /// <summary>
        /// 武商-身份证认证信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSSelfServiceGetMemInfoModel>> WSSelfServiceGetMemInfo(WSSelfServiceGetMemInfoRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSSelfServiceGetMemInfo, request);
        }

        /// <summary>
        /// 武商-身份证认证信息查询
        /// 不取当前用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSSelfServiceGetMemInfoModel>> WSSelfServiceGetMemInfoByUserId(WSSelfServiceGetMemInfoRequest request)
        {
            return await GetResult(WSService.WSSelfServiceGetMemInfo, request);
        }
        /// <summary>
        /// 武商-券列表查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSCouponsModel>> WSGetCouponsList(WSCouponsRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSGetCouponsList, request);
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<CouponV2>>> WSGetCouponsListV2(WSGetCouponsListV2Reuqest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSGetCouponsListV2, request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CouponV2Result>> WSGetCount(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.GetCount, request);
        }



        /// <summary>
        /// 武商-券详情查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSCouponInfoModel>> WSGetCouponDetails(WSCouponInfoRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSGetCouponDetails, request);
        }
        /// <summary>
        /// 武商MIS券详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSCouponInfoModel>> WSGetMISCouponDetail(WSCouponInfoRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSGetMISCouponDetail, request);
        }

        /// <summary>
        /// 昂捷券详情
        /// </summary>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<WSCouponInfoModel>> AJGetCouponDetails(WSCouponInfoRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.AJGetCouponDetails, request);
        }



        /// <summary>
        /// 武商-券激活
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> WSCouponActivation(WSCouponInfoRequest request)
        {
            request.UID = UID;
            return await GetResult(WSService.WSCouponActivation, request);
        }
        /// <summary>
        /// 变更武商  邀请记录的InviteType为InviteRecordType.BindIDNum
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> changeInviteType(Mc.Custom.ClientApp.Service.ContractModel.BaseMallIdRequest request)
        {

            return await WSService.changeInviteType(request);
        }

        /// <summary>
        /// 更新会员资料通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateMemberNotify(UpdateMemberNotifyRequest request) {
            return await WSService.UpdateMemberNotify(request);
        }

        /// <summary>
        /// 更新会员资料通知
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateMemberNotifyV2(UpdateMemberNotifyRequest request)
        {
            return await WSService.UpdateMemberNotifyV2(request);
        }
    }

}