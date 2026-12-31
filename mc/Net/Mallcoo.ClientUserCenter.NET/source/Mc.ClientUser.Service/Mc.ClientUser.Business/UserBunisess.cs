using Mc.ClientUser.Business.BusinessCommon;
using Mc.CacheEntity;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Cache;
using MongoDB.Repository;
using Mc.ClientUser.Business.BonusTacticCenter;
using MongoDB.Bson;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Business.MQPublish;
using BaseUserInfoModel = Mc.OPService.ContractModel.BaseUserInfoModel;
using MallCoo.Framework.MongoDB;
using Org.BouncyCastle.Asn1.Ocsp;
using Mc.ClientUser.Code;

namespace Mc.ClientUser.Business
{
    public static class UserBusniess
    {
        #region 仓储
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        //private static UserTokenRepo userTokenRepo = new UserTokenRepo();
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        
        private static WxUserInfoRepo wxUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxUserInfoRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        //private static UserTokenCache userTokenCache = new UserTokenCache();

        //private static UserTokenRepo userTokenRepo = new UserTokenRepo();

        #endregion
        private static BonusFailHistoryRepo bonusFailHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusFailHistoryRepo>();
            }
        }
        private static ActiveBonusRuleRepo activeBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ActiveBonusRuleRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static WXOpenidAndMimiRepo wXOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static ThirdPartMemberBindTaskRepo thirdPartMemberBindTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartMemberBindTaskRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }
        private static ChangeMobileBusTaskRepo changeMobileBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileBusTaskRepo>();
            }
        }
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        private static InternationalMobileCodeRepo internationalMobileCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<InternationalMobileCodeRepo>();
            }
        }

        /// <summary>
        /// 获取用户默认昵称
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static string GetUserDefaultNickName(string mobile)
        {
            //Tips:
            //1.没有手机号：用户两个中文字加上6位随机数的纯数字
            //2.有手机号：用户两个中文字再加上手机号的后四位
            var nikeNameStr = $"用户{Mc.ClientUser.Util.Common.GenerationRandomNum(6)}";
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                if (mobile.Length > 4)
                {
                    nikeNameStr = $"用户{mobile.Substring(mobile.Length - 4, 4)}";
                }
                else
                {
                    nikeNameStr = $"用户{mobile}";
                }
            }
            return nikeNameStr;
        }

        public static async Task<ResponseModel> AddUser(Mall.Entity.User user)
        {
            ResponseModel res = new ResponseModel();
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == user.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardsetting不存在";
                return res;
            }

            #region 判断国际手机号码的区号是否能注册

            try
            {
                var mallconfigItem = await mallConfigRepo.GetAsync(t => t.MallID == user.MallID);
                if (mallconfigItem != null)
                {
                    if (mallconfigItem.IsEffectiveAcrossAllChannels)
                    {
                        var mobileDetailItem = MobileUtility.GetMobileDetail(user.Mobile);
                        if (mallconfigItem.IsInternationalMobileNumber)
                        {
                            var mobile_code = await internationalMobileCodeRepo.GetAsync(g => g.Code == mobileDetailItem.Prefix);
                            if (mobile_code == null)
                            {
                                res.Code = UserCodeEnum.NotGlobalPhoneRegister.GetValue();
                                res.Message = UserCodeEnum.NotGlobalPhoneRegister.GetDesc();
                                return res;
                            }
                            if (mallconfigItem.InternationalMobileIDList == null || mallconfigItem.InternationalMobileIDList.Count == 0)
                            {
                                res.Code = UserCodeEnum.NotGlobalPhoneRegister.GetValue();
                                res.Message = UserCodeEnum.NotGlobalPhoneRegister.GetDesc();
                                return res;
                            }
                            if (!mallconfigItem.InternationalMobileIDList.Contains(mobile_code.ID))
                            {
                                res.Code = UserCodeEnum.NotGlobalPhoneRegister.GetValue();
                                res.Message = UserCodeEnum.NotGlobalPhoneRegister.GetDesc();
                                return res;
                            }
                        }
                        else
                        {
                            if (mobileDetailItem.Prefix != "86")
                            {
                                res.Code = UserCodeEnum.NotGlobalPhoneRegister.GetValue();
                                res.Message = UserCodeEnum.NotGlobalPhoneRegister.GetDesc();
                                return res;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error-addUser:{Newtonsoft.Json.JsonConvert.SerializeObject(ex)}");
            }

        

            #endregion

            var userContext = await ThirdPartContext.GetUserHelper(user.MallID);
            user.MallcooNo = await autoIncrementedRepo.GetIncValue(user.MallID, "User", "MallcooNo");
            user.NickName = GetUserDefaultNickName(user.Mobile);

            //user.NickName = "Mall" + Mc.ClientUser.Util.Common.GetStringRandom(8);//"Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
            user.Avatar = CommonBLL.DefaultAvatar;
            //if (!string.IsNullOrEmpty(user.Pwd))
            //{
            //    user.Pwd = Common.StrToMd5(user.Pwd);
            //}
            if (!string.IsNullOrEmpty(user.Mobile))
            {
                user.MobileVerStatus = MobileVerStatus.Authenticated;
            }
            await userContext.AddUser(user);
            return res;
        }
        /// <summary>
        /// 微信关注生成User
        /// </summary>
        /// <param name="user"></param>
        /// <param name="oauthID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddUser_WX(Mall.Entity.User user, string oauthID, int subscribe = 0)
        {
            ResponseModel res = new ResponseModel();
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == user.MallID, includeFieldExp: t => new { t.ID, t.IsThirdCRM });
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardsetting不存在";
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(user.MallID);
            user.MallcooNo = await autoIncrementedRepo.GetIncValue(user.MallID, "User", "MallcooNo");
            user.NickName = GetUserDefaultNickName(user.Mobile);
            //user.NickName = "Mall" + Mc.ClientUser.Util.Common.GetStringRandom(8);//"Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5);
            user.Avatar = CommonBLL.DefaultAvatar;
            //user.DataSource = DataSource.Weixin;
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                user.Pwd = Common.StrToMd5(user.Pwd);
            }
            if (!string.IsNullOrEmpty(user.Mobile))
            {
                user.MobileVerStatus = MobileVerStatus.Authenticated;
            }
            await WXUserInfoCheck(user.MallID, oauthID, user, subscribe, isThirdCRM: mallcardsetting.IsThirdCRM);

            await userContext.AddUser(user);
            return res;
        }

        public static async Task<WXUserInfoDModel> WXUserInfoCheck(long mallID, string oauthID, Mall.Entity.User user, int subscribe = 0, long? userID = null, bool isThirdCRM = false, string unionID = "")
        {
            WXUserInfoDModel res = new WXUserInfoDModel();
            if (!string.IsNullOrEmpty(oauthID))
            {
                //判断微信用户数据是否已获取
                var wxuserinfo = await wxUserInfoRepo.GetAsync(t => t.Openid == oauthID && t.MallID == mallID, readPreference: ReadPreference.PrimaryPreferred);
                if (wxuserinfo == null)
                {
                    var request = new Mc.OPService.ContractModel.BaseUserInfoRequest()
                    {
                        MallID = mallID,
                        OpenID = oauthID
                    };
                    var resOP = Mc.OPService.Client.APIClient.GetInstance.GetBaseUserInfo(request);
                    if (resOP != null && resOP.Code == OPService.Code.CodeEnum.Success)
                    {
                        wxuserinfo = new WXUserInfo();
                        wxuserinfo.City = resOP.Data.City;
                        wxuserinfo.Country = resOP.Data.Country;
                        wxuserinfo.Groupid = resOP.Data.GroupID;
                        wxuserinfo.Headimgurl = resOP.Data.HeadImgUrl;
                        wxuserinfo.Language = resOP.Data.Language;
                        wxuserinfo.MallID = mallID;
                        wxuserinfo.NickName = resOP.Data.NickName;
                        wxuserinfo.Openid = resOP.Data.OpenID;
                        wxuserinfo.Province = resOP.Data.Province;
                        wxuserinfo.Remark = resOP.Data.Remark;
                        wxuserinfo.Sex = (GenderType)resOP.Data.Sex;
                        wxuserinfo.Subscribe = resOP.Data.Subscribe;
                        wxuserinfo.Subscribe_timestamp = resOP.Data.Subscribe_time;
                        var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                        wxuserinfo.Subscribe_time = start.AddSeconds(resOP.Data.Subscribe_time);
                        if (!string.IsNullOrEmpty(unionID))
                        {
                            wxuserinfo.Unionid = unionID;
                        }
                        else if (!string.IsNullOrEmpty(resOP.Data.Unionid))
                        {
                            wxuserinfo.Unionid = resOP.Data.Unionid;
                        }

                        await wxUserInfoRepo.InsertAsync(wxuserinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        if (user == null)
                        {
                            if (userID.HasValue)
                            {
                                user = await userRepo.GetAsync(t => t.ID == userID.Value);
                            }
                            else
                            {
                                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == oauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                                if (usersnsinfo != null)
                                {
                                    user = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID, readPreference: ReadPreference.PrimaryPreferred);
                                }
                            }

                        }

                        if (resOP.Data.Subscribe != 0)
                        {
                            await UpdateUserNickNameAndAvatarBySubscribedAsync(user, resOP.Data.Subscribe, wxuserinfo.NickName, wxuserinfo.Headimgurl);
                            res.DStatus = 1;
                        }
                        else
                        {
                            res.DStatus = 0;
                        }

                    }
                }
                else if (subscribe != 0 || !wxuserinfo.IsRelateUser)
                {
                    var request = new Mc.OPService.ContractModel.BaseUserInfoRequest()
                    {
                        MallID = mallID,
                        OpenID = oauthID
                    };
                    var resOP = Mc.OPService.Client.APIClient.GetInstance.GetBaseUserInfo(request);
                    if (resOP != null && resOP.Code == OPService.Code.CodeEnum.Success)
                    {
                        wxuserinfo.City = resOP.Data.City;
                        wxuserinfo.Country = resOP.Data.Country;
                        wxuserinfo.Groupid = resOP.Data.GroupID;
                        wxuserinfo.Headimgurl = resOP.Data.HeadImgUrl;
                        wxuserinfo.Language = resOP.Data.Language;
                        wxuserinfo.MallID = mallID;
                        wxuserinfo.NickName = resOP.Data.NickName;
                        wxuserinfo.Openid = resOP.Data.OpenID;
                        wxuserinfo.Province = resOP.Data.Province;
                        wxuserinfo.Remark = resOP.Data.Remark;
                        wxuserinfo.Sex = (GenderType)resOP.Data.Sex;
                        wxuserinfo.Subscribe = resOP.Data.Subscribe;
                        wxuserinfo.Subscribe_timestamp = resOP.Data.Subscribe_time;

                        var start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
                        wxuserinfo.Subscribe_time = start.AddSeconds(resOP.Data.Subscribe_time);

                        //wxuserinfo.Unionid = resOP.Data.Unionid;
                        if (!string.IsNullOrEmpty(unionID))
                        {
                            wxuserinfo.Unionid = unionID;
                        }
                        else if (!string.IsNullOrEmpty(resOP.Data.Unionid))
                        {
                            wxuserinfo.Unionid = resOP.Data.Unionid;
                        }
                        //wxuserinfo.Unionid = string.IsNullOrEmpty(unionID) ? resOP.Data.Unionid : unionID;
                        wxuserinfo.UpdateTime = DateTime.Now;
                        await wxUserInfoRepo.UpdateOneAsync(t => t.ID == wxuserinfo.ID, wxuserinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        if (user == null)
                        {
                            if (userID.HasValue)
                            {
                                user = await userRepo.GetAsync(t => t.ID == userID.Value);
                            }
                            else
                            {
                                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == oauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                                if (usersnsinfo != null)
                                {
                                    user = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID, readPreference: ReadPreference.PrimaryPreferred);
                                }
                            }

                        }
                        await UpdateUserNickNameAndAvatarBySubscribedAsync(user, resOP.Data.Subscribe, wxuserinfo.NickName, wxuserinfo.Headimgurl);
                    }
                    res.DStatus = 1;
                }
                else if (wxuserinfo.Subscribe == 0)
                {
                    res.DStatus = 0;
                }
                if (wxuserinfo != null)
                {
                    res.Unionid = wxuserinfo.Unionid;
                }
            }

            if (subscribe == 1 && isThirdCRM)
            {
                EBService.Model.RegisterPotentialUserModel rpuModel = new EBService.Model.RegisterPotentialUserModel()
                {
                    MallID = mallID,
                    OpenID = oauthID,
                    NickName = user != null ? user.NickName : ""
                };

                Entity.Task.EventBusTask ebEntity = new Entity.Task.EventBusTask()
                {
                    ExternalRefID = oauthID,
                    ProcessState = Enum.ProcessState.NotProcess,
                    BusinessType = 3,
                    BusinessChannel = 1,
                    MallID = mallID,
                    BusData = rpuModel.ToBsonDocument()
                };

                await eventBusTaskRepo.InsertAsync(ebEntity);
            }

            return res;
        }

        public static async Task UpdateNickNameAsync(User user, string nickName)
        {
            if (user == null || string.IsNullOrWhiteSpace(nickName))
            {
                return;
            }

            // 如果昵称存在，且用户昵称为空或初始默认值，则使用微信昵称赋值或替换
            if (string.IsNullOrEmpty(user.NickName) || user.NickName.StartsWith("Mall") || user.NickName.StartsWith("用户"))
            {
                user.NickName = nickName;
            }

            UpdateDefinition<User> updateDefinition = null;
            if (!string.IsNullOrWhiteSpace(user.NickName))
            {
                updateDefinition = UserRepo.Update.Set(x => x.NickName, user.NickName);
            }

            // 若此次没有更新则直接返回
            if (updateDefinition == null)
            {
                return;
            }

            await userRepo.UpdateOneAsync(t => t.ID == user.ID, updateDefinition, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 如果用户已关注微信，则更新用户昵称和头像
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <param name="subscribe">是否已关注微信</param>
        /// <param name="nickName">微信昵称</param>
        /// <param name="headImageUrl">微信头像</param>
        private static async Task UpdateUserNickNameAndAvatarBySubscribedAsync(User user, int subscribe, string nickName, string headImageUrl)
        {
            if (user == null || subscribe == 0)
            {
                return;
            }

            // 如果微信昵称存在，且用户昵称为空或初始默认值，则使用微信昵称赋值或替换
            if (!string.IsNullOrWhiteSpace(nickName) && (string.IsNullOrEmpty(user.NickName) || user.NickName.StartsWith("Mall") || user.NickName.StartsWith("用户")))
            {
                user.NickName = nickName;
            }

            // 如果用户头像为空且获取的基础信息中微信头像不为空，则使用微信头像赋值
            if (string.IsNullOrEmpty(user.Avatar) && !string.IsNullOrWhiteSpace(headImageUrl))
            {
                try
                {
                    //微信头像处理
                    var mallAvatarImg = await UploadWXAvatar.Client.APIClient.GetInstance.UploadWxAvatar(headImageUrl);
                    user.Avatar = !string.IsNullOrEmpty(mallAvatarImg) ? mallAvatarImg : headImageUrl;
                }
                catch
                {
                    // ignored
                }
            }

            UpdateDefinition<User> updateDefinition = null;
            if (!string.IsNullOrWhiteSpace(nickName))
            {
                updateDefinition = UserRepo.Update.Set(x => x.NickName, user.NickName);
            }

            if (!string.IsNullOrWhiteSpace(headImageUrl))
            {
                updateDefinition = updateDefinition == null
                    ? UserRepo.Update.Set(x => x.Avatar, user.Avatar)
                    : updateDefinition.Set(x => x.Avatar, user.Avatar);
            }

            // 若此次没有更新则直接返回
            if (updateDefinition == null)
            {
                return;
            }

            await userRepo.UpdateOneAsync(t => t.ID == user.ID, updateDefinition, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 更新或注册
        /// </summary>
        /// <param name="oldToken"></param>
        /// <param name="uid"></param>
        /// <param name="projectType"></param>
        /// <returns></returns>
        public static async Task<UserToken_CE> AddOrUpdateToken(string oldToken, long uid, long projectType)
        {
            UserToken_CE authToken = null;
            if (!string.IsNullOrWhiteSpace(oldToken))
            {
                //获取token
                authToken = await UserTokenCache.Instance.GetAsync(oldToken);
                if (authToken == null || (authToken != null && authToken.IsTimeOut()) || authToken.ProjectType != projectType)
                {
                    authToken = null;
                    //移除过期用户token
                    await UserTokenCache.Instance.RemoveAsync(oldToken);
                }
            }

            if (authToken == null)
            {
                authToken = new UserToken_CE()
                {
                    //user.ID, user.ProjectType, Common.GetToken(), DateTime.Now
                    UID = uid,
                    CreateTime = DateTime.Now,
                    ProjectType = projectType,
                    Token = Common.GetToken()
                };

                //设置新用户token
                await UserTokenCache.Instance.SetAsync(authToken);
            }

            if (string.IsNullOrEmpty(Common.GetIP()))
            {
                await userRepo.UpdateOneAsync(filterExp: r => r.ID == uid,
                   updateExp: u => u.Set(x => x.LastLoginTime, DateTime.Now).Inc(x => x.LoginCount, 1).Set(x => x.Token, authToken.Token)
                   );
            }
            else
            {
                await userRepo.UpdateOneAsync(filterExp: r => r.ID == uid,
                    updateExp: u => u.Set(x => x.IP, Common.GetIP()).Set(x => x.LastLoginTime, DateTime.Now).Inc(x => x.LoginCount, 1).Set(x => x.Token, authToken.Token)
                    );
            }
            return authToken;
        }

        /// <summary>
        /// 更新或注册
        /// </summary>
        /// <param name="oldToken"></param>
        /// <param name="uid"></param>
        /// <param name="projectType"></param>
        /// <returns></returns>
        public static async Task<UserToken_CE> UpdateToken(string oldToken, long uid, long projectType)
        {
            UserToken_CE authToken = null;
            if (!string.IsNullOrWhiteSpace(oldToken))
            {
                //移除过期用户token
                await UserTokenCache.Instance.RemoveAsync(oldToken);
            }

            authToken = new UserToken_CE()
            {
                //user.ID, user.ProjectType, Common.GetToken(), DateTime.Now
                UID = uid,
                CreateTime = DateTime.Now,
                ProjectType = projectType,
                Token = Common.GetToken()
            };
            //设置新用户token
            await UserTokenCache.Instance.SetAsync(authToken);

            if(string.IsNullOrEmpty(Common.GetIP()))
            {
                await userRepo.UpdateOneAsync(filterExp: r => r.ID == uid,
                  updateExp: u => u.Set(x => x.LastLoginTime, DateTime.Now).Inc(x => x.LoginCount, 1).Set(x => x.Token, authToken.Token)
                  );
            }
            else
            {
                await userRepo.UpdateOneAsync(filterExp: r => r.ID == uid,
                   updateExp: u => u.Set(x => x.IP, Common.GetIP()).Set(x => x.LastLoginTime, DateTime.Now).Inc(x => x.LoginCount, 1).Set(x => x.Token, authToken.Token)
                   );
            }
            return authToken;
        }
        /// <summary>
        /// 移除token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static async Task<bool> RemoveToken(string token)
        {
            //移除过期用户token
            await UserTokenCache.Instance.RemoveAsync(token);
            return true;
        }


        public static async Task<UserToken_CE> GetUserCEByToken(string usertoken)
        {
            UserToken_CE usertokence = new UserToken_CE();
            usertokence = await UserTokenCache.Instance.GetAsync(usertoken);
            return usertokence;
        }
        /// <summary>
        /// 绑定第三方平台UID和用户关系
        /// </summary>
        /// <returns></returns>
        public static async Task BindUserAndUserSNSInfo(long projecttype, long mallID, long UID, string OauthID, SNSType snstype, string authToken = "", string notDelOpenID = "", string miniOpenID = "", string appID = "")
        {
            long oldUid = 0;
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                return;
            }

            //未传入appID直接获取当前商场授权的公众号的appid
            if (string.IsNullOrEmpty(appID)
                && (snstype == SNSType.WeiXin || snstype == SNSType.WeChatMiniProgram))
            {
                try
                {
                    var opsRes = await OPService.Client.APIClient.GetInstance.GetMPAppIDAsync(new OPService.ContractModel.MPConfigRequest() { MallID = mallID });
                    if (opsRes.Code == OPService.Code.CodeEnum.Success && !string.IsNullOrEmpty(opsRes.Data))
                    {
                        appID = opsRes.Data;
                    }
                }
                catch (Exception)
                {

                }
            }

            var usersnsinfocurrent = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == snstype, readPreference: ReadPreference.PrimaryPreferred);
            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == OauthID && t.Status == Status.Normal && t.SNSEnum == snstype, readPreference: ReadPreference.PrimaryPreferred);
            if (usersnsinfo != null)
            {
                //OauthID能查到绑定关系，但是绑定的是其它用户
                if (usersnsinfo.UserID != UID)
                {
                    oldUid = usersnsinfo.UserID;
                    usersnsinfo.UserID_Bac = usersnsinfo.UserID;
                    usersnsinfo.UserID = UID;
                    usersnsinfo.UpdateTime = DateTime.Now;
                    if (!string.IsNullOrEmpty(appID))
                    {
                        usersnsinfo.APPID = appID;
                    }

                    //需要删除的UserSNSInfo
                    List<UserSNSInfo> usersnsinfo_uid_list = null;
                    //支付宝渠道
                    if (snstype == SNSType.AliPay)
                    {
                        var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(mallID);
                        usersnsinfo_uid_list = await userSNSInfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == snstype);
                    }
                    //其他渠道
                    else
                    {
                        //openid清除
                        //2021-8-9 之前SNSType固定是WeiXin，现改成通过传入的SNSType
                        usersnsinfo_uid_list = await userSNSInfoRepo.GetListAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == snstype);
                    }

                    //1. 删除当前UID与其它OauthID的绑定
                    if (usersnsinfo_uid_list != null && usersnsinfo_uid_list.Count > 0)
                    {
                        foreach (var usersnsinfo_uid in usersnsinfo_uid_list)
                        {
                            //2021-8-9 SNSType为WeiXin，删除OpenID与小程序OpenID的绑定关系
                            if (snstype == SNSType.WeiXin)
                            {
                                //await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.MallID == usersnsinfo_uid.MallID && t.OpenID == usersnsinfo_uid.OauthID && t.Status == Status.Normal, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
                                var mimiList = await wXOpenidAndMimiRepo.GetListAsync(t => t.MallID == usersnsinfo_uid.MallID && t.OpenID == usersnsinfo_uid.OauthID && t.Status == Status.Normal);
                                if (mimiList?.Count > 0)
                                {
                                    foreach (var mimiOpen in mimiList)
                                    {
                                        await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.ID == mimiOpen.ID,
                                            WXOpenidAndMimiRepo.Update.Set(t => t.Status, Status.Deleted)
                                            .Set(t => t.LogicID, mimiOpen.ID)
                                            .Set(t => t.UpdateTime, DateTime.Now));
                                    }
                                }
                            }

                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == usersnsinfo_uid.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, usersnsinfo_uid.ID)
                                .Set(t => t.UpdateTime, DateTime.Now));

                            #region SNS用户解除绑定事件发布订阅
                            UserBusniess.SendUserSNSInfoMQ(usersnsinfo_uid, true);
                            #endregion
                        }
                    }

                    //await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == snstype, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == usersnsinfo.ID && t.MallID == usersnsinfo.MallID, usersnsinfo, writeConcern: WriteConcern.Acknowledged);

                    //2. 删除当前OauthID与其它UserID的绑定
                    var mimiList_openId = await wXOpenidAndMimiRepo.GetListAsync(t => t.MallID == mallID && t.OpenID == OauthID && t.Status == Status.Normal);
                    if (mimiList_openId?.Count > 0)
                    {
                        foreach (var mimiOpen in mimiList_openId)
                        {
                            await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.ID == mimiOpen.ID,
                                WXOpenidAndMimiRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, mimiOpen.ID)
                                .Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }

                    #region SNS用户绑定事件发布订阅
                    UserBusniess.SendUserSNSInfoMQ(usersnsinfo);
                    #endregion

                    #region 第三方会员绑定解绑任务
                    if (snstype == SNSType.AliPay || snstype == SNSType.Yunshanfu
                        || (snstype == SNSType.WeiXin && await WxMemberCardBusiness.CheckWxMemberCardConfigIsOpen(mallID)))
                    {
                        string key = string.Format("{0}_{1}_{2}_{3}", mallID, UID, snstype.GetValue(), OauthID);
                        if (!await UniqueIndexCache.Instance.Exist(5, key))
                        {
                            var tpmbTask = new Entity.Task.ThirdPartMemberBindTask()
                            {
                                MallID = usersnsinfo.MallID,
                                UserID = usersnsinfo.UserID,
                                OldUserID = usersnsinfo.UserID_Bac,
                                AuthToken = authToken,
                                OpenID = OauthID,
                                IsDelCard = true,
                                IsOpenCard = true,
                                DelOpenID = usersnsinfocurrent?.OauthID ?? string.Empty,// Tips: 云闪付删卡需要用到OpenID
                                SNSType = snstype,
                                NotDelOpenID = notDelOpenID
                            };
                            await thirdPartMemberBindTaskRepo.InsertAsync(tpmbTask);
                        }
                    }
                    #endregion
                    //登出前用户token
                    var olduser = await userRepo.GetAsync(t => t.ID == oldUid);
                    if (olduser != null)
                    {
                        await Mc.ClientUser.Business.UserBusniess.RemoveToken(olduser.Token);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(appID))
                    {
                        await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == usersnsinfo.ID,
                            UserSNSInfoRepo.Update.Set(t => t.APPID, appID)
                            .Set(t => t.UpdateTime, DateTime.Now)
                            , writeConcern: WriteConcern.Acknowledged);
                    }
                }
                if (usersnsinfocurrent != null && usersnsinfocurrent.OauthID != OauthID)
                {
                    //登出当前用户token
                    var ocuser = await userRepo.GetAsync(t => t.ID == UID);
                    if (ocuser != null)
                    {
                        await Mc.ClientUser.Business.UserBusniess.RemoveToken(ocuser.Token);
                    }
                }
                else if (usersnsinfocurrent == null)
                {
                    //登出当前用户token
                    var ocuser = await userRepo.GetAsync(t => t.ID == UID);
                    if (ocuser != null)
                    {
                        await Mc.ClientUser.Business.UserBusniess.RemoveToken(ocuser.Token);
                    }
                }
            }
            else
            {
                //新增UserSNSInfo关系时判断Redis锁
                string userSNSInfoKey = string.Format("{0}_{1}_{2}_{3}", mallID, UID, snstype.GetValue(), OauthID);
                if (await UniqueIndexCache.Instance.Exist(10, userSNSInfoKey))
                {
                    return;
                }

                //ischangebind = false;
                usersnsinfo = new UserSNSInfo()
                {
                    OauthID = OauthID,
                    MallID = mallID,
                    UserID = UID,
                    UserID_Bac = UID,
                    //APPID = weixinmpconfig.AppID,
                    ProjectType = projecttype,
                    SNSEnum = snstype,
                    APPID = appID
                };

                // await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.UserID == UID && t.SNSEnum == snstype && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
                var userSNSInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.UserID == UID && t.SNSEnum == snstype && t.Status == Status.Normal);
                if (userSNSInfoList?.Count > 0)
                {
                    foreach (var userSNSInfoItem in userSNSInfoList)
                    {
                        await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                            UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.LogicID, userSNSInfoItem.ID)
                            .Set(t => t.UpdateTime, DateTime.Now));
                    }
                }

                try
                {
                    await userSNSInfoRepo.InsertAsync(usersnsinfo, writeConcern: WriteConcern.Acknowledged);
                }
                catch (Exception)
                {
                    //写入数据库失败直接返回（唯一索引判重）
                    return;
                }
                #region SNS用户绑定事件发布订阅
                UserBusniess.SendUserSNSInfoMQ(usersnsinfo);
                #endregion
                #region 第三方会员绑定解绑任务
                if (snstype == SNSType.AliPay || snstype == SNSType.Yunshanfu
                    || (snstype == SNSType.WeiXin && await WxMemberCardBusiness.CheckWxMemberCardConfigIsOpen(mallID)))
                {
                    string key = string.Format("{0}_{1}_{2}_{3}", mallID, UID, snstype.GetValue(), OauthID);
                    if (!await UniqueIndexCache.Instance.Exist(5, key))
                    {
                        // Tips: 云闪付开卡不需要AuthToken
                        var tpmbTask = new Entity.Task.ThirdPartMemberBindTask()
                        {
                            MallID = usersnsinfo.MallID,
                            UserID = usersnsinfo.UserID,
                            AuthToken = authToken,
                            OpenID = OauthID,
                            IsDelCard = false,
                            DelCardState = Enum.SyncState.Success,
                            IsOpenCard = snstype == SNSType.Yunshanfu || !string.IsNullOrWhiteSpace(authToken) || (snstype == SNSType.WeiXin && !string.IsNullOrWhiteSpace(miniOpenID)),
                            SNSType = snstype
                        };

                        //当前用户ID查询到的OpenID与当前传入的OpenID不一致进行删卡操作
                        if (usersnsinfocurrent != null && usersnsinfocurrent.OauthID != OauthID)
                        {
                            // Tips: 云闪付删卡需要用到OpenID
                            tpmbTask.DelOpenID = usersnsinfocurrent.OauthID;
                            tpmbTask.IsDelCard = true;
                            tpmbTask.DelCardState = Enum.SyncState.Processing;
                            tpmbTask.OldUserID = usersnsinfocurrent.UserID;
                            tpmbTask.NotDelOpenID = notDelOpenID;
                        }

                        if (tpmbTask.IsDelCard || tpmbTask.IsOpenCard)
                        {
                            await thirdPartMemberBindTaskRepo.InsertAsync(tpmbTask);
                        }
                    }
                }
                #endregion
                if (usersnsinfocurrent != null && usersnsinfocurrent.OauthID != OauthID)
                {
                    //登出当前用户token
                    var ocuser = await userRepo.GetAsync(t => t.ID == UID);
                    if (ocuser != null)
                    {
                        await Mc.ClientUser.Business.UserBusniess.RemoveToken(ocuser.Token);
                    }
                }
            }
            //return oldUid;
        }
        /// <summary>
        /// 完善会员资料送积分
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userinfo"></param>
        /// <param name="isOpenCard">是否来自开卡动作(注册用户也包含其中)暂用于开卡字段验证</param>
        /// <param name="isSendMQPerfectUserInfo">是否发送完善会员资料事件(默认发送)</param>
        /// <returns></returns>
        public static async Task PerfectUserInfoBonus(long mallid, UserInfo userinfo, bool isOpenCard = false, bool isSendMQPerfectUserInfo = true)
        {
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallid); //await userContext.GetMallCardSetting(mallcard.MallID);
            if (mallcardsetting != null)
            {
                System.Reflection.PropertyInfo[] properties = userinfo.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                bool isAllInfo = true;
                bool isMustInfo = true;
                if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                {
                    foreach (var field in mallcardsetting.RequiredFieldsList)
                    {
                        if (field.Name == "Hobby" || field.Name == "FocusInfo" || field.Name == "AcceptInfoType" || field.Name == "ShoppingInterest" || field.Name == "ActiveInterest")
                        {
                            field.Name = field.Name + "List";
                        }
                        var pinfo = properties.FirstOrDefault(t => t.Name == field.Name);

                        if (pinfo != null)
                        {
                            var pv = pinfo.GetValue(userinfo);
                            if (pv != null && pinfo.PropertyType.IsGenericType && pinfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                            {
                                System.Collections.IList pvList = (System.Collections.IList)pv;
                                if (pvList.Count == 0)
                                {
                                    isAllInfo = false;
                                    if (field.IsMust)
                                    {
                                        isMustInfo = false;
                                    }
                                    //break;
                                }
                            }

                            if (pv != null && field.Name == "Gender")
                            {
                                int gender = (int)pv;
                                if (gender == 0)
                                {
                                    isAllInfo = false;
                                    if (field.IsMust)
                                    {
                                        isMustInfo = false;
                                    }
                                    //break;
                                }
                            }

                            if (pv == null || string.IsNullOrEmpty(pv.ToString()))
                            {
                                isAllInfo = false;
                                if (field.IsMust)
                                {
                                    isMustInfo = false;
                                }
                                //break;
                            }
                        }
                    }
                }
                //else
                //{
                //    isAllInfo = false;
                //}
                if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                {
                    foreach (var field in mallcardsetting.ProfileFieldsList)
                    {
                        if (field.Name == "Hobby" || field.Name == "FocusInfo" || field.Name == "AcceptInfoType" || field.Name == "ShoppingInterest" || field.Name == "ActiveInterest")
                        {
                            field.Name = field.Name + "List";
                        }
                        var pinfo = properties.FirstOrDefault(t => t.Name == field.Name);
                        if (pinfo != null)
                        {
                            var pv = pinfo.GetValue(userinfo);
                            if (pv != null && pinfo.PropertyType.IsGenericType && pinfo.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                            {
                                System.Collections.IList pvList = (System.Collections.IList)pv;
                                if (pvList.Count == 0)
                                {
                                    isAllInfo = false;
                                    if (field.IsMust)
                                    {
                                        isMustInfo = false;
                                    }
                                    //break;
                                }
                            }

                            if (pv != null && field.Name == "Gender")
                            {
                                int gender = (int)pv;
                                if (gender == 0)
                                {
                                    isAllInfo = false;
                                    if (field.IsMust)
                                    {
                                        isMustInfo = false;
                                    }
                                    // break;
                                }
                            }

                            if (pv == null || string.IsNullOrEmpty(pv.ToString()))
                            {
                                isAllInfo = false;
                                if (field.IsMust)
                                {
                                    isMustInfo = false;
                                }
                                //break;
                            }
                        }
                    }
                }
                //else
                //{
                //    isAllInfo = false;
                //}
                //完善会员资料送礼包
                if (isAllInfo)
                {
                    //用户礼包
                    await UserGiftPackageBusiness.GiveGiftPackage(mallid, userinfo.UID, Mall.Enum.GiftPackageType.PerfectData);
                }

                var now = DateTime.Now;
                ActiveBonusRule activebonusrule = null;
                var activebonusrulelist = await activeBonusRuleRepo.GetListAsync(t => t.MallID == mallid && t.Status == Mall.Enum.Status.Normal && t.BonusAction == Enum.BonusAction.PersonInfo && t.ExpTimeStart < now && t.ExpTimeEnd > now, sortExp: t => t.Weight, sortType: SortType.Descending);
                if (activebonusrulelist != null && activebonusrulelist.Count > 0)
                {
                    activebonusrule = activebonusrulelist.OrderByDescending(t => t.Weight).ThenByDescending(t => t.CreateTime).FirstOrDefault();
                }

                bool isExecute = false;
                if (activebonusrule != null)
                {
                    if (activebonusrule.RewardClaimFields == 1 && isAllInfo)
                    {
                        isExecute = true;
                    }
                    else if (activebonusrule.RewardClaimFields == 2 && isMustInfo)
                    {
                        isExecute = true;
                    }
                }

                if (isExecute)
                {
                    //完善个人资料奖励
                    var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(mallid, Mc.ClientUser.Enum.BonusAction.PersonInfo);
                    BonusTacticContext context = new BonusTacticContext(super);
                    var result = await context.BonusTactic(mallid, 0, userinfo.UID, Mc.ClientUser.Enum.BonusAction.PersonInfo, userinfo.UID.ToString(), 0, 0, "", null, Mc.ClientUser.Enum.BonusAction.PersonInfo.GetDesc());
                }

                if (isOpenCard && isSendMQPerfectUserInfo)
                {
                    if (mallcardsetting.RequiredFieldsList?.Count > 0)
                    {
                        var cardField = mallcardsetting.RequiredFieldsList.FirstOrDefault(t => t.IsCard && t.IsDisplay);
                        //开卡字段列表中没有是开卡字段的数据(IsCard)
                        if (cardField == null)
                        {
                            isSendMQPerfectUserInfo = false;
                        }
                    }
                    else
                    {
                        isSendMQPerfectUserInfo = false;
                    }
                }

                if (isSendMQPerfectUserInfo)
                {
                    //完善会员资料事件
                    try
                    {
                        MQPerfectUserInfo mqpui = new MQPerfectUserInfo()
                        {
                            MallID = mallid,
                            UserID = userinfo.UID,
                            IsPerfectAllField = isAllInfo,
                            IsPerfectMustField = isMustInfo,
                            IsFromOpenCard = isOpenCard
                        };
                        PerfectUserInfoPub.Pub(mqpui);
                        //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqpui), "user.userinfo", "user");
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
        }
        /// <summary>
        /// 绑定UID，WXOpenID,MiniOpenid
        /// </summary>
        /// <returns></returns>
        public static async Task BindUserAndWXAndMiniWx(long projectconfigID, long mallID, long UID, string WxOpenID, string MiniOpenID, string appID = "")
        {
            var wxmini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == mallID && t.MiniOpenID == MiniOpenID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (wxmini != null)
            {
                if (!string.IsNullOrEmpty(WxOpenID) && wxmini.OpenID != WxOpenID)
                {
                    //新增WXOpenidAndMimi关系时判断Redis锁
                    string wxOpenidAndMimiKey = string.Format("{0}_{1}_{2}", mallID, WxOpenID, MiniOpenID);
                    if (await UniqueIndexCache.Instance.Exist(11, wxOpenidAndMimiKey))
                    {
                        return;
                    }

                    var wxopenidandmini = new WXOpenidAndMimi()
                    {
                        MallID = mallID,
                        OpenID = WxOpenID,
                        MiniOpenID = MiniOpenID,
                        UserID = UID,
                        ProjectConfigID = projectconfigID,
                        AppID = appID
                    };
                    //await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    var userSNSInfoByUserIDList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram);
                    if (userSNSInfoByUserIDList?.Count > 0)
                    {
                        foreach (var item in userSNSInfoByUserIDList)
                        {
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == item.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, item.ID)
                                .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                    //await userSNSInfoRepo.UpdateManyAsync(t => t.OauthID == MiniOpenID && t.SNSEnum == SNSType.WeChatMiniProgram && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    var userSNSInfoByMiniOpenIDList = await userSNSInfoRepo.GetListAsync(t => t.OauthID == MiniOpenID && t.SNSEnum == SNSType.WeChatMiniProgram && t.Status == Status.Normal);
                    if (userSNSInfoByMiniOpenIDList?.Count > 0)
                    {
                        foreach (var item in userSNSInfoByMiniOpenIDList)
                        {
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == item.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, item.ID)
                                .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                    //await wXOpenidAndMimiRepo.UpdateManyAsync(t => t.MallID == mallID && t.MiniOpenID == wxmini.MiniOpenID && t.Status == Status.Normal, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    var wXOpenidAndMimiList = await wXOpenidAndMimiRepo.GetListAsync(t => t.MallID == mallID && t.MiniOpenID == wxmini.MiniOpenID && t.Status == Status.Normal);
                    if (wXOpenidAndMimiList?.Count > 0)
                    {
                        foreach (var item in wXOpenidAndMimiList)
                        {
                            await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.ID == item.ID,
                                WXOpenidAndMimiRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, item.ID)
                                .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        }
                    }

                    try
                    {
                        await wXOpenidAndMimiRepo.InsertAsync(wxopenidandmini, writeConcern: WriteConcern.Acknowledged);
                    }
                    catch (Exception)
                    {
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(appID))
                    {
                        await wXOpenidAndMimiRepo.FindOneAndUpdateAsync(t => t.ID == wxmini.ID,
                            WXOpenidAndMimiRepo.Update.Set(t => t.AppID, appID)
                            .Set(t => t.UpdateTime, DateTime.Now)
                            , writeConcern: WriteConcern.Acknowledged);
                    }
                }
            }
            else
            {
                //新增WXOpenidAndMimi关系时判断Redis锁
                string wxOpenidAndMimiKey = string.Format("{0}_{1}_{2}", mallID, WxOpenID, MiniOpenID);
                if (await UniqueIndexCache.Instance.Exist(11, wxOpenidAndMimiKey))
                {
                    return;
                }

                var wxopenidandmini = new WXOpenidAndMimi()
                {
                    MallID = mallID,
                    OpenID = WxOpenID,
                    MiniOpenID = MiniOpenID,
                    UserID = UID,
                    ProjectConfigID = projectconfigID,
                    AppID = appID
                };
                //await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                var userSNSInfoByUserIDList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.UserID == UID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram);
                if (userSNSInfoByUserIDList?.Count > 0)
                {
                    foreach (var item in userSNSInfoByUserIDList)
                    {
                        await userSNSInfoRepo.UpdateOneAsync(t => t.ID == item.ID,
                            UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.LogicID, item.ID)
                            .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }
                }
                //await wXOpenidAndMimiRepo.UpdateManyAsync(t => t.ID == wxmini.ID, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                //await userSNSInfoRepo.UpdateManyAsync(t => t.OauthID == MiniOpenID && t.SNSEnum == SNSType.WeChatMiniProgram && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                var userSNSInfoByMiniOpenIDList = await userSNSInfoRepo.GetListAsync(t => t.OauthID == MiniOpenID && t.SNSEnum == SNSType.WeChatMiniProgram && t.Status == Status.Normal);
                if (userSNSInfoByMiniOpenIDList?.Count > 0)
                {
                    foreach (var item in userSNSInfoByMiniOpenIDList)
                    {
                        await userSNSInfoRepo.UpdateOneAsync(t => t.ID == item.ID,
                            UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                            .Set(t => t.LogicID, item.ID)
                            .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }
                }

                try
                {
                    await wXOpenidAndMimiRepo.InsertAsync(wxopenidandmini, writeConcern: WriteConcern.Acknowledged);
                }
                catch (Exception)
                {

                }

            }
        }

        /// <summary>
        /// 发送SNS用户绑定事件订阅
        /// </summary>
        /// <param name="userSNSInfo"></param>
        /// <param name="isUnBind">是否解绑</param>
        public static void SendUserSNSInfoMQ(UserSNSInfo userSNSInfo, bool isUnBind = false)
        {
            if (userSNSInfo != null)
            {
                try
                {
                    var mqUserSNSInfo = ModelConverter.ConvertObject<UserSNSInfo, ClientUser.MQ.Model.MQUserSNSInfo>(userSNSInfo);
                    mqUserSNSInfo.CreateTime = DateTime.Now;
                    mqUserSNSInfo.EventType = 0;
                    if (isUnBind)
                    {
                        mqUserSNSInfo.EventType = 1;
                    }
                    ChangeUserSNSInfoPub.Pub(mqUserSNSInfo);
                    //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserSNSInfo), "usertopic.usersnsinfo." + userSNSInfo.MallID, "usertopic");
                }
                catch { }
            }
        }

        /// <summary>
        /// 发送积分超上限事件订阅
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="bac">积分动作</param>
        /// <param name="bonus">积分</param>
        /// <param name="shopID"></param>
        /// <param name="bonusLimitSceneType">积分上限场景类型(1:商场，2:商户)</param>
        /// <param name="bonusLimitObjType">积分上限对象类型(1:商场Or商户，2:个人)</param>
        /// <param name="bonusLimitActionType">积分上限动作类型(1:积分，2:次数)</param>
        /// <param name="bonusLimitTimeType">时间类型(1:每天，2:每月)</param>
        public static void SendBonusLimitMQ(long mallID, long userID, Mc.ClientUser.Enum.BonusAction bac, Mc.ClientUser.Enum.BonusAction curBac, string value, string ruleValue, string desc, long? shopID, int bonusLimitSceneType, int bonusLimitObjType, int bonusLimitActionType, int bonusLimitTimeType)
        {
            try
            {
                Mc.ClientUser.MQ.Model.MQBonusLimit mqBonusLimit = new Mc.ClientUser.MQ.Model.MQBonusLimit()
                {
                    MallID = mallID,
                    UserID = userID,
                    ShopID = shopID,
                    Value = value,
                    RuleValue = ruleValue,
                    BonusAction = bac,
                    CurBonusAction = curBac,
                    Desc = desc,
                    BonusLimitSceneType = bonusLimitSceneType,
                    BonusLimitObjType = bonusLimitObjType,
                    BonusLimitActionType = bonusLimitActionType,
                    BonusLimitTimeType = bonusLimitTimeType,
                    CreateTime = DateTime.Now
                };
                BonusLimitPub.Pub(mqBonusLimit);
                //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusLimit), "usertopic.bonuslimit." + mqBonusLimit.MallID, "usertopic");
            }
            catch { }
        }

        /// <summary>
        /// 用户协议确认事件订阅
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="agreementID">协议ID</param>
        /// <param name="agreementVersionName">协议版本名称</param>
        /// <param name="createTime">协议确认时间</param>
        public static void SendUserAgreementConfirmMQ(long mallID, long userID, long agreementID, string agreementVersionName, DateTime createTime)
        {
            try
            {
                Mc.ClientUser.MQ.Model.MQUserAgreementConfirm mqUserAgreementConfirm = new Mc.ClientUser.MQ.Model.MQUserAgreementConfirm()
                {
                    MallID = mallID,
                    UserID = userID,
                    AgreementID = agreementID,
                    AgreementVersionName = agreementVersionName,
                    CreateTime = createTime
                };
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserAgreementConfirm), "usertopic.useragreementconfirm." + mqUserAgreementConfirm.MallID, "usertopic");
            }
            catch { }
        }

        /// <summary>
        /// 解绑用户SNS关系
        /// </summary>
        /// <param name="projectConfig">项目配置</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="openID">OpenID</param>
        /// <param name="snsType">第三方平台类型</param>
        /// <param name="isDelAll">是否删除所有</param>
        /// <returns></returns>
        public static async Task UnBindUserSNSInfo(ProjectConfig projectConfig, long mallID, long userID, string openID, SNSType snsType, bool isDelAll = false)
        {
            //要执行操作的用户SNS关系
            List<UserSNSInfo> userSNSInfoList = new List<UserSNSInfo>();

            if (isDelAll)
            {
                var usersnsinfo_uid_list = await userSNSInfoRepo.GetListAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UserID == userID && t.Status == Status.Normal);
                if (usersnsinfo_uid_list?.Count > 0)
                {
                    userSNSInfoList.AddRange(usersnsinfo_uid_list);
                }
                var usersnsinfo_openid_list = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == openID && t.Status == Status.Normal);
                if (usersnsinfo_openid_list?.Count > 0)
                {
                    userSNSInfoList.AddRange(usersnsinfo_openid_list);
                }
            }
            else
            {
                List<long> mallIDList = new List<long>();
                //支付宝退出商场组查询
                if (snsType == SNSType.AliPay)
                {
                    mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(mallID);
                }
                else
                {
                    mallIDList = projectConfig.IDList;
                }
                var usersnsinfo_uid_list = await userSNSInfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.UserID == userID && t.Status == Status.Normal && t.SNSEnum == snsType);
                if (usersnsinfo_uid_list?.Count > 0)
                {
                    userSNSInfoList.AddRange(usersnsinfo_uid_list);
                }
                var usersnsinfo_openid = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == openID && t.Status == Status.Normal && t.SNSEnum == snsType);
                if (usersnsinfo_openid != null)
                {
                    userSNSInfoList.Add(usersnsinfo_openid);
                }
            }
            // 20241104 美团点评不做解绑处理
            if (userSNSInfoList?.Count > 0)
            {
                userSNSInfoList = userSNSInfoList.Where(x => x.SNSEnum != SNSType.MeiTuanByMT && x.SNSEnum != SNSType.MeiTuanByDP && x.SNSEnum != SNSType.DouyinByLaike).ToList();
            }

            if (userSNSInfoList?.Count > 0)
            {
                //防重复执行ID集合
                var exeIDList = new List<long>();
                foreach (var userSNSInfo in userSNSInfoList)
                {
                    //执行过的数据直接跳过
                    if (exeIDList.Contains(userSNSInfo.ID))
                    {
                        continue;
                    }
                    //添加到执行ID集合
                    exeIDList.Add(userSNSInfo.ID);

                    //删除小程序关联关系
                    if (userSNSInfo.SNSEnum == SNSType.WeiXin)
                    {
                        //await wXOpenidAndMimiRepo.UpdateManyAsync(t => t.MallID == userSNSInfo.MallID && t.OpenID == userSNSInfo.OauthID && t.Status == Status.Normal, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
                        var wXOpenidAndMimiList = await wXOpenidAndMimiRepo.GetListAsync(t => t.MallID == userSNSInfo.MallID && t.OpenID == userSNSInfo.OauthID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                        if (wXOpenidAndMimiList?.Count > 0)
                        {
                            foreach (var wxMimi in wXOpenidAndMimiList)
                            {
                                await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.ID == wxMimi.ID,
                                    WXOpenidAndMimiRepo.Update.Set(t => t.Status, Status.Deleted)
                                    .Set(t => t.LogicID, wxMimi.ID)
                                    .Set(t => t.UpdateTime, DateTime.Now));
                            }
                        }
                    }

                    #region 第三方会员绑定解绑任务
                    //删除UserSNSInfo关系时解绑支付宝会员卡
                    if (userSNSInfo.SNSEnum == SNSType.AliPay || userSNSInfo.SNSEnum == SNSType.Yunshanfu
                        || (userSNSInfo.SNSEnum == SNSType.WeiXin && await WxMemberCardBusiness.CheckWxMemberCardConfigIsOpen(userSNSInfo.MallID)))
                    {
                        var tpmbTask = new Entity.Task.ThirdPartMemberBindTask()
                        {
                            MallID = userSNSInfo.MallID,
                            OldUserID = userSNSInfo.UserID,
                            OpenID = userSNSInfo.OauthID,
                            IsDelCard = true,
                            SNSType = userSNSInfo.SNSEnum
                        };
                        await thirdPartMemberBindTaskRepo.InsertAsync(tpmbTask);
                    }
                    #endregion

                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfo.ID,
                        UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                        .Set(t => t.LogicID, userSNSInfo.ID)
                        .Set(t => t.UpdateTime, DateTime.Now));

                    #region SNS用户绑定事件发布订阅
                    UserBusniess.SendUserSNSInfoMQ(userSNSInfo, true);
                    #endregion
                }
            }
        }

        /// <summary>
        /// 修改线上用户手机号
        /// </summary>
        /// <param name="projectConfig"></param>
        /// <param name="mall"></param>
        /// <param name="mallCard"></param>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="newMobile"></param>
        /// <param name="oldMobile"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeOnlineUserMobile(ProjectConfig projectConfig, Mc.Mall.Entity.Mall mall, MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator)
        {
            DateTime curTime = DateTime.Now;
            ResponseModel res = new ResponseModel();

            //更改用户手机号
            var user = await userRepo.FindOneAndUpdateAsync(t => t.ID == userid, UserRepo.Update.Set("Mobile", newMobile).Set(t => t.UpdateTime, DateTime.Now));

            if (mallCard != null)
            {
                //修改会员手机号
                await mallCardRepo.UpdateManyAsync(t => t.UID == userid && projectConfig.IDList.Contains(t.MallID) && t.Status != Status.Deleted, MallCardRepo.Update.Set("Mobile", newMobile).Set(t => t.UpdateTime, curTime));
            }
            else
            {
                //不存在会员时，查询是否有失败的异步开卡并修改手机号
                await addMemberRepo.UpdateManyAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UID == userid && t.SyncState == Mc.ClientUser.Enum.SyncState.Fail, AddMemberRepo.Update.Set(t => t.Mobile, newMobile).Set(t => t.UpdateTime, curTime));
            }

            //更改其他业务中的手机号

            //记录变更日志
            await changeMobileHistoryRepo.InsertAsync(new ChangeMobileHistory()
            {
                MallID = mallid,
                UserID = userid,
                NewMobile = newMobile,
                OldMobile = oldMobile,
                Updator = string.IsNullOrEmpty(updator) ? user.NickName : updator,
                UpdatorID = updatorID,
                Remark = ""
            });

            #region 用户手机号变更事件发布订阅
            //用户手机号变更事件埋点
            try
            {
                ClientUser.MQ.Model.MQUserMobileChange mqMobileChange = new ClientUser.MQ.Model.MQUserMobileChange()
                {
                    MallID = mallid,
                    GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                    UserID = user.ID,
                    ProjectType = user.ProjectType,
                    OldMobile = oldMobile,
                    NewMobile = newMobile,
                    CreateTime = DateTime.Now,
                    Updator = string.IsNullOrEmpty(updator) ? user.NickName : updator,
                    UpdatorID = updatorID,
                    Remark = ""
                };
                //UserMobileChangePub.Pub(mqMobileChange);
                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMobileChange), "usertopic.usermobilechange." + mallid, "usertopic");
            }
            catch (Exception ex)
            {

            }
            #endregion
            return res;
        }

        public static async Task<User> GetUser(long mallID, long userID, string mobile, string openID, SNSType snsType)
        {
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                return null;
            }

            User user = null;
            if (userID > 0)
            {
                user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == userID);
            }
            else if (!string.IsNullOrEmpty(mobile))
            {
                user = await userRepo.GetAsync(t => t.Mobile == mobile && t.ProjectType == projectConfig.ID && t.Status == Status.Normal);
                if (user != null)
                {
                    return user;
                }

                user = await userRepo.GetAsync(t => t.Mobile == mobile && t.ProjectType == projectConfig.ID && t.Status == Status.Freezed);
            }
            else if (!string.IsNullOrEmpty(openID) && snsType > 0)
            {
                var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == openID
                      && t.MallID == mallID
                      && t.SNSEnum == snsType
                      && t.Status == Status.Normal);

                if (userSNSInfo == null)
                {
                    return null;
                }

                user = await userRepo.GetAsync(x => x.ProjectType == projectConfig.ID && x.ID == userSNSInfo.UserID);
            }

            return user;
        }

        /// <summary>
        /// 用户登录事件订阅
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <param name="loginTime"></param>
        /// <param name="loginWay"></param>
        /// <param name="token"></param>
        public static void SendUserLoginMQ(long projectType, long mallId,long userId,string mobile,DateTime loginTime,Enum.UserLoginWays loginWay,string token)
        {
            try
            {
                Mc.ClientUser.MQ.Model.MQUserLogin mqUserLogin = new Mc.ClientUser.MQ.Model.MQUserLogin()
                {
                    MallID = mallId,
                    UserID = userId,
                    ProjectType = projectType,
                    Mobile = mobile,
                    LoginTime = loginTime,
                    LoginWay= loginWay,
                    Token=token
                };

                UserLoginPub.Pub(mqUserLogin);
            }
            catch { }
        }

        public static void SendUserChangeStatusMQ(long projectType, long mallId, long userId, string mobile, DateTime time, Status status, string remark,string updator,long updatorID)
        {
            try
            {
                Mc.ClientUser.MQ.Model.MQUserChangeStatus mqUserCS = new MQ.Model.MQUserChangeStatus()
                {
                    ProjectType = projectType,
                    MallID = mallId,
                    UserID = userId,
                    Mobile = mobile,
                    UpdateStatus = status,
                    UpdatorID = updatorID,
                    Updator = updator,
                    CreateTime = time,
                    Remark = remark
                };

                UserChangeStatusPub.Pub(mqUserCS);
            }
            catch { }
        }
    }
}
