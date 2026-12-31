using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param;
using Mc.OpenPlatform.Service.Repository;
using Mc.OpenPlatform.Service.Repository.Basic;
using Mc.OpenPlatform.Service.Repository.OAuth;
using Mc.Util;
using MongoDB.Driver;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.OAuth
{
    /// <summary>
    /// 授权登陆服务
    /// </summary>
    public class OAuthService
    {
        #region 初始化Repository

        /// <summary>
        /// 开放平台关联用户信息-异步仓储
        /// </summary>
        private static OpenUserRepositoryAsync ouRepAsync
        {
            get { return RepositoryContainer.Resolve<OpenUserRepositoryAsync>(); }
        }
        /// <summary>
        /// 临时票据表-异步仓储
        /// </summary>
        private static AuthTempTicketRepository ticketRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthTempTicketRepository>(); }
        }
        private static DeveloperInfoRepositoryAsync devRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        private static AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
        }

        private static AppRepositoryAsync appRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<AppRepositoryAsync>();
            }
        }

        /// <summary>
        /// 权限表--异步仓储
        /// </summary>
        private AuthorityRepositoryAsync authRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 基础应用类型角色关联表--异步仓储
        /// </summary>
        private static BaseAppTypeOpenRoleRepositoryAsync batorRepAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeOpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用类型角色关联表--异步仓储
        /// </summary>
        private AppTypeOpenRoleRepositoryAsync atorRepAsync
        {
            get { return RepositoryContainer.Resolve<AppTypeOpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 角色权限关联表--异步仓储
        /// </summary>
        private OpenRoleAuthorityRepositoryAsync oraRepAsync
        {
            get { return RepositoryContainer.Resolve<OpenRoleAuthorityRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<OAuthService> _Lazy = new Lazy<OAuthService>(() => { return new OAuthService(); });
        public static OAuthService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private OAuthService() { }
        #endregion

        #region 新增用户

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<OpenUser> AddOpenUser(OpenUser entity)
        {
            entity.ID = entity.UserID.ToString() + ((int)entity.Type).ToString() + entity.ProjectID.ToString() + entity.DeveloperInfoID.ToString() + entity.ThirdPartySysTypeID;
            entity.CreateTime = DateTime.Now;
            return await ouRepAsync.Add(entity);
        }

        #endregion

        /// <summary>
        /// 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新赠的返回
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<GetOpenUserByCreateResponse> GetOpenUserByCreate(GetOpenUserByCreateParam request)
        {
            GetOpenUserByCreateResponse response = new GetOpenUserByCreateResponse();
            //获取SP_LAPP的用户
            var ouModel = await ouRepAsync.Get(request.UserID, request.TPSTID);
            if (ouModel == null)
            {
                var pcIDResponse = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(new Mall.Service.ContractModel.GetProjectConfigIDRequest() { MallID = request.MallID });
                if (pcIDResponse.Code != (int)ClientCode.Success || pcIDResponse.Data <= 0)
                {
                    response.Code = (int)ClientCode.ParamsError;
                    response.Message = ClientCode.ParamsError.Description();
                    return response;
                }
                //有效防止并发时重复添加数据（其实应该用唯一索引，但目前还没有）
                ouModel = await ouRepAsync.Get(request.UserID, request.TPSTID);
                if (ouModel == null)
                {
                    //若没有，则新增一条，并将该新增的用户信息返回
                    ouModel = new OpenUser()
                    {
                        ProjectID = pcIDResponse.Data,
                        ThirdPartySysTypeID = request.TPSTID,
                        Type = UserType.SP_Lapp,
                        UserID = request.UserID,
                        OpenUserID = Mc.Util.GUDIHelper.GetBy16()
                    };
                    ouModel = await AddOpenUser(ouModel);
                }
            }
            response.Data = ModelConverter.ConvertObject<OpenUser, GetOpenUserByCreateModel>(ouModel);
            return response;
        }

        /// <summary>
        /// 根据UserID + ProjectID + UserType.SP_Lapp（默认） + DevID 获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新增的信息返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOpenUserByDevIDResponse> GetOpenUserByDevID(GetOpenUserByDevIDParam request)
        {
            GetOpenUserByDevIDResponse response = new GetOpenUserByDevIDResponse();
            //根据MallID获取其对应的ProjectID
            var pcIDResponse = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(new Mall.Service.ContractModel.GetProjectConfigIDRequest() { MallID = request.MallID });
            if (pcIDResponse.Code != (int)ClientCode.Success || pcIDResponse.Data <= 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            //验证DevID是否存在且可用
            var devExists = await devRepAsync.ExistsByID(request.DevID);
            if (!devExists)
            {
                response.Code = (int)ClientCode.DeveloperNotExists;
                response.Message = ClientCode.DeveloperNotExists.Description();
                return response;
            }
            //获取SP_LAPP的用户
            var ouModel = await ouRepAsync.GetByDevID(request.UserID, request.DevID);
            //OpenUser存在且ProjectID与当前不一致，则返回错误提示
            if (ouModel != null && ouModel.ProjectID != pcIDResponse.Data)
            {
                response.Code = (int)ClientCode.UserPorjectIDDisagree;
                response.Message = ClientCode.UserPorjectIDDisagree.Description();
                return response;
            }
            if (ouModel == null)
            {
                //若没有，则新增一条，并将该新增的用户信息返回
                ouModel = new OpenUser()
                {
                    CreateTime = DateTime.Now,
                    ProjectID = pcIDResponse.Data,
                    DeveloperInfoID = request.DevID,
                    Type = UserType.SP_Lapp,
                    UserID = request.UserID,
                    OpenUserID = Mc.Util.GUDIHelper.GetBy16()
                };
                ouModel = await AddOpenUser(ouModel);
            }
            response.Data = ModelConverter.ConvertObject<OpenUser, GetOpenUserByDevIDModel>(ouModel);
            return response;
        }

        /// <summary>
        /// OpenUserID + ProjectID + UserType.SP_Lapp（默认） + DevID 获取其对应的User
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserByOpenUIDResponse> GetUserByOpenUID(GetUserByOpenUIDParam request)
        {
            var response = new GetUserByOpenUIDResponse();
            //根据MallID获取其对应的ProjectID
            var pcIDResponse = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(new Mall.Service.ContractModel.GetProjectConfigIDRequest() { MallID = request.MallID });
            if (pcIDResponse.Code != (int)ClientCode.Success || pcIDResponse.Data <= 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            //验证DevID是否存在且可用
            var devExists = await devRepAsync.ExistsByID(request.DevID);
            if (!devExists)
            {
                response.Code = (int)ClientCode.DeveloperNotExists;
                response.Message = ClientCode.DeveloperNotExists.Description();
                return response;
            }
            //获取SP_LAPP的用户
            var ouModel = await ouRepAsync.GetByOpenUID(request.OpenUID, request.DevID);
            if (ouModel == null)
            {
                response.Code = (int)ClientCode.UserNotExistInOpenPlatform;
                response.Message = ClientCode.UserNotExistInOpenPlatform.Description();
                return response;
            }
            //OpenUser存在且ProjectID与当前不一致，则返回错误提示
            if (ouModel != null && ouModel.ProjectID != pcIDResponse.Data)
            {
                response.Code = (int)ClientCode.UserPorjectIDDisagree;
                response.Message = ClientCode.UserPorjectIDDisagree.Description();
                return response;
            }

            response.Data = new GetUserByOpenUIDModel()
            {
                UserID = ouModel.UserID
            };

            return response;
        }

        #region 获取应用相关基本信息
        /// <summary>
        /// 根据PublicKey来获取对应的应用信息
        /// 前提是该应用以及对应的密钥正常可用
        /// 注：经与范哥及懿哥确认，目前一条密钥仅对应一个AppID，以后也不会对应多个
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAppByPubKeyResponse> GetAppByPubKey(GetAppByPubKeyParam request)
        {
            GetAppByPubKeyResponse response = new GetAppByPubKeyResponse();

            #region 基础数据获取及验证
            //通过公钥查询应用信息
            var appkey = await appKeyRepAsync.GetByPublicKey(request.PublicKey);
            if (appkey == null)
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }

            //判断此公钥是否为临时公钥，且是否已经过期
            if (appkey.IsTemporary && appkey.AnnulTime > DateTime.Now)
            {
                response.Code = (int)ClientCode.PublicKeyExpired;
                response.Message = ClientCode.PublicKeyExpired.Description();
                return response;
            }

            //通过应用ID查询应用信息
            var app = await appRepAsync.GetByAppID(appkey.AppIDList[0]);
            if (app == null)
            {
                response.Code = (int)ClientCode.AppNotExistent;
                response.Message = ClientCode.AppNotExistent.Description();
                return response;
            }

            if (appkey.DeveloperInfoID != app.DeveloperInfoID)
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }

            //判断是否为临时应用
            if (!app.IsPerpetual)
            {
                //判断应用是否开始
                if (app.BeginTime > DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppNotStart;
                    response.Message = ClientCode.AppNotStart.Description();
                    return response;
                }

                //判断应用是否过期
                if (app.EndTime < DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppExpired;
                    response.Message = ClientCode.AppExpired.Description();
                    return response;
                }
            }

            //通过开发者ID查询开发者信息
            var di = await devRepAsync.GetAsync(x => x.ID == app.DeveloperInfoID, y => new { y.ID, y.State, y.Name, y.DisableOutputAddress, y.DisableOutputEmail, y.DisableOutputMobile, y.DisableOutputPlateNumber, y.DisableOutputQQ, y.DisableOutputWXID, y.IsCheckSensitiveInfo });
            if (di == null || di.State != Mall.Enum.Status.Normal)
            {
                response.Code = (int)ClientCode.DeveloperFreezed;
                response.Message = ClientCode.DeveloperFreezed.Description();
                return response;
            }
            #endregion

            #region 权限管控
            //通过接口名称查询接口权限
            var auth = await authRepAsync.GetByAPIName(request.ApiName);
            if (auth == null)
            {
                response.Code = (int)ClientCode.APINotExistent;
                response.Message = ClientCode.APINotExistent.Description();
                return response;
            }

            //角色ID
            //long openRoleID = 0;
            var openRoleIDList = new List<long>();
            //判断使用的是基础应用类型还是自定义应用类型
            if (app.IsBaseType == true)
            {
                //获取应用类型与角色关联数据
                var batorList = await batorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (batorList == null || batorList.Count == 0)
                {
                    response.Code = (int)ClientCode.Error;
                    response.Message = "应用类型与角色关联数据不存在";
                    return response;
                }
                openRoleIDList = batorList.Select(r => r.OpenRoleID).ToList();
            }
            else
            {
                //获取应用类型与角色关联数据
                var atorList = await atorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (atorList == null || atorList.Count == 0)
                {
                    response.Code = (int)ClientCode.Error;
                    response.Message = "应用类型与角色关联数据不存在";
                    return response;
                }
                openRoleIDList = atorList.Select(r => r.OpenRoleID).ToList();
            }

            //获取角色与权限关联数据
            var ora = await oraRepAsync.GetByRoleIDAndAuthID(openRoleIDList, auth.ID);
            if (ora == null)
            {
                response.Code = (int)ClientCode.NotPermission;
                response.Message = ClientCode.NotPermission.Description();
                return response;
            }
            #endregion

            #region 结果拼接
            response.Data = new GetAppByPubKeyModel();
            response.Data.PrivateKey = appkey.PrivateKey;
            response.Data.PublicKey = request.PublicKey;
            response.Data.MallID = app.MallID;
            response.Data.DevID = di.ID;
            response.Data.DevName = di.Name;
            response.Data.AppID = app.ID;
            response.Data.ProjectID = appkey.ProjectID;
            #endregion

            return response;
        }
        #endregion



        #region 小程序授权登录接口服务
        /// <summary>
        ///检查接口权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckAPIAuthorityResponse> CheckAPIAuthority(CheckAPIAuthorityParam request)
        {
            CheckAPIAuthorityResponse response = new CheckAPIAuthorityResponse();

            #region 基础数据获取及验证
            //通过公钥查询应用信息
            var appkey = await appKeyRepAsync.GetByPublicKey(request.PublicKey);
            if (appkey == null)
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }
            //判断应用与公钥是否匹配
            if (!appkey.AppIDList.Contains(request.AppID))
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }
            //判断此公钥是否为临时公钥，且是否已经过期
            if (appkey.IsTemporary && appkey.AnnulTime > DateTime.Now)
            {
                response.Code = (int)ClientCode.PublicKeyExpired;
                response.Message = ClientCode.PublicKeyExpired.Description();
                return response;
            }

            //通过应用ID查询应用信息
            var app = await appRepAsync.GetByAppID(appkey.AppIDList[0]);
            if (app == null)
            {
                response.Code = (int)ClientCode.AppNotExistent;
                response.Message = ClientCode.AppNotExistent.Description();
                return response;
            }

            if (appkey.DeveloperInfoID != app.DeveloperInfoID)
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }

            //判断是否为临时应用
            if (!app.IsPerpetual)
            {
                //判断应用是否开始
                if (app.BeginTime > DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppNotStart;
                    response.Message = ClientCode.AppNotStart.Description();
                    return response;
                }

                //判断应用是否过期
                if (app.EndTime < DateTime.Now)
                {
                    response.Code = (int)ClientCode.AppExpired;
                    response.Message = ClientCode.AppExpired.Description();
                    return response;
                }
            }

            //通过开发者ID查询开发者信息
            var di = await devRepAsync.GetAsync(x => x.ID == app.DeveloperInfoID, y => new { y.ID, y.State, y.Name, y.DisableOutputAddress, y.DisableOutputEmail, y.DisableOutputMobile, y.DisableOutputPlateNumber, y.DisableOutputQQ, y.DisableOutputWXID, y.IsCheckSensitiveInfo });
            if (di == null || di.State != Mall.Enum.Status.Normal)
            {
                response.Code = (int)ClientCode.DeveloperFreezed;
                response.Message = ClientCode.DeveloperFreezed.Description();
                return response;
            }
            #endregion

            #region 权限管控
            //通过接口名称查询接口权限
            var auth = await authRepAsync.GetByAPIName(request.APIName);
            if (auth == null)
            {
                response.Code = (int)ClientCode.APINotExistent;
                response.Message = ClientCode.APINotExistent.Description();
                return response;
            }

            //角色ID
            //long openRoleID = 0;
            var openRoleIDList = new List<long>();
            //判断使用的是基础应用类型还是自定义应用类型
            if (app.IsBaseType == true)
            {
                //获取应用类型与角色关联数据
                var batorList = await batorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (batorList == null || batorList.Count == 0)
                {
                    response.Code = (int)ClientCode.Error;
                    response.Message = "应用类型与角色关联数据不存在";
                    return response;
                }
                openRoleIDList = batorList.Select(r => r.OpenRoleID).ToList();
            }
            else
            {
                //获取应用类型与角色关联数据
                var atorList = await atorRepAsync.GetListByAppTypeID(app.AppTypeID);
                if (atorList == null || atorList.Count == 0)
                {
                    response.Code = (int)ClientCode.Error;
                    response.Message = "应用类型与角色关联数据不存在";
                    return response;
                }
                openRoleIDList = atorList.Select(r => r.OpenRoleID).ToList();
            }

            //获取角色与权限关联数据
            var ora = await oraRepAsync.GetByRoleIDAndAuthID(openRoleIDList, auth.ID);
            if (ora == null)
            {
                response.Code = (int)ClientCode.NotPermission;
                response.Message = ClientCode.NotPermission.Description();
                return response;
            }
            #endregion

            #region 结果拼接
            response.Data = new CheckAPIAuthorityModel();
            response.Data.PrivateKey = appkey.PrivateKey;
            response.Data.PublicKey = appkey.PublicKey;
            response.Data.MallID = app.MallID;
            response.Data.DevID = di.ID;
            response.Data.DevName = di.Name;
            response.Data.DevLogo = app.Logo;
            response.Data.AppID = app.ID;
            response.Data.AppName = app.Name;
            response.Data.ProjectID = appkey.ProjectID;
            response.Data.IsCheckSensitiveInfo = di.IsCheckSensitiveInfo;
            response.Data.DisableOutputWXID = di.DisableOutputWXID;
            response.Data.DisableOutputQQ = di.DisableOutputQQ;
            response.Data.DisableOutputPlateNumber = di.DisableOutputPlateNumber;
            response.Data.DisableOutputMobile = di.DisableOutputMobile;
            response.Data.DisableOutputEmail = di.DisableOutputEmail;
            response.Data.DisableOutputAddress = di.DisableOutputAddress;
            response.Code = (int)ClientCode.Success;
            #endregion

            return response;
        }
        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
        /// 如果用户不存在，则新增一条，同时新增Ticket返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAuthTempTicketResponse> GetTicketByDevID(GetTicketByDevIDParam request)
        {
            GetAuthTempTicketResponse response = new GetAuthTempTicketResponse();

            //根据MallID获取其对应的ProjectID
            var pcIDResponse = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(new Mall.Service.ContractModel.GetProjectConfigIDRequest() { MallID = request.MallID });
            if (pcIDResponse.Code != (int)ClientCode.Success || pcIDResponse.Data <= 0)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description()+":未找到相关项目ID";
                return response;
            }
            //验证DevID是否存在且可用
            var devExists = await devRepAsync.ExistsByID(request.DevID);
            if (!devExists)
            {
                response.Code = (int)ClientCode.DeveloperNotExists;
                response.Message = ClientCode.DeveloperNotExists.Description();
                return response;
            }
            //获取SP_LAPP的用户
            var ouModel = await ouRepAsync.GetByDevID(request.UserID, request.DevID,pcIDResponse.Data);
            if (ouModel == null)
            {
                ouModel = new OpenUser()
                {
                    CreateTime = DateTime.Now,
                    ProjectID = pcIDResponse.Data,
                    DeveloperInfoID = request.DevID,
                    Type = UserType.SP_Lapp,
                    UserID = request.UserID,
                    OpenUserID = Mc.Util.GUDIHelper.GetBy16()
                };
                ouModel = await AddOpenUser(ouModel);
            }

            #region 创建Ticket
            var oatt = new OAuthTempTicket();
            oatt.CreateTime = DateTime.Now;
            oatt.ProjectID = ouModel.ProjectID;
            oatt.Ticket = Mc.Util.GUDIHelper.GetBy16();
            oatt.Type = UserType.SP_Lapp;
            oatt.UpdateTime = oatt.CreateTime;
            oatt.UserID = request.UserID;
            oatt.DeveloperInfoID = request.DevID;
            oatt.ID = oatt.Ticket + oatt.UserID.ToString();
            await ticketRepAsync.InsertAsync(oatt);
            #endregion

            response.Data = new GetAuthTempTicketModel
            {
                UserID = request.UserID,
                OpenUserID = ouModel.OpenUserID,
                Ticket = oatt.Ticket
            };

            return response;
        }

        /// <summary>
        /// 检查用户是否已进行过授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckUserAuthorityResponse> CheckIsUserAuthored(GetTicketByDevIDParam request)
        {
            CheckUserAuthorityResponse response = new CheckUserAuthorityResponse();

            //根据MallID获取其对应的ProjectID
            var pcIDResponse = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(new Mall.Service.ContractModel.GetProjectConfigIDRequest() { MallID = request.MallID });
            if (pcIDResponse.Code != (int)ClientCode.Success || pcIDResponse.Data <= 0)
            {
                response.Code = (int)ClientCode.DataIsNull;
                response.Message = ClientCode.DataIsNull.Description() + ":未找到相关项目ID";
                return response;
            }
            //验证DevID是否存在且可用
            var devExists = await devRepAsync.ExistsByID(request.DevID);
            if (!devExists)
            {
                response.Code = (int)ClientCode.DeveloperNotExists;
                response.Message = ClientCode.DeveloperNotExists.Description();
                return response;
            }
            response.Data = new CheckUserAuthorityModel { MallID = request.MallID, UserID = request.UserID, DevID = request.DevID };
            //获取SP_LAPP的用户
            var ouModel = await ouRepAsync.GetByDevID(request.UserID, request.DevID, pcIDResponse.Data);
            if (ouModel == null)
            {
                response.Data.IsAuth = false;
                return response;
            }
           
            response.Data.IsAuth = true;
            return response;
        }

        #endregion


    }
}
