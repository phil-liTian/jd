using Mc.MemberPro.ClientApp.Service;
using Mc.MemberPro.ContractModel.ClientApp;
using Mc.MemberPro.ContractModel;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Mc.MemberPro.ClientApp.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 付费会员
    /// </summary>
    public class MemberPlusController : BaseApiController
    {
        private readonly MemberPlusService memberPlusService;
        private readonly PrivilegeService privilegeService;
        public MemberPlusController(MemberPlusService memberPlusService, PrivilegeService privilegeService)
        {
            this.memberPlusService = memberPlusService;
            this.privilegeService = privilegeService;
        }

        /// <summary>
        /// 付费会员主页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<MemberPlusResponse> Get(MemberPlusRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await memberPlusService.Get(request, WebConfig.VIP_HomePage);
        }


        /// <summary>
        /// 微页面底栏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken_NotThrow]
        [HttpPost]
        public async Task<ResponseModel<MemberPlusFoolterModel>> GetFoolter(MemberPlusRequest request)
        {
            return await memberPlusService.GetFoolter(request.MallID, UID, request.CardLevelID);
        }


        /// <summary>
        /// 权益列表 - 获取特定的权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<PrivilegeListResponse> GetByCardLevelID(PrivilegeListRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await privilegeService.GetByCardLevelID(request);
        }

        /// <summary>
        /// 权益列表 - 获取所有的权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<PrivilegeListResponse> GetAll(PrivilegeListRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await privilegeService.GetAll(request);
        }

        /// <summary>
        /// 权益详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<PrivilegeDetailResponse> GetPrivilegeDetail(PrivilegeDetailRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await privilegeService.Get(request);
        }

        /// <summary>
        /// 权益发放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<PrivilegeRecordResponse> GetPrivilegeRecordList(PrivilegeRecordRequest request)
        {
            if (request != null) { request.UserID = UID; }
            return await privilegeService.GetPrivilegeRecordList(request);
        }
    }
}