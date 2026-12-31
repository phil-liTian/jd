using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class UserController : BaseApiController
    {
        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUser(UserGetRequest request)
        {
            var res = await UserService.GetUser(request);
            return res;
        }
        /// <summary>
        /// Get会员(仅返回用户基础信息)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetSimpleResponse> GetUserSimple(UserGetRequest request)
        {
            var res = await UserService.GetUserSimple(request);
            return res;
        }
        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserForOpenResponse> GetUserForOpen(GetUserForOpenRequest request)
        {
            var res = await UserService.GetUserForOpen(request);
            return res;
        }
        /// <summary>
        /// Post会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserPostResponse> PostUserForOpen(UserPostRequestV2 request)
        {
            var res = await UserService.PostUser(request);
            return res;
        }
        /// <summary>
        /// Post会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserPostResponse> PostUser(UserPostRequestV2 request)
        {
            var res = await UserService.PostUser(request);
            return res;
        }

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> Login(UserLoginCModelRequest request)
        {
            var res = await UserService.Login(request);
            return res;
        }
        /// <summary>
        /// 登出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> LoginOut(LoginOutRequest request)
        {
            var res = await UserService.LoginOut(request);
            return res;
        }
        /// <summary>
        /// 注销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> LoginOff(LoginOffRequest request)
        {
            var res = await UserService.LoginOff(request);
            return res;
        }

        /// <summary>
        /// 微信登陆用户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> LoginWX(WXLoginRequest request)
        {
            var res = await UserService.LoginWX(request);
            return res;
        }
        /// <summary>
        /// 第三方登录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> LoginForThird(LoginForThirdRequest request)
        {
            var res = await UserService.LoginForThird(request);
            return res;
        }
        /// <summary>
        /// 手机号检查for register
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckUserByMobileCModelResponse> CheckUserByMobileForRegister(CheckUserByMobileCModelRequest request)
        {
            return await UserService.CheckUserByMobileForRegister(request);
        }

        /// <summary>
        /// 修改用户密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChangeUserPwdResponse> UpdateUserPwd(ChangeUserPwdRequest request)
        {
            return await UserService.UpdateUserPwd(request);
        }

        /// <summary>
        /// 会员卡状态查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardStatusResponse> GetMallCardStatus(GetMallCardStatusRequest request)
        {
            return await UserService.GetMallCardStatus(request);
        }
        /// <summary>
        ///  会员卡状态查询V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardStatusResponseV2> GetMallCardStatusV2(GetMallCardStatusRequest request)
        {
            return await UserService.GetMallCardStatusV2(request);
        }
        /// <summary>
        /// 获取未读消息数、关注品牌数、签到次数
        /// </summary>
        /// <param name="m">UID</param>
        /// <param name="mid">商场ID</param>
        /// <returns>m|访问结果,nc|未读消息数字,fc|收藏品牌数,cc|签到总数,unc|新版消息中心消息数,p|积分,g|卡名称</returns>
        [HttpPost]
        public async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCount(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            return await UserService.GetNoticeFavoriteAndCheckinCount(request);
        }
        /// <summary>
        /// 用户绑定手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserBindMobile(UserBindMobileRequest request)
        {
            return await UserService.UserBindMobile(request);
        }
        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> ChangeUserMobile(ChangeUserMobileRequest request)
        {
            return await UserService.ChangeUserMobile(request);
        }
        /// <summary>
        ///修改用户手机检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeUserMobileCheck(ChangeUserMobileCheckRequest request)
        {
            return await UserService.ChangeUserMobileCheck(request);
        }
        /// <summary>
        /// 用户merge
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserMergeResponse> UserMerge(UserMergeRequest request)
        {
            return await UserService.UserMerge(request);
        }

        /// <summary>
        /// 判断手机号是否验证（已过期）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAuthStatusByOauthIDResponse> GetAuthStatusByOauthID(GetAuthStatusByOauthIDRequest request)
        {
            return await UserService.GetAuthStatusByOauthID(request);
        }
        /// <summary>
        /// 获取用户礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserGiftPackageResponse> GetUserGiftPackage(GetUserGiftPackageRequest request)
        {
            return await UserService.GetUserGiftPackage(request);
        }
        /// <summary>
        /// 用户批量查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserBatchResponse> GetUserBatch(GetUserBatchRequest request)
        {
            return await UserService.GetUserBatch(request);
        }

        /// <summary>
        /// 用户查询拓展方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserExpandResponse> GetUserExpand(GetUserExpandRequst request)
        {
            return await UserService.GetUserExpand(request);
        }
        /// <summary>
        /// 通过手机号开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CreateMallCardForOpenResponse> CreateMallCardForOpen(CreateMallCardForOpenRequest request)
        {
            return await UserService.CreateMallCardForOpen(request);
        }

        [HttpPost]
        public async Task<ShippingAddressResponse> GetDefaultShippingAddres(ShippingAddressRequest request)
        {
            return await UserService.GetDefaultShippingAddres(request);
        }

        /// <summary>
        /// 批量获取用户信息
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchUserResponse> GetBatchUser(GetBatchUserRequest request)
        {
            return await UserService.GetBatchUser(request);
        }

        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchUserResponse> GetBatchPagingUser(GetBatchPagingUserRequest request)
        {
            return await UserService.GetBatchPagingUser(request);
        }

        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchUserIDResponse> GetBatchUserID(GetBatchUserIDRequest request)
        {
            return await UserService.GetBatchUserID(request);
        }

        /// <summary>
        /// 批量获取用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchUserInfoResposne> GetBatchUserInfo(GetBatchUserInfoRequest request)
        {
            return await UserService.GetBatchUserInfo(request);
        }

        /// <summary>
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddMemberTag(AddMemberTagRequest request)
        {
            return await UserService.AddMemberTag(request);
        }

        /// <summary>
        /// 通过手机号删除会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteMemberTag(DeleteMemberTagRequest request)
        {
            return await UserService.DeleteMemberTag(request);
        }
        /// <summary>
        /// 根据用户ID获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberTagByUserIDResponse> GetMemberTagByUserID(GetMemberTagByUserIDRequest request)
        {
            return await UserService.GetMemberTagByUserID(request);
        }

        /// <summary>
        /// 小程序登录
        /// 执行优先级
        /// 1、手机号登录，创建手机号用户与微信openid和miniopenid关系
        /// 2、微信openid登录，创建miniopenid和微信openid关系
        /// 3、miniopenid登录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> LoginWxMini(LoginWxMiniRequest request)
        {
            return await UserService.LoginWxMini(request);
        }

        /// <summary>
        /// 获取会员标签（商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberTagListResponse> GetMemberTagList(GetMemberTagListRequest request)
        {
            return await UserService.GetMemberTagList(request);
        }

        /// <summary>
        /// 获取lightuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetLightUIDResponse> GetLightUID(GetLightUIDRequest request)
        {
            return await UserService.GetLightUID(request);
        }

        /// <summary>
        /// Post用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserPostResponse> PostUserV2(UserPostRequestV2 request)
        {
            var res = await UserService.PostUserV2(request);
            return res;
        }
        /// <summary>
        /// 获取LightUser
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetLightUserResponse> GetLightUser(GetLightUserRequest request)
        {
            return await UserService.GetLightUser(request);
        }

        /// <summary>
        /// 修改用户手机（带国际区号）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ChangeMobileWithCountryCode(ChangeMobileWithoutNotificationRequest request)
            => await UserService.ChangeMobileWithCountryCodeAsync(request);

        /// <summary>
        /// 获取用户信息集合（暂提供给分销App）
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserListByInvitedUIDResponse> GetUserListByInvitedUID(GetUserListByInvitedUIDRequest request)
        {
            return await UserService.GetUserListByInvitedUID(request);
        }

        /// <summary>
        /// 登录-根据OpenID+SNSType（暂提供给分销App）
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> LoginBySnsType(LoginBySnsTypeRequest request)
        {
            return await UserService.LoginBySnsType(request);
        }

        /// <summary>
        /// 查询用户V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserV2Response> GetUserV2(GetUserV2Request request)
        {
            var res = await UserService.GetUserV2(request);
            return res;
        }

        /// <summary>
        /// 查询冻结用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetFreezedUserResponse> GetFreezedUser(GetFreezedUserRequest request)
        {
            var res = await UserService.GetFreezedUser(request);
            return res;
        }

        /// <summary>
        /// 绑定用户与SNS关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> BindUserAndUserSNSInfo(BindUserAndUserSNSInfoRequest request)
        {
            var res = await UserService.BindUserAndUserSNSInfo(request);
            return res;
        }

        /// <summary>
        /// 冻结/解冻用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserChangeStatus(UserChangeStatusRequest request)
        {
            var res = await UserService.UserChangeStatus(request);
            return res;
        }

        /// <summary>
        /// 根据UnionID获取用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUserByUnionID(UserGetByUnionIDRequest request)
        {
            var res = await UserService.GetUserByUnionID(request);
            return res;
        }

        /// <summary>
        /// 根据MiniOpenID获取用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserForOpenResponse> GetUserByMiniOpenID(UserGetByMiniOpenIDRequest request)
        {
            var res = await UserService.GetUserByMiniOpenID(request);
            return res;
        }

        /// <summary>
        /// 获取风控中心分级处置配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserRiskCenterDisposeConfigResponse> GetUserRiskCenterDisposeConfig(GetUserRiskCenterDisposeConfigRequest request)
        {
            var res = await UserService.GetUserRiskCenterDisposeConfig(request);
            return res;
        }
    }
}
