using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity;
using Mc.OpenPlatform.Service.Repository;
using Mc.OpenPlatform.Service.Repository.Basic;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Identity
{
    /// <summary>
    /// 
    /// </summary>
    public class IdentityService
    {
        #region 初始化

        /// <summary>
        /// 应用--异步仓储
        /// </summary>
        private AppRepositoryAsync appRepAsync
        {
            get { return RepositoryContainer.Resolve<AppRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者信息--异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync diRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 权限表--异步仓储
        /// </summary>
        private AuthorityRepositoryAsync authRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 应用密钥--异步仓储
        /// </summary>
        private AppKeyRepositoryAsync appKeyRepAsync
        {
            get { return RepositoryContainer.Resolve<AppKeyRepositoryAsync>(); }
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

        /// <summary>
        /// 基础应用类型角色关联表--异步仓储
        /// </summary>
        private static BaseAppTypeOpenRoleRepositoryAsync batorRepAsync
        {
            get { return RepositoryContainer.Resolve<BaseAppTypeOpenRoleRepositoryAsync>(); }
        }

        /// <summary>
        /// 接口日志-异步仓储
        /// </summary>
        private APILogRepositoryAsync apiLogRepAsync
        {
            get { return RepositoryContainer.Resolve<APILogRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<IdentityService> _Lazy = new Lazy<IdentityService>(() => { return new IdentityService(); });
        public static IdentityService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private const string HOSTNAME = "OpenService";

        private IdentityService()
        {

        }
        #endregion

        /// <summary>
        /// 认证&鉴权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CheckOpenAuthResponse> CheckOpenAuth(CheckOpenAuthParam request)
        {
            var response = new CheckOpenAuthResponse();
            var config = new CheckAPIAuthority();

            #region 基本判断
            if (request == null)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            if (string.IsNullOrEmpty(request.AppID) || string.IsNullOrEmpty(request.PublicKey) ||
               string.IsNullOrEmpty(request.APIName) || string.IsNullOrEmpty(request.TimeStamp) ||
               string.IsNullOrEmpty(request.Sign) || string.IsNullOrEmpty(request.Host))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            #endregion


            //获取去除版本号的接口名称
            var apiName = Regex.Replace(request.APIName.ToLower(), @"[/v]\d[/]", "");
            apiName = apiName.Substring(apiName.Length - 1, 1) == "/" ? apiName : apiName + "/";
            switch (apiName)
            {
                default:
                    #region 接口权限验证

                    var checkResult = await CheckAPIAuthority(request.AppID, request.PublicKey, apiName, request.MallID);
                    if (checkResult.Code != 1)
                    {
                        #region 新增返回日志
                        await AddLog(request, checkResult);
                        #endregion

                        response.Code = checkResult.Code;
                        response.Message = checkResult.Message;

                        return response;
                    }

                    checkResult.Data.Mc_LogTraceID = request.TraceID;
                    checkResult.Data.APIName = request.APIName;
                    config = checkResult.Data;

                    #endregion

                    #region 验证签名字符串

                    var encryptString = "{publicKey:" + request.PublicKey + ",timeStamp:" + request.TimeStamp + ",data:" + request.JsonData + ",privateKey:" + config.PrivateKey + "}";
                    var checkSing = Mc.Web.Util.EncryptHelper.MD5EncryptTo16V2(encryptString);
                    // 签名校验---------------------------------------------------------------------------------------------------------------------------------------------
                    if (!checkSing.Equals(request.Sign))
                    {
                        #region 新增返回日志
                        await AddLog(request, checkResult);
                        #endregion

                        response.Code = (int)ClientCode.SignError;
                        response.Message = ClientCode.SignError.Description();

                        return response;
                    }

                    #endregion
                    break;
            }

            //Success
            response.Code = (int)ClientCode.Success;
            response.Message = ClientCode.Success.Description();
            response.Data = config;

            return response;
        }

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="param"></param>
        /// <param name="checkResult"></param>
        /// <returns></returns>
        private async Task AddLog(CheckOpenAuthParam param, ResponseModel<CheckAPIAuthority> checkResult)
        {
            var apiLog_Return = new Entity.Log.APILog();
            apiLog_Return.APIName = param.APIName;
            apiLog_Return.AppID = param.AppID;
            apiLog_Return.PublicKey = param.PublicKey;
            apiLog_Return.TimeStamp = param.TimeStamp;
            apiLog_Return.Sign = param.Sign;
            apiLog_Return.TraceID = param.TraceID;
            apiLog_Return.Context = Newtonsoft.Json.JsonConvert.SerializeObject(checkResult);
            apiLog_Return.RequestHost = param.Host;
            apiLog_Return.ClientName = param.ClientName;
            apiLog_Return.HostName = HOSTNAME;
            AddLogKafka(apiLog_Return);
            await apiLogRepAsync.Add(apiLog_Return);
        }

        /// <summary>
        /// 记录kafka日志
        /// </summary>
        private void AddLogKafka(Entity.Log.APILog log)
        {
            log.Time = DateTime.Now;

            try
            {
                //写入Kafka,此处为webconfig中的broker的name值
                var connection = Raven.Message.Kafka.Client.GetConnection("OpenPlateformKafka");

                if (connection != null)
                {
                    //产生消息并不接收回应消息,传入topic name 值
                    connection.Producer.ProduceAndForget("OpenApiLog", Newtonsoft.Json.JsonConvert.SerializeObject(log));
                }
            }
            catch (Exception)
            {

            }
        }

        #region 检查接口权限

        /// <summary>
        /// 检查接口权限
        /// </summary>
        /// <param name="AppID">应用ID</param>
        /// <param name="PublicKey">公钥</param>
        /// <param name="APIName">接口名称(例：/coupon/getCoupon)</param>
        /// <returns>成功则返回私钥</returns>
        public async Task<CheckOpenAuthResponse> CheckAPIAuthority(string AppID, string PublicKey, string APIName, string mallId)
        {
            var response = new CheckOpenAuthResponse();

            //通过公钥查询应用信息
            var appkey = await appKeyRepAsync.GetByPublicKey(PublicKey);
            if (appkey == null)
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }

            //判断应用与公钥是否匹配
            if (!appkey.AppIDList.Contains(AppID))
            {
                response.Code = (int)ClientCode.PublicKeyError;
                response.Message = ClientCode.PublicKeyError.Description();
                return response;
            }

            //判断此公钥是否为零时公钥，且是否已经过期
            if (appkey.IsTemporary && appkey.AnnulTime > DateTime.Now)
            {
                response.Code = (int)ClientCode.PublicKeyExpired;
                response.Message = ClientCode.PublicKeyExpired.Description();
                return response;
            }

            //通过应用ID查询应用信息
            var app = await appRepAsync.GetByAppID(AppID);
            if (app == null || app.State != Mc.Mall.Enum.Status.Normal)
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
            var di = await diRepAsync.GetAsync(x => x.ID == app.DeveloperInfoID, y => new { y.ID, y.State, y.Name, y.DisableOutputAddress, y.DisableOutputEmail, y.DisableOutputMobile, y.DisableOutputPlateNumber, y.DisableOutputQQ, y.DisableOutputWXID, y.IsCheckSensitiveInfo });
            if (di == null || di.State != Mc.Mall.Enum.Status.Normal)
            {
                response.Code = (int)ClientCode.DeveloperFreezed;
                response.Message = ClientCode.DeveloperFreezed.Description();
                return response;
            }

            //通过接口名称查询接口权限
            var auth = await authRepAsync.GetByAPIName(APIName);
            if (auth == null)
            {
                response.Code = (int)ClientCode.APINotExistent;
                response.Message = ClientCode.APINotExistent.Description();
                return response;
            }

            //角色ID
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

            //检验传入的商场ID商场
            var checkMall = CheckMallID(app, mallId);
            if (checkMall.Code != 1)
            {
                response.Code = checkMall.Code;
                response.Message = checkMall.Message;
                return response;
            }

            response.Data = new CheckAPIAuthority();
            response.Data.PrivateKey = appkey.PrivateKey;
            response.Data.PublicKey = PublicKey;
            response.Data.MallID = app.MallID;
            response.Data.MallGroupID = app.MallGroupID.HasValue ? app.MallGroupID.Value : 0;
            response.Data.DevID = di.ID;
            response.Data.DevName = di.Name;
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
            response.Data.IsRedirect = auth.IsRedirect;//是否重定向到接口配置

            response.Code = (int)ClientCode.Success;

            return response;
        }

        #endregion

        #region 检验商场权限
        /// <summary>
        /// 检验商场权限
        /// </summary>
        /// <param name="app"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public CheckOpenAuthResponse CheckMallID(Entity.App app, string mallId)
        {
            var defaultMallId = -1000;
            var result = new CheckOpenAuthResponse { Code = 1 };
            if (app.OrgType == 2)
            {
                //商场应用直接过
                return result;
            }
            if (string.IsNullOrWhiteSpace(mallId))
            {
                //商场ID未传，直接过，值赋予-1000，防止业务接口有商场为0的数据，暂不考虑商场ID未传的情况
                app.MallID = defaultMallId;
                return result;
            }
            long mallIdValue;
            if (!long.TryParse(mallId, out mallIdValue))
            {
                //商场ID格式不正确
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "请传入正确格式的商场ID";
                return result;
            }

            long? mallGroupID = null;
            try
            {
                var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest { MallID = mallIdValue });
                if (mallInfo.Code != 1 || mallInfo.Data == null)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "商场信息不存在";
                    return result;
                }
                mallGroupID = mallInfo.Data.GroupID;
            }
            catch { }

            if (app.MallIDList != null && app.MallIDList.Count > 0)
            {
                if (!app.MallIDList.Contains(mallIdValue))
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "无权操作该商场";
                    return result;
                }
            }
            else
            {
                if (app.OrgType == 1 && mallGroupID != app.MallGroupID)
                {
                    result.Code = (int)ClientCode.ParamsError;
                    result.Message = "无权操作该商场";
                    return result;
                }
            }
            app.MallID = mallIdValue;
            return result;

        }
        #endregion

    }

}
