using Mc.MPUserIdentity.ContractModel;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.MP.Controllers.V3
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("MpUser/BaseInfo/v3")]
    public class MpBaseInfoV3Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static MpOAuthService mpoauthService = new MpOAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        /// <summary>
        /// 本地CRM站点ID
        /// </summary>
        private const int DefaultSiteID = 1;

        #region 通过token获取用户信息接口

        /// <summary>
        /// 获取用户信息接口[通过token]  单日300
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByToken/")]
        public async Task<APIResponse<GetMpUserByTokenModel>> GetUserByToken([FromBody] GetMpUserByTokenParam param)
        {
            var result = new APIResponse<GetMpUserByTokenModel>();
            result.Data = new GetMpUserByTokenModel();
            if (string.IsNullOrWhiteSpace(param.UserToken))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            //检查UserToken的正确性
            var checkResult = await authService.CheckMpToken(param.UserToken);
            if (checkResult.Code != (int)ClientCode.Success)
            {
                result.Code = (int)checkResult.Code;
                result.Message = checkResult.Message;
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await mpoauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息            
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(checkResult.Data.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            //校验用户登录状态
            var checkuser = CheckUser(cmsUser);
            if (checkuser.Code != 1)
            {
                result.Code = checkuser.Code;
                result.Message = checkuser.Message;
                result.Data = null;
                return result;
            }
            if (cmsUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                var mallSimpleList = await Mc.Mall.Client.APIClient.GetInstance.GetMallSimpleListByIds(cmsUser.MallIDList);
                if (mallSimpleList.Code == 1 && mallSimpleList.Data != null)
                {
                    result.Data.PrivateCRMMallIDList = mallSimpleList.Data.Select(x => x.PrivateCRMMallID).ToList();
                    result.Data.McMallIDList = mallSimpleList.Data.Select(x => x.ID).ToList();
                    result.Data.MainMallIDList = mallSimpleList.Data.Select(x => x.MainID).ToList();
                    mallSimpleList.Data.ForEach(item =>
                    {
                        result.Data.UserMallList.Add(new MallSimpleModel
                        {
                            MainID = item.MainID,
                            MallID = item.ID,
                            PrivateCRMMallID = item.PrivateCRMMallID,
                            Name = item.Name
                        });
                    });
                }
                var mallGroupSimpleList = await Mc.Mall.Client.APIClient.GetInstance.GetMallGroupSimpleListByIds(cmsUser.GroupIDList);
                if (mallGroupSimpleList.Code == 1 && mallGroupSimpleList.Data != null)
                {
                    result.Data.PrivateCRMGroupIDList = mallGroupSimpleList.Data.Select(x => x.PrivateCRMGroupID).ToList();
                    mallGroupSimpleList.Data.ForEach(item =>
                    {
                        result.Data.UserMallGroupList.Add(new MallGroupSimpleModel
                        {
                            GroupID = item.ID,
                            PrivateCRMGroupID = item.PrivateCRMGroupID,
                            Name = item.Name
                        });
                    });
                }
            }

            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.ID = cmsUser.ID;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.Name = cmsUser.Name;
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.Email = cmsUser.Email;
            result.Data.Avatar = cmsUser.Avatar;
            result.Data.RoleIDList = cmsUser.RoleIDList;
            result.Data.RoleName = cmsUser.RoleName;
            result.Data.Company = cmsUser.Company;

            //本地CRM 特需 将这两个字段赋值为私有化CRM对应的数据
            result.Data.GroupIDList = result.Data.PrivateCRMGroupIDList;
            result.Data.MallIDList = result.Data.PrivateCRMMallIDList;

            result.Data.MallName = cmsUser.MallName;
            result.Data.ShopIDList = cmsUser.ShopIDList;
            result.Data.ShopName = cmsUser.ShopName;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

        #region 通过OpenUserID获取用户信息

        /// <summary>
        /// 通过用户ID获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetMpUserByOpenUserIDModel>> GetUserByOpenUserID([FromBody] GetMpUserByOpenUserIDParam param)
        {
            var result = new APIResponse<GetMpUserByOpenUserIDModel>();
            result.Data = new GetMpUserByOpenUserIDModel();
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await mpoauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(ou.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            if (cmsUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                var mallSimpleList = await Mc.Mall.Client.APIClient.GetInstance.GetMallSimpleListByIds(cmsUser.MallIDList);
                if (mallSimpleList.Code == 1 && mallSimpleList.Data != null)
                {
                    result.Data.PrivateCRMMallIDList = mallSimpleList.Data.Select(x => x.PrivateCRMMallID).ToList();
                    result.Data.McMallIDList = mallSimpleList.Data.Select(x => x.ID).ToList();
                    result.Data.MainMallIDList = mallSimpleList.Data.Select(x => x.MainID).ToList();
                    mallSimpleList.Data.ForEach(item =>
                    {
                        result.Data.UserMallList.Add(new MallSimpleModel
                        {
                            MainID = item.MainID,
                            MallID = item.ID,
                            PrivateCRMMallID = item.PrivateCRMMallID,
                            Name = item.Name
                        });
                    });
                }
                var mallGroupSimpleList = await Mc.Mall.Client.APIClient.GetInstance.GetMallGroupSimpleListByIds(cmsUser.GroupIDList);
                if (mallGroupSimpleList.Code == 1 && mallGroupSimpleList.Data != null)
                {
                    result.Data.PrivateCRMGroupIDList = mallGroupSimpleList.Data.Select(x => x.PrivateCRMGroupID).ToList();
                    mallGroupSimpleList.Data.ForEach(item =>
                    {
                        result.Data.UserMallGroupList.Add(new MallGroupSimpleModel
                        {
                            GroupID = item.ID,
                            PrivateCRMGroupID = item.PrivateCRMGroupID,
                            Name = item.Name
                        });
                    });
                }
            }

            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.ID = cmsUser.ID;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.Name = cmsUser.Name;
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.Email = cmsUser.Email;
            result.Data.Company = cmsUser.Company;
            result.Data.Avatar = cmsUser.Avatar;
            result.Data.RoleIDList = cmsUser.RoleIDList;
            result.Data.RoleName = cmsUser.RoleName;

            //本地CRM 特需 将这两个字段赋值为私有化CRM对应的数据
            result.Data.GroupIDList = result.Data.PrivateCRMGroupIDList;
            result.Data.MallIDList = result.Data.PrivateCRMMallIDList;

            result.Data.MallName = cmsUser.MallName;
            result.Data.ShopIDList = cmsUser.ShopIDList;
            result.Data.ShopName = cmsUser.ShopName;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

        #region 获取用户权限列表

        /// <summary>
        /// 通过用户ID获取用户权限
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Permission/GetList/")]
        public async Task<APIResponse<List<PermissionModel>>> GetUserPermissionList([FromBody] GetMpUserByOpenUserIDParam param)
        {
            var result = new APIResponse<List<PermissionModel>>();
            if (string.IsNullOrWhiteSpace(param.OpenUserID) && string.IsNullOrWhiteSpace(param.UserToken))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            MpOpenUser ou;
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                //检查UserToken的正确性
                var checkResult = await authService.CheckMpToken(param.UserToken);
                if (checkResult.Code != (int)ClientCode.Success)
                {
                    return new APIResponse<List<PermissionModel>>
                    {
                        Code = checkResult.Code,
                        Message = checkResult.Message
                    };
                }
                ou = await mpoauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            }
            else
            {
                ou = await mpoauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            }
            if (ou == null)
            {
                return new APIResponse<List<PermissionModel>>
                {
                    Code = (int)ClientCode.UserIsNull,
                    Message = ClientCode.UserIsNull.Description()
                };
            }

            //获取用户权限
            var cmsUserDetail = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserDetailByID(ou.UserID);
            if (cmsUserDetail == null)
            {
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description();
                result.Data = null;
                return result;
            }
            var permissions = cmsUserDetail.PermissionList;
            if (param.SiteID.HasValue && param.SiteID.Value > 0)
            {
                permissions = cmsUserDetail.PermissionList.Where(x => x.SiteID == param.SiteID.Value).ToList();
            }
            result.Data = Mc.Util.ModelConverter.ConvertObject<List<PermissionsModel>, List<PermissionModel>>(permissions);
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

        #region 验证用户是否有权限

        /// <summary>
        /// 通过用户ID获取用户权限
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Permission/Check/")]
        public async Task<APIResponse<bool>> CheckUserPermission([FromBody] GetMpUserByOpenUserIDParam param)
        {
            var result = new APIResponse<bool>();
            if (string.IsNullOrWhiteSpace(param.OpenUserID) && string.IsNullOrWhiteSpace(param.UserToken))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }
            MpOpenUser ou;
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                //检查UserToken的正确性
                var checkResult = await authService.CheckMpToken(param.UserToken);
                if (checkResult.Code != (int)ClientCode.Success)
                {
                    return new APIResponse<bool>
                    {
                        Code = checkResult.Code,
                        Message = checkResult.Message
                    };
                }
                ou = await mpoauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            }
            else
            {
                ou = await mpoauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            }
            if (ou == null)
            {
                return new APIResponse<bool>
                {
                    Code = (int)ClientCode.UserIsNull,
                    Message = ClientCode.UserIsNull.Description()
                };
            }

            var siteId = param.SiteID.HasValue ? param.SiteID.Value : DefaultSiteID;
            var checkPermission = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.AppointHavePermission(ou.UserID, param.PermissionName, siteId);

            result.Data = checkPermission;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();

            return result;
        }

        #endregion

        #region 校验用户Token

        /// <summary>
        /// 获取用户信息接口[通过token]
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckToken/")]
        public async Task<APIResponse> CheckUser([FromBody] CheckUserParam param)
        {
            if (string.IsNullOrWhiteSpace(param.UserToken) && string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                return new APIResponse
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                return new APIResponse
                {
                    Code = (int)ClientCode.BasicInfoIsNull,
                    Message = ClientCode.BasicInfoIsNull.Description()
                };
            }
            MpOpenUser ou;
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                //检查UserToken的正确性
                var checkResult = await authService.CheckMpToken(param.UserToken);
                if (checkResult.Code != (int)ClientCode.Success)
                {
                    return new APIResponse
                    {
                        Code = checkResult.Code,
                        Message = checkResult.Message
                    };
                }
                ou = await mpoauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            }
            else
            {
                ou = await mpoauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            }
            if (ou == null)
            {
                return new APIResponse
                {
                    Code = (int)ClientCode.UserIsNull,
                    Message = ClientCode.UserIsNull.Description()
                };
            }

            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(ou.UserID);
            if (cmsUser == null)
            {
                return new APIResponse
                {
                    Code = (int)ClientCode.UserIsNull,
                    Message = ClientCode.UserIsNull.Description()
                };
            }
            return CheckUser(cmsUser);
        }
        #endregion

        private APIResponse CheckUser(CMSUserSModel cmsUser)
        {
            // 内部用户不走第三方校验
            var isInnerUser = cmsUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser || cmsUser.IdentityType == MPUserIdentity.Enum.CMSUserType.OperatingUser;
            var isInnerAuth = false;
            var mallId = cmsUser.MallIDList != null ? cmsUser.MallIDList.FirstOrDefault() : 0;
            var groupId = cmsUser.GroupIDList != null ? cmsUser.GroupIDList.FirstOrDefault() : 0;
            if (!isInnerUser)
            {
                isInnerAuth = CheckIsInnerAuth(mallId, groupId);
            }
            if (!isInnerUser && isInnerAuth)
            {
                var checkTicket = CheckThirdTicket(cmsUser.ID, mallId, groupId);
                if (!checkTicket)
                {
                    return new APIResponse
                    {
                        Code = (int)ClientCode.TokenExpired,
                        Message = ClientCode.TokenExpired.Description()
                    };
                }
                else
                {
                    return new APIResponse
                    {
                        Code = (int)ClientCode.Success
                    };
                }
            }
            else
            {
                var token = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.CheckUserToken(cmsUser.ID);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new APIResponse
                    {
                        Code = (int)ClientCode.TokenExpired,
                        Message = ClientCode.TokenExpired.Description()
                    };
                }
                else
                {
                    return new APIResponse
                    {
                        Code = (int)ClientCode.Success
                    };
                }
            }
        }

        #region 判断是否走第三方认证

        /// <summary>
        /// 判断是否走第三方认证
        /// </summary>
        /// <returns></returns>
        private bool CheckIsInnerAuth(long MallID, long GroupID)
        {
            var projectStatus = 0;
            using (var webClient = new WebClient())
            {
                try
                {
                    //判断是否开启第三方认证
                    var servieUrl = string.Format("{0}?mallID={1}&groupID={2}", WebConfig.Site_InnerAuthAPI + "Project/v1/Config/GetProjectStatus", MallID, GroupID);
                    var result = Encoding.UTF8.GetString(webClient.DownloadData(servieUrl));
                    int.TryParse(result, out projectStatus);
                }
                catch (Exception ex)
                {
                    //addlog
                    return false;
                }
            }
            return projectStatus == 1;
        }
        #endregion

        #region 校验第三方用户是否过期
        /// <summary>
        /// 校验第三方用户是否过期
        /// </summary>
        /// <returns></returns>
        private bool CheckThirdTicket(long cmsUserId, long mallId, long mallGroupId)
        {
            //验用户的Ticket
            var accout = string.Empty;
            using (var webClient = new WebClient())
            {
                //验签
                var url = string.Format("{0}?cmsUserID={1}&mallID={2}&groupID={3}", WebConfig.Site_InnerAuthAPI + "Project/v1/Config/CheckThirdTicket", cmsUserId, mallId, mallGroupId);
                accout = Encoding.UTF8.GetString(webClient.DownloadData(url));
                return !string.IsNullOrWhiteSpace(accout);
            }
        }
        #endregion
    }
}
