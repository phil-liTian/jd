using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Microsoft.AspNetCore.Mvc;
using ResponseModel = Mc.ClientUser.Service.ContractModel.ResponseModel;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
	[CheckMaint("XTSCOMS")]
	[MallPermission]
	public class MemberController : BaseApiController
	{
        /// <summary>
        /// 修改会员等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
        [HenLongThirdCrm]
        public async Task<ResponseModel> ChangeCardType(ChangeCardTypeRequest request)
        {
            return await MemberService.ChangeCardType(request, this.CurrentCMSUser);
        }

        #region 注销用户
        /// <summary>
        /// 注销用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.LoginOffMallCard, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> DoLoginOffUser(LoginOffMPRequest request)
        {
            return await MemberService.DoLoginOffUser(request,this.CurrentCMSUser);
        }
        #endregion

        #region 冻结和启用用户

        /// <summary>
        /// 启用用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> ChangeEnabledStatus_User(UserChangeStatusMPRequest request)
        {
            return await MemberService.ChangeEnabledStatus_User(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 冻结用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> ChangeDisabledStatus_User(UserChangeStatusMPRequest request)
        {
            return await MemberService.ChangeDisabledStatus_User(request, this.CurrentCMSUser);
        }
        #endregion

        #region 修改手机号
        [HttpPost]
        [CheckPermission(PermissionList.ChangeMobileHistoryEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> PostSendCode(PostSendCodeRequest request)
		{
			return await MemberService.PostSendCode(request, this.CurrentCMSUser);
		}

        [HttpPost]
        [CheckPermission(PermissionList.ChangeMobileHistoryEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> PostChangeMobile(PostChangeMobileRequest request)
        {
            return await MemberService.PostChangeMobile(request, this.CurrentCMSUser);
        }
        #endregion

        #region 用户资料
        [HttpPost]
        [CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<UserInfoEditGetResponse> UserInfoEdit(UserInfoEditGetRequest request)
		{
			return await MemberService.UserInfoEdit(request);
		}

		/// <summary>
		/// 保存用户资料
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UserEdit, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> PostUserInfoEdit(PostUserInfoEditRequest request)
		{
			return await MemberService.PostUserInfoEdit(request, this.CurrentCMSUser);
		}

        /// <summary>
        /// 用户资料修改记录明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.UserList, PermissionList.MemberServiceDeskOp)]
        public async Task<object> UserInfoChangeHistoryDetail(UserInfoChangeHistoryDetailRequest request)
        {
            return await MemberService.UserInfoChangeHistoryDetail(request);
        }

        #endregion

        #region 注销会员

        /// <summary>
        /// 注销会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.LoginOffMallCard, PermissionList.MemberServiceDeskOp)]
        public async Task<ResponseModel> DoLoginOffMallCard(LoginOffMallCardMPRequest request)
		{
            return await MemberService.DoLoginOffMallCard(request, this.CurrentCMSUser);
        }

        #endregion

        #region 会员状态修改(禁用/启用)

        /// <summary>
        /// 启用会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
        [HenLongThirdCrm]
        public async Task<ResponseModel> ChangeEnabledStatus_Member(MemberChangeStatusMPRequest request)
		{
            return await MemberService.ChangeEnabledStatus_Member(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 禁用会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MallMemberEdit, PermissionList.MemberServiceDeskOp)]
        [HenLongThirdCrm]
        public async Task<ResponseModel> ChangeDisabledStatus_Member(MemberChangeStatusMPRequest request)
		{
            return await MemberService.ChangeDisabledStatus_Member(request, this.CurrentCMSUser);
        }

        #endregion

    }
}