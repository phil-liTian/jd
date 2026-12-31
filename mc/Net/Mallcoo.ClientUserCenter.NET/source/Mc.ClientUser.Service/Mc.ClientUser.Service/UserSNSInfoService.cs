
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// SNS用户
    /// </summary>
    public class UserSNSInfoService
    {
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static WxUserInfoRepo wxUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxUserInfoRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static MallCardSettingRepo mallcardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        
        private static WXOpenidAndMimiRepo wXOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static DouyinUserSNSInfoRepo douyinUserSnsInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
            }
        }
        private static readonly DouyinMemberCardConfigRepo douyinMemberCardConfigRepo = RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();
        /// <summary>
        /// 微信关注
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> WxSubscribe(WxSubRequest request)
        {
            ResponseModel res = new ResponseModel();
            var wxuserinfo = await wxUserInfoRepo.GetAsync(t => t.MallID == request.MallID && t.Openid == request.Openid);
            if (wxuserinfo != null)
            {
                wxuserinfo.City = request.City;
                wxuserinfo.Country = request.Country;
                wxuserinfo.Groupid = request.Groupid;
                wxuserinfo.Headimgurl = request.Headimgurl;
                wxuserinfo.Language = request.Language;
                wxuserinfo.MallID = request.MallID;
                wxuserinfo.NickName = request.NickName;
                wxuserinfo.Openid = request.Openid;
                wxuserinfo.Province = request.Province;
                wxuserinfo.Remark = request.Remark;
                wxuserinfo.Sex = request.Sex;
                wxuserinfo.Subscribe = request.Subscribe;
                wxuserinfo.Subscribe_timestamp = request.Subscribe_time;

                var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                wxuserinfo.Subscribe_time = start.AddSeconds(request.Subscribe_time);

                wxuserinfo.Unionid = request.Unionid;
                wxuserinfo.UpdateTime = DateTime.Now;
                await wxUserInfoRepo.UpdateOneAsync(t => t.MallID == request.MallID && t.ID == wxuserinfo.ID, wxuserinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                wxuserinfo = new WXUserInfo();
                wxuserinfo.City = request.City;
                wxuserinfo.Country = request.Country;
                wxuserinfo.Groupid = request.Groupid;
                wxuserinfo.Headimgurl = request.Headimgurl;
                wxuserinfo.Language = request.Language;
                wxuserinfo.MallID = request.MallID;
                wxuserinfo.NickName = request.NickName;
                wxuserinfo.Openid = request.Openid;
                wxuserinfo.Province = request.Province;
                wxuserinfo.Remark = request.Remark;
                wxuserinfo.Sex = request.Sex;
                wxuserinfo.Subscribe = request.Subscribe;
                wxuserinfo.Subscribe_timestamp = request.Subscribe_time;
                var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                wxuserinfo.Subscribe_time = start.AddSeconds(request.Subscribe_time);
                wxuserinfo.Unionid = request.Unionid;
                await wxUserInfoRepo.InsertAsync(wxuserinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            }
            return res;
        }
        /// <summary>
        /// 微信取消关注
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> CancleWxSub(CancleWxSubRequest request)
        {
            ResponseModel res = new ResponseModel();

            await wxUserInfoRepo.UpdateManyAsync(t => t.Openid == request.Openid, WxUserInfoRepo.Update.Set("Subscribe", 0).Set("CancleSubscribe_time", DateTime.Now).Set("UpdateTime", DateTime.Now));
            var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.Openid && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
            try
            {
                ClientUser.MQ.Model.MQWXSubscribe mqWXSub = new ClientUser.MQ.Model.MQWXSubscribe()
                {
                    MallID = request.MallID,
                    UserID = usersns != null ? usersns.UserID : 0,
                    OpenID = request.Openid,
                    IsSubscribe = false,
                    IsFirstSubscribe = false,
                    CreateTime = DateTime.Now
                };
                WXSubscribePub.Pub(mqWXSub);
                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqWXSub), "user.wxsubscribe", "user");
            }
            catch (Exception)
            {

            }
            //var wxuserinfo = await wxUserInfoRepo.GetAsync(t => t.MallID == request.MallID && t.Openid == request.Openid);
            //if (wxuserinfo != null)
            //{
            //    await wxUserInfoRepo.UpdateOneAsync(t => t.ID == wxuserinfo.ID, WxUserInfoRepo.Update.Set("Subscribe", 0).Set("CancleSubscribe_time", DateTime.Now).Set("UpdateTime", DateTime.Now));
            //    res.Message = "success";
            //}
            //else
            //{
            //    res.Code = CodeEnum.Fail.GetValue();
            //    res.Message = "微信信息不存在";
            //}

            return res;
        }
        /// <summary>
        /// 微信用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetWxUserInfoResponse> GetWxUserInfo(GetWxUserInfoRequest request)
        {
            GetWxUserInfoResponse res = new GetWxUserInfoResponse();
            if (request == null || request.MallID == 0 || (request.UserID == 0 && string.IsNullOrEmpty(request.OpenID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            WXUserInfo wxuserinfo = null;
            UserSNSInfo usersnsinfo = null;
            string oauthID = "";
            if (!string.IsNullOrEmpty(request.OpenID))
            {
                oauthID = request.OpenID;
                wxuserinfo = await wxUserInfoRepo.GetAsync(t => t.MallID == request.MallID && t.Openid == request.OpenID);
            }
            else if (request.UserID != 0)
            {
                usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin);
                if (usersnsinfo != null)
                {
                    oauthID = usersnsinfo.OauthID;
                    wxuserinfo = await wxUserInfoRepo.GetAsync(t => t.MallID == request.MallID && t.Openid == usersnsinfo.OauthID);
                }
            }

            if (wxuserinfo == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "数据不存在";
                return res;
            }
            else
            {
                res.Data = new WxUserInfoModel()
                {
                    MallID = wxuserinfo.MallID,
                    CancleSubscribe_time = wxuserinfo.CancleSubscribe_time,
                    ISSubscribe = wxuserinfo.Subscribe == 0 ? false : true,
                    NickName = wxuserinfo.NickName,
                    Openid = wxuserinfo.Openid,
                    Sex = wxuserinfo.Sex,
                    Subscribe_time = wxuserinfo.Subscribe_time,
                    Unionid=wxuserinfo.Unionid
                };
            }
            return res;
        }

        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> GroupLoginWX(GroupLoginWXRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.OauthID) || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardSetting不存在";
                return res;
            }
            var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OauthID, SNSType.WeiXin, appID: request.AppID);
            //获取微信用户信息
            var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OauthID, user, (request.IsSubscribe ? 1 : 0), isThirdCRM: mallcardsetting.IsThirdCRM);
            return res;

        }

        /// <summary>
        /// 获取 SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserSNSInfoResponse> GetUserSNSInfo(GetUserSNSInfoRequest request)
        {
            GetUserSNSInfoResponse res = new GetUserSNSInfoResponse();
            res.Data = new UserSNSInfoCModel();
            if (request == null || request.MallID <= 0 || (request.UserID <= 0 && string.IsNullOrEmpty(request.OpenID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            UserSNSInfo userSNSinfo = new UserSNSInfo();
            if (request.SNSType.HasValue)
            {
                if (request.UserID != 0 && request.SNSType != SNSType.WeChatMiniProgram)
                {
                    userSNSinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Status.Normal && t.SNSEnum == request.SNSType.Value);
                }
                else if (!string.IsNullOrEmpty(request.OpenID))
                {
                    userSNSinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Status.Normal && t.SNSEnum == request.SNSType.Value);
                }
            }
            else
            {
                userSNSinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
            }
            //var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID&&t.UserID==request.UserID&&t.Status==Status.Normal);
            if (userSNSinfo != null)
            {
                res.Data.MallID = userSNSinfo.MallID;
                res.Data.UserID = userSNSinfo.UserID;
                res.Data.OpenID = userSNSinfo.OauthID;
                res.Data.APPID = userSNSinfo.APPID;
                res.Data.SNSEnum = userSNSinfo.SNSEnum;
                if (request.SNSType == SNSType.WeiXin)
                {
                    WXOpenidAndMimi wxmini = null;
                    if (request.IsSelDescMiniOpenID)
                    {
                        wxmini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.OpenID == userSNSinfo.OauthID && t.Status == Status.Normal, sortExp: t => t.CreateTime, sortType: SortType.Descending);
                    }
                    else
                    {
                        wxmini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.OpenID == userSNSinfo.OauthID && t.Status == Status.Normal);
                    }

                    if (wxmini != null)
                    {
                        res.Data.WxMiniOpenID = wxmini.MiniOpenID; //
                        res.Data.WxMiniAppID = wxmini.AppID;
                    }
                }
                //res.Data.OpenID = userSNSinfo.OauthID;
                //res.Data = ModelConverter.ConvertObject<Mc.ClientUser.Entity.UserSNSInfo, UserSNSInfoCModel>(userSNSinfo);
            }

            return res;
        }

        /// <summary>
        /// 批量获取SNS用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchUserSNSInfoResponse> GetBatchUserSNSInfo(GetBatchUserSNSInfoRequest request)
        {
            GetBatchUserSNSInfoResponse res = new GetBatchUserSNSInfoResponse();
            res.Data = new List<UserSNSInfoCModel>();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var list = await userSNSInfoRepo.GetBatchList(request.UserIDList, request.MallID, request.SNSType, request.Status);
            if (list != null && list.Count > 0)
            {
                list.ForEach(t => res.Data.Add(new UserSNSInfoCModel()
                {
                    MallID = t.MallID,
                    UserID = t.UserID,
                    OpenID = t.OauthID,
                    APPID = t.APPID,
                    SNSEnum = t.SNSEnum
                }));
                //res.Data = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.UserSNSInfo>, List<UserSNSInfoCModel>>(list);
            }

            return res;
        }
        /// <summary>
        /// 查询用户多商场SNS用户信息
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public static async Task<GetUserSNSInfoByMallIDResponse> GetUserSNSInfoByMallID(GetUserSNSInfoByMallIDRequest request)
        {
            GetUserSNSInfoByMallIDResponse res = new GetUserSNSInfoByMallIDResponse();
            res.Data = new List<UserSNSInfoCModel>();
            if (request == null || request.UID == 0 || request.MallIDList == null || request.MallIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var list = await userSNSInfoRepo.GetBatchByMallIDList(request.MallIDList, request.UID, request.SNSType, Status.Normal);
            if (list != null && list.Count > 0)
            {
                list.ForEach(t => res.Data.Add(new UserSNSInfoCModel()
                {
                    MallID = t.MallID,
                    UserID = t.UserID,
                    OpenID = t.OauthID,
                    APPID = t.APPID,
                    SNSEnum = t.SNSEnum
                }));
                //res.Data = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.UserSNSInfo>, List<UserSNSInfoCModel>>(list);
            }

            return res;
        }

        /// <summary>
        /// 获取SNS用户OpenID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetNewUserSNSInfoResponse> GetNewUserSNSInfo(GetNewUserSNSInfoRequest request)
        {
            GetNewUserSNSInfoResponse res = new GetNewUserSNSInfoResponse();
            if (request == null
                || request.MallID <= 0
                || request.UserID <= 0
                || request.SNSType == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userSnsInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
            if (userSnsInfoList == null || userSnsInfoList.Count == 0)
            {
                return res;
            }

            res.Data = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.UserSNSInfo>, List<NewUserSNSInfoCModel>>(userSnsInfoList);

            if (request.SNSType == SNSType.WeiXin)
            {
                foreach (var item in res.Data)
                {
                    var subList = await wXOpenidAndMimiRepo.GetListAsync(t => t.OpenID == item.OauthID && t.MallID == item.MallID && t.Status == Status.Normal);
                    if (subList == null || subList.Count == 0)
                    {
                        continue;
                    }

                    item.SubInfoList = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.WXOpenidAndMimi>, List<UserSNSInfoSubDataCModel>>(subList);
                }
            }

            return res;
        }

        /// <summary>
        /// 根据抖音openID查询抖音来客的用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetDouyinLaikeUserInfoResponse> GetDouyinLaikeUserInfo(GetDouyinLaikeUserInfoRequest request)
        {
            GetDouyinLaikeUserInfoResponse res = new GetDouyinLaikeUserInfoResponse();
            if (request == null
                || string.IsNullOrEmpty(request.AccountID)
                || string.IsNullOrEmpty(request.OpenID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var douyinConfig = await douyinMemberCardConfigRepo.GetAsync(x => x.AccountId.Equals(request.AccountID));
            if (douyinConfig == null)
            {
                res.Code = CodeEnum.ConfigIsError.GetValue();
                res.Message = CodeEnum.ConfigIsError.GetDesc();
                return res;
            }

            var usersnsinfo= await douyinUserSnsInfoRepo.GetAsync(t => request.OpenID.Equals(t.OpenId) && t.AccountId== request.AccountID && t.Status == Status.Normal);
            /*if (usersnsinfo == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }*/

            DouyinLaikeUserInfo douyinLaikeUserInfo = new DouyinLaikeUserInfo();
            douyinLaikeUserInfo.UserID = usersnsinfo==null?0: usersnsinfo.UserID;
            douyinLaikeUserInfo.GroupID = douyinConfig.GroupID;
            douyinLaikeUserInfo.UserBusinessID= douyinConfig.UserBusinessID;
            douyinLaikeUserInfo.MallID = douyinConfig.MallID;
            douyinLaikeUserInfo.ConfigType = douyinConfig.ConfigType;

            res.Data = douyinLaikeUserInfo;
            return res;
        }

        /// <summary>
        /// 解绑SNSInfo关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UnBindUserSNSInfo(UnBindUserSNSInfoRequest request)
        {
            ResponseModel res = new ResponseModel();

            if (request == null || request.MallID == 0 || request.UserID == 0 || request.SNSType == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var user = await userRepo.GetAsync(r => r.ID == request.UserID && r.ProjectType == projectConfig.ID && r.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            //删除UserSNS关联关系
            await UserBusniess.UnBindUserSNSInfo(projectConfig, request.MallID, user.ID,"", request.SNSType, false);

            return res;
        }
    }
}
