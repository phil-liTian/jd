
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Code;
using Mc.ClientUser.EBService.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 用户服务
    /// </summary>
    public static class UserService
    {
        #region 仓储
        private static SMSVCodeRepo smsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SMSVCodeRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        //public static UserTokenRepo userTokenRepo = new UserTokenRepo();

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallCardSettingRepo mallcardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        //private static WeixinMpConfigRepo weixinMpConfig
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<WeixinMpConfigRepo>();
        //    }
        //}

        //private static ReadLogRepo readlogRepo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<ReadLogRepo>();
        //    }
        //}

        //private static NotificationRepo notificationRepo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<NotificationRepo>();
        //    }
        //}

        private static FavoriteRep favoritecsRep
        {
            get
            {
                return RepositoryContainer.Resolve<FavoriteRep>();
            }
        }

        private static CheckinStatisticsRepo checkinStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinStatisticsRepo>();
            }
        }

        private static CheckinActivityStatisticsRepo checkinActivityStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityStatisticsRepo>();
            }
        }

        private static CheckinRepo checkinRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinRepo>();
            }
        }

        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static UserGiftPackageRepo userGiftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserGiftPackageRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        private static CheckinActivityRepo checkinActivityRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CheckinActivityRepo>();
            }
        }
        private static ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }

        private static ShippingAddressRepo shippingAddressRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShippingAddressRepo>();
            }
        }

        private static WxUserInfoRepo wxUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxUserInfoRepo>();
            }
        }

        private static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }

        private static WXOpenidAndMimiRepo wXOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static PwdLoginCheckRepo pwdLoginCheckRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PwdLoginCheckRepo>();
            }
        }
        private static LightUserRepo lightUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<LightUserRepo>();
            }

        }
        private static UserLoginOffHistoryRepo userLoginOffHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserLoginOffHistoryRepo>();
            }

        }
        private static UserLoginLogRepo userLoginLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserLoginLogRepo>();
            }

        }
        private static ChangeMobileBusTaskRepo changeMobileBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileBusTaskRepo>();
            }
        }

        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }

        }

        private static WxMemberUserSNSInfoRepo wxMemberUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberUserSNSInfoRepo>();
            }

        }
        private static GiftPackageRepo giftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftPackageRepo>();
            }

        }

        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }

        }

        private static DouyinUserSNSInfoRepo douyinUserSnsInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
            }

        }

        private static MallCardSNSTaskRepo mallCardSnsTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }

        }

        private static DouyinMemberCardConfigRepo douyinMemberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();
            }

        }

        private static UserRiskCenterDisposeConfigRepo userRiskCenterDisposeConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRiskCenterDisposeConfigRepo>();
            }
        }

        #endregion
        /// <summary>
        /// Get用户
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<UserGetResponse> GetUser(UserGetRequest request)
        {
            UserGetResponse res = new UserGetResponse();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            Mall.Entity.User user = null;

            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            }
            else if (request.UID != 0)
            {
                user = await userContext.GetUser(request.MallID, request.UID);
            }
            else if (!string.IsNullOrWhiteSpace(request.OpenID) && request.SNSType > 0)
            {
                user = await userContext.GetUserByOpenID(request.MallID, request.OpenID, request.SNSType);
            }

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                user.Avatar = CommonBLL.DefaultAvatar;
            }

            res.Data = ModelConverter.ConvertObject<Mall.Entity.User, UserCModel>(user);
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                res.Data.IsHasPwd = true;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

            if (userSnsInfo != null)
            {
                res.Data.OpenID = userSnsInfo.OauthID;
                res.Data.AppID = userSnsInfo.APPID;
            }

            //只查询用户
            if (request.IsQueryOnlyUser)
            {
                return res;
            }
            #region 用户资料
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo == null)
            {
                return res;
            }
            res.Data.UserName = userinfo.UserName;
            res.Data.Gender = userinfo.Gender.HasValue ? userinfo.Gender.Value : GenderType.Unknown;
            res.Data.Gender_New = userinfo.Gender;
            res.Data.Age = userinfo.Age.HasValue ? userinfo.Age.Value : 0;
            res.Data.Age_New = userinfo.Age;
            res.Data.Birthday = userinfo.Birthday;
            if (res.Data.Birthday.HasValue)
            {
                //生日填写过的以生日为准计算年龄
                var nowNum = 0;
                var birNum = 0;
                if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                    int.TryParse(res.Data.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                {
                    res.Data.Age = (nowNum - birNum) / 10000;
                    res.Data.Age_New = (nowNum - birNum) / 10000;
                }
            }
            //出生年份有值的以出生年份为准计算年龄
            if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
            {
                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                res.Data.Age_New = res.Data.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
            }
            res.Data.IDNum = userinfo.IDNum;
            res.Data.Email = userinfo.Email;
            res.Data.Education = userinfo.Education;
            res.Data.Marital = userinfo.Marital;
            res.Data.HasChildren = userinfo.HasChildren;
            res.Data.ChildrenCount = userinfo.ChildrenCount.HasValue ? userinfo.ChildrenCount.Value : 0;
            res.Data.ChildrenCount_New = userinfo.ChildrenCount;
            res.Data.ProvinceID = userinfo.ProvinceID;
            res.Data.Province = userinfo.Province;
            res.Data.CityID = userinfo.CityID;
            res.Data.City = userinfo.City;
            res.Data.DistrictsID = userinfo.DistrictsID;
            res.Data.Districts = userinfo.Districts;
            res.Data.ProvincialAreas = userinfo.ProvincialAreas;
            res.Data.Address = userinfo.Address;
            res.Data.Business = userinfo.Business;
            res.Data.Income = userinfo.Income;
            res.Data.Conveyance = userinfo.Conveyance;
            res.Data.Wechat = userinfo.Wechat;
            res.Data.Reference = userinfo.Reference;
            res.Data.InviteCode = userinfo.InviteCode;
            res.Data.HobbyList = userinfo.HobbyList;
            res.Data.ThirdCardNo = userinfo.ThirdCardNo;
            res.Data.IsPostal = userinfo.IsPostal.HasValue ? userinfo.IsPostal.Value : false;
            res.Data.IsPostal_New = userinfo.IsPostal.HasValue ? userinfo.IsPostal : null;
            res.Data.FocusInfoList = userinfo.FocusInfoList;
            res.Data.AcceptInfoTypeList = userinfo.AcceptInfoTypeList;
            res.Data.ShoppingInterestList = userinfo.ShoppingInterestList;
            res.Data.ActiveInterestList = userinfo.ActiveInterestList;
            res.Data.CarNO = userinfo.CarNO;
            res.Data.CredentialsType = userinfo.CredentialsType;
            res.Data.Credentials = userinfo.Credentials;
            res.Data.ChildrenBirthday1 = userinfo.ChildrenBirthday1;
            res.Data.ChildrenBirthday2 = userinfo.ChildrenBirthday2;
            res.Data.ChildrenBirthday3 = userinfo.ChildrenBirthday3;
            res.Data.Remark1 = userinfo.Remark1;
            res.Data.Remark2 = userinfo.Remark2;
            res.Data.Remark3 = userinfo.Remark3;
            res.Data.Remark4 = userinfo.Remark4;
            res.Data.Remark5 = userinfo.Remark5;
            res.Data.Remark6 = userinfo.Remark6;
            res.Data.Remark7 = userinfo.Remark7;
            res.Data.Remark8 = userinfo.Remark8;
            res.Data.Remark9 = userinfo.Remark9;
            res.Data.Remark10 = userinfo.Remark10;
            res.Data.Remark11 = userinfo.Remark11;
            res.Data.Remark12 = userinfo.Remark12;
            res.Data.Remark13 = userinfo.Remark13;
            res.Data.Remark14 = userinfo.Remark14;
            res.Data.Remark15 = userinfo.Remark15;
            res.Data.Remark16 = userinfo.Remark16;
            res.Data.Remark17 = userinfo.Remark17;
            res.Data.Remark18 = userinfo.Remark18;
            res.Data.Remark19 = userinfo.Remark19;
            res.Data.Remark20 = userinfo.Remark20;
            #endregion

            #region 用户曾注销标记
            var userLoginOffHistory =await userLoginOffHistoryRepo.GetByMobile(user.ProjectType,user.Mobile);
            if (userLoginOffHistory != null)
            {
                res.Data.IsLoginOffOnce = true;
                res.Data.LastLoginOffTime = userLoginOffHistory.CreateTime;
            }

            #endregion

            return res;
        }

        /// <summary>
        /// Get用户(仅返回用户基础信息)
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<UserGetSimpleResponse> GetUserSimple(UserGetRequest request)
        {
            UserGetSimpleResponse res = new UserGetSimpleResponse();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            Mall.Entity.User user = null;

            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            }
            else if (request.UID != 0)
            {
                user = await userContext.GetUser(request.MallID, request.UID);
            }
            else if (!string.IsNullOrWhiteSpace(request.OpenID) && request.SNSType > 0)
            {
                user = await userContext.GetUserByOpenID(request.MallID, request.OpenID, request.SNSType);
            }

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                user.Avatar = CommonBLL.DefaultAvatar;
            }

            res.Data = ModelConverter.ConvertObject<Mall.Entity.User, UserSimpleCModel>(user);
          
            return res;
        }
        /// <summary>
        /// 获取用户信息For 开放接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserForOpenResponse> GetUserForOpen(GetUserForOpenRequest request)
        {
            GetUserForOpenResponse res = new GetUserForOpenResponse();
            res.Data = new UserCModelForOpen();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.UID == 0 && string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            User user = null;

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            if (request.UID != 0)
            {
                user = await userContext.GetUser(request.MallID, request.UID);
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            }

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            res.Data.UID = user.ID;
            res.Data.NickName = user.NickName;
            res.Data.Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar);
            res.Data.Mobile = user.Mobile;
            res.Data.UserCreateTime = user.CreateTime;

            var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo != null)
            {
                res.Data.UserName = userinfo.UserName;
                res.Data.Gender = userinfo.Gender;
                res.Data.Age = userinfo.Age.HasValue ? userinfo.Age.Value : 0;
                res.Data.Birthday = userinfo.Birthday;
                if (res.Data.Birthday.HasValue)
                {
                    //生日填写过的以生日为准计算年龄
                    var nowNum = 0;
                    var birNum = 0;
                    if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                        int.TryParse(res.Data.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                    {
                        res.Data.Age = (nowNum - birNum) / 10000;
                    }
                }
                //出生年份有值的以出生年份为准计算年龄
                if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
                {
                    var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                    res.Data.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
                }
                res.Data.Birthday = userinfo.Birthday;
                res.Data.IDNum = userinfo.IDNum;
                res.Data.Email = userinfo.Email;
                res.Data.Education = userinfo.Education;
                res.Data.Marital = userinfo.Marital;
                res.Data.HasChildren = userinfo.HasChildren;
                res.Data.ProvinceID = userinfo.ProvinceID;
                res.Data.Province = userinfo.Province;
                res.Data.CityID = userinfo.CityID;
                res.Data.City = userinfo.City;
                res.Data.DistrictsID = userinfo.DistrictsID;
                res.Data.Districts = userinfo.Districts;
                res.Data.ProvincialAreas = userinfo.ProvincialAreas;
                res.Data.Address = userinfo.Address;
                res.Data.Business = userinfo.Business;
                res.Data.Income = userinfo.Income;
                res.Data.Conveyance = userinfo.Conveyance;
                res.Data.Wechat = userinfo.Wechat;
                res.Data.Reference = userinfo.Reference;
                res.Data.InviteCode = userinfo.InviteCode;
                res.Data.HobbyList = userinfo.HobbyList;
                res.Data.ThirdCardNo = userinfo.ThirdCardNo;
                res.Data.IsPostal = userinfo.IsPostal.HasValue ? userinfo.IsPostal.Value : false;
                res.Data.FocusInfoList = userinfo.FocusInfoList;
                res.Data.AcceptInfoTypeList = userinfo.AcceptInfoTypeList;
                res.Data.ShoppingInterestList = userinfo.ShoppingInterestList;
                res.Data.ActiveInterestList = userinfo.ActiveInterestList;
                res.Data.CarNO = userinfo.CarNO;
                res.Data.CredentialsType = userinfo.CredentialsType;
                res.Data.Credentials = userinfo.Credentials;
                res.Data.ChildrenBirthday1 = userinfo.ChildrenBirthday1;
                res.Data.ChildrenBirthday2 = userinfo.ChildrenBirthday2;
                res.Data.ChildrenBirthday3 = userinfo.ChildrenBirthday3;
                res.Data.Remark1 = userinfo.Remark1;
                res.Data.Remark2 = userinfo.Remark2;
                res.Data.Remark3 = userinfo.Remark3;
                res.Data.Remark4 = userinfo.Remark4;
                res.Data.Remark5 = userinfo.Remark5;
                res.Data.Remark6 = userinfo.Remark6;
                res.Data.Remark7 = userinfo.Remark7;
                res.Data.Remark8 = userinfo.Remark8;
                res.Data.Remark9 = userinfo.Remark9;
                res.Data.Remark10 = userinfo.Remark10;
                res.Data.Remark11 = userinfo.Remark11;
                res.Data.Remark12 = userinfo.Remark12;
                res.Data.Remark13 = userinfo.Remark13;
                res.Data.Remark14 = userinfo.Remark14;
                res.Data.Remark15 = userinfo.Remark15;
                res.Data.Remark16 = userinfo.Remark16;
                res.Data.Remark17 = userinfo.Remark17;
                res.Data.Remark18 = userinfo.Remark18;
                res.Data.Remark19 = userinfo.Remark19;
                res.Data.Remark20 = userinfo.Remark20;
            }

            MallCard mallcard = await userContext.GetMallCard(request.MallID, user.ID, isrealBonus: request.ISRealBonus);
            if (mallcard != null)
            {
                res.Data.SyncState = SyncState.Success;
                res.Data.CardID = mallcard.ID;
                res.Data.CardNo = mallcard.CardNo;
                res.Data.ThirdCardID = mallcard.RefID;
                res.Data.Bonus = mallcard.Bonus;
                res.Data.CardTypeID = mallcard.CardTypeID.HasValue ? mallcard.CardTypeID.Value : 0;
                res.Data.CardTitle = mallcard.CardTitle;
                res.Data.MallCardApplyTime = mallcard.ApplyTime;
                res.Data.BusinessSourceID = mallcard.BusinessSourceID;
                res.Data.BusinessSourceData = mallcard.BusinessSourceData;
                res.Data.SourceMallID = mallcard.SourceMallID;
                res.Data.HjProjectID = mallcard.HjProjectID;
                res.Data.HjProjectName = "";
                if (mallcard.HjProjectID != null)
                {
                    if (mallcard.HjProjectID.Value > 0)
                    {
                        var hjMallItem = await mallRepo.GetAsync(g => g.ID == mallcard.HjProjectID.Value, includeFieldExp: p => new { p.ID, p.Name });
                        res.Data.HjProjectName = hjMallItem?.Name ?? "";
                    }
                }


                //获取会员卡样
                if (mallcard.CardTypeID.HasValue)
                {
                    var membercardconfig = await userContext.GetMemberCardConfig(mallcard.CardTypeID.Value);
                    if (membercardconfig != null)
                    {
                        res.Data.CardTitle = membercardconfig.Title;
                        res.Data.CardCode = membercardconfig.Code;
                    }
                }
            }
            else
            {
                AddMember addmember = null;
                if (request.UID != 0)
                {
                    addmember = await addMemberRepo.GetAsync(t => (t.UID == request.UID) && t.MallID == request.MallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                }
                else if (!string.IsNullOrEmpty(request.Mobile))
                {
                    addmember = await addMemberRepo.GetAsync(t => (t.Mobile == request.Mobile) && t.MallID == request.MallID && t.MallCardID == 0 && t.Status == Mall.Enum.Status.Normal);
                }

                if (addmember != null)
                {
                    res.Data.SyncState = addmember.SyncState;
                }
                else
                {
                    res.Data.SyncState = SyncState.NotExis;
                }
            }

            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

            if (usersnsinfo != null)
            {
                res.Data.WXOPenID = usersnsinfo.OauthID;
                res.Data.AppID = usersnsinfo.APPID;
            }
            //查询指定的SNS平台是否开卡
            if (request.MallCardSNStype.HasValue && mallcard != null)
            {
                var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.SNSType == request.MallCardSNStype && t.Status == Status.Normal);
                if (mallcardsns != null)
                {
                    res.Data.IsMallCardSNSBind = true;
                }
            }


            return res;
        }
        /// <summary>
        /// 用户绑定手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UserBindMobile(UserBindMobileRequest request)
        {
            ResponseModel res = new ResponseModel();

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            long userid = 0;
            if (user != null)
            {
                res.Code = Mc.Mall.Code.CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            else
            {
                User userhas = null;
                if (request.UID != 0)
                {
                    userhas = await userRepo.GetAsync(t => t.ID == request.UID);
                }
                else if (!string.IsNullOrEmpty(request.OauthID))
                {
                    UserSNSInfo usersnsinfo = null;
                    if (request.SNSType == SNSType.WeiXin)
                    {
                        usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == request.OauthID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                    }
                    else if (request.SNSType == SNSType.WeChatMiniProgram)
                    {
                        //UserSNSInfo usersnsinfowx = null;
                        //UserSNSInfo usersnsinfomini = null;
                        //usersnsinfowx = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin);
                        var usersnsinfomini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.MiniOpenID == request.OauthID && t.Status == Mall.Enum.Status.Normal);
                        if (usersnsinfomini != null)
                        {
                            usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == usersnsinfomini.OpenID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                        }
                        //兼容老版本小程序代码
                        else if (request.UID == 0 && request.SNSType == SNSType.WeChatMiniProgram)
                        {
                            usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == request.OauthID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                        }
                    }

                    if (usersnsinfo == null)
                    {
                        res.Code = Mc.Mall.Code.CodeEnum.UserIsNull.GetValue();
                        res.Message = Mc.Mall.Code.CodeEnum.UserIsNull.GetDesc();
                        return res;
                    }
                    userhas = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID);
                }
                if (userhas == null)
                {
                    res.Code = Mc.Mall.Code.CodeEnum.UserIsNull.GetValue();
                    res.Message = Mc.Mall.Code.CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
                userid = userhas.ID;
                userhas.Mobile = request.Mobile;
                await userRepo.UpdateOneAsync(t => t.ID == userhas.ID, UserRepo.Update.Set("Mobile", userhas.Mobile).Set("MobileVerStatus", MobileVerStatus.Authenticated));

                var mallcard = await userContext.GetMallCard(userhas.MallID, userhas.ID);
                //var mallcard = await mallCardRepo.GetAsync(t => t.MallID == userhas.MallID && t.UID == userhas.ID && t.IsBindUser == true && t.Status == Status.Normal);
                if (mallcard != null)
                {
                    mallcard.Mobile = userhas.Mobile;
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("Mobile", userhas.Mobile));
                }

                await UserGiftPackageBusiness.GiveGiftPackage(userhas.MallID, userhas.ID, Mall.Enum.GiftPackageType.Register);

            }

            return res;
        }
        /// <summary>
        ///修改用户手机
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeUserMobile(ChangeUserMobileRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            //判断锁
            string changeMobileKey = string.Format("{0}{1}", request.MallID, request.UID);
            var isExistByChangeMobile = await UniqueIndexCache.Instance.ExistByOneDays(1, changeMobileKey);
            if (isExistByChangeMobile)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "任务执行中，请勿重复提交";
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            //手机号获取修改手机号业务任务
            var changeMobileBusTask = await userContext.GetChangeMobileBusTaskByMobile(request.MallID, request.Mobile);
            if (changeMobileBusTask != null && changeMobileBusTask.UserID != request.UID)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }

            //用户ID获取修改手机号业务任务
            var changeMobileBusTaskByUserID = await userContext.GetChangeMobileBusTaskByUserID(request.MallID, request.UID);
            if (changeMobileBusTaskByUserID != null && changeMobileBusTaskByUserID.NewMobile != request.Mobile)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
                res.Code = -1;
                res.Message = "任务执行中，请勿重复提交";
                return res;
            }

            var user = await userContext.GetUserByID(request.MallID, request.UID);
            if (user == null)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = "用户不存在";
                return res;
            }

            var userhas = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            if (userhas != null)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }

            var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == request.MallID && t.UID == user.ID && t.IsBindUser == true && t.Status != Status.Deleted);
            if (mallCardList?.Count > 1)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
                //会员卡异常
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "线上会员卡异常";
                return res;
            }

            var mallCard = await userContext.GetMallCard(request.MallID, request.UID);
            //查询不到正常的会员&&存在冻结会员，使用冻结会员数据（只存在一条冻结会员的情况）
            if (mallCard == null && mallCardList?.Count > 0)
            {
                mallCard = mallCardList[0];
            }

            if (mallCard == null)
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);

                //不存在会员时，查询是否有失败的异步开卡并修改手机号
                var addMember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.UID == user.ID && t.SyncState == SyncState.Processing, readPreference: ReadPreference.PrimaryPreferred);
                if (addMember != null)
                {
                    //会员卡异常
                    res.Code = CodeEnum.MallCardOpenProcessing.GetValue();
                    res.Message = CodeEnum.MallCardOpenProcessing.GetDesc();
                    return res;
                }

                //修改手机号
                await UserBusniess.ChangeOnlineUserMobile(projectConfig, mall, null, request.MallID, user.ID, request.Mobile, user.Mobile, request.UpdatorID, request.Updator);

                return res;
            }

            var changeMobileBusTaskEntity = new Entity.Task.ChangeMobileBusTask()
            {
                MallID = request.MallID,
                UserID = request.UID,
                OldMobile = user.Mobile,
                NewMobile = request.Mobile,
                IsLocked = true,
                CreatorID = request.UpdatorID,
                Creator = request.Updator
            };
            //TODO 写入修改手机号异步处理任务
            await changeMobileBusTaskRepo.InsertAsync(changeMobileBusTaskEntity);

            var result = await userContext.ChangeUserMobile(mallCard, request.MallID, request.UID, request.Mobile, user.Mobile, request.UpdatorID, request.Updator);

            res.Code = result.DStatus;
            res.Message = result.Message;

            if (result.DStatus == 1)
            {
                await UserBusniess.ChangeOnlineUserMobile(projectConfig, mall, mallCard, request.MallID, user.ID, request.Mobile, user.Mobile, request.UpdatorID, request.Updator);
                await changeMobileBusTaskRepo.DeleteOneAsync(t => t.ID == changeMobileBusTaskEntity.ID);
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
            }
            //接口超时
            else if (result.DStatus == CodeEnum.TimeOut.GetValue())
            {
                //TODO 修改手机号异步处理任务为解锁状态-等待异步任务执行
                await changeMobileBusTaskRepo.UpdateOneAsync(t => t.ID == changeMobileBusTaskEntity.ID, ChangeMobileBusTaskRepo.Update.Set(t => t.IsLocked, false).Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                //TODO 修改手机号异步处理任务状态失败
                await changeMobileBusTaskRepo.UpdateOneAsync(t => t.ID == changeMobileBusTaskEntity.ID,
                    ChangeMobileBusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail).Set(t => t.ErrMessage, res.Message).Set(t => t.UpdateTime, DateTime.Now));
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
            }

            return res;
        }
        /// <summary>
        /// 检查新手机号是否已使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeUserMobileCheck(ChangeUserMobileCheckRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            if (user != null)
            {
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            return res;
        }
        /// <summary>
        /// Post用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Obsolete("此方法废弃")]
        public static async Task<UserPostResponse> PostUser(UserPostRequestV2 request)
        {
            UserPostResponse res = new UserPostResponse();
            if (request == null || request.UserPostCModel == null || request.UserPostCModel.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.UserPostCModel.MallID);

            //if (request == null || request.UserCModel.ID == 0)
            //{
            //    res.Code = CodeEnum.ParamsError.GetValue(); 
            //    res.Message = CodeEnum.ParamsError.GetDesc();
            //    return res;
            //}
            if (request.UserPostCModel.ID == 0)
            {
                if (string.IsNullOrEmpty(request.UserPostCModel.Mobile))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.UserPostCModel.MallID));
                if (projectConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—projectConfig不存在";
                    return res;
                }

                //判断user数据是否存在
                string key = string.Format("{0}{1}", projectConfig.ID, request.UserPostCModel.Mobile);
                var isexis = await UniqueIndexCache.Instance.Exist(1, key);
                if (isexis)
                {
                    res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                    res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                    return res;
                }
                var hasuser = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == request.UserPostCModel.Mobile && (t.Status == Mall.Enum.Status.Normal || t.Status == Status.Freezed), readPreference: ReadPreference.PrimaryPreferred);
                if (hasuser != null)
                {
                    res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                    res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                    return res;
                }

                if (!string.IsNullOrEmpty(request.UserPostCModel.NewPwd))
                {
                    request.UserPostCModel.NewPwd = Common.StrToMd5(request.UserPostCModel.NewPwd);
                }

                var userid = await userRepo.CreateIncIDAsync();
                request.UserPostCModel.ID = userid;

                User user = new Mall.Entity.User() { ID = userid, ProjectType = projectConfig.ID, MallID = request.UserPostCModel.MallID, Mobile = request.UserPostCModel.Mobile, Pwd = request.UserPostCModel.NewPwd, DataSource = request.UserPostCModel.DataSource, IP = request.UserPostCModel.IP, BusinessSourceID = request.UserPostCModel.BusinessSourceID, BusinessSourceData = request.UserPostCModel.BusinessSourceData };
                var resuser = await UserBusniess.AddUser(user);
                if (resuser.Code != 1)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = resuser.Message;
                    return res;
                }
                if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                {
                    await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserPostCModel.OpenID, request.UserPostCModel.SNSType, appID: request.UserPostCModel.AppID);
                }

                var userinfo = new UserInfo();
                userinfo.UID = user.ID;
                userinfo.ProjectType = user.ProjectType;
                userinfo.MallID = user.MallID;
                //生成userinfo
                var hasuserinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID && t.Status == Status.Normal);
                if (hasuserinfo != null)
                {
                    userinfo = hasuserinfo;
                }

                try
                {
                    ///用户确认用户协议
                    //await AgreementService.UserAgreementConfirm(new UserAgreementConfirmRequest() { MallID = request.UserPostCModel.MallID, UserID = user.ID });
                    await AgreementV2Service.UserAgreementConfirmV2(new UserAgreementConfirmV2Request() { MallID = request.UserPostCModel.MallID, UserID = user.ID });
                }
                catch { }

                //userinfo.MallID = request.UserPostCModel.MallID;

                //userinfo.ProjectType = user.ProjectType;
                await UserInfoBusiness.MergeUserInfo(request.UserPostCModel.MallID, userinfo, request.UserInfo);
                if (userinfo.ID == 0)
                {
                    userinfo.MallID = request.UserPostCModel.MallID;
                    userinfo.ProjectType = projectConfig.ID;
                    await userInfoRepo.InsertAsync(userinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    await userInfoRepo.UpdateOneAsync(t => t.ID == user.ID, userinfo);
                }

                await UserBusniess.PerfectUserInfoBonus(request.UserPostCModel.MallID, userinfo, isOpenCard: true, isSendMQPerfectUserInfo: false);

                res.Data = user.ID;
            }
            else
            {
                //更改
                var user = await userContext.GetUser(request.UserPostCModel.MallID, request.UserPostCModel.ID);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                    res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                    return res;
                }
                //user.Name = request.UserCModel.Name;
                user.NickName = !string.IsNullOrWhiteSpace(request.UserPostCModel.NickName) ? request.UserPostCModel.NickName : user.NickName;
                user.Avatar = !string.IsNullOrWhiteSpace(request.UserPostCModel.Avatar) ? request.UserPostCModel.Avatar : user.Avatar;
                //user.IDNum = request.UserCModel.IDNum;
                //user.Gender = request.UserCModel.Gender;

                //2021-04-30 不应该出现这种接口直接修改用户手机号并没有任何验证的方式
                //user.Mobile = !string.IsNullOrWhiteSpace(request.UserPostCModel.Mobile) ? request.UserPostCModel.Mobile : user.Mobile; //request.UserPostCModel.Mobile;

                //user.MallcooNo = !string.IsNullOrWhiteSpace(request.UserPostCModel.MallcooNo) ? request.UserPostCModel.MallcooNo : user.MallcooNo;// request.UserPostCModel.MallcooNo;
                //user.Birthday = request.UserCModel.Birthday;
                //user.Address = request.UserCModel.Address;
                user.UpdateTime = DateTime.Now;
                //user.Status = request.UserCModel.Status;
                //user.MallID = request.UserPostCModel.MallID;
                await userContext.UpdateUser(user);
                //更新openid
                if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                {
                    //OauthID不为空的情况下，绑定或更新user和authid之间关系
                    if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                    {
                        await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserPostCModel.OpenID, request.UserPostCModel.SNSType, appID: request.UserPostCModel.AppID);

                        if (request.UserPostCModel.SNSType == SNSType.WeiXin)
                        {
                            //获取微信用户信息
                            var issub = await UserBusniess.WXUserInfoCheck(request.UserPostCModel.MallID, request.UserPostCModel.OpenID, user);
                        }
                    }
                }


                //更新会员信息
                var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserInfo, updatorID: request.UserPostCModel.UpdatorID, updator: request.UserPostCModel.Updator, modifySource: request.ModifySource);
                if (userinfodm.DStatus != 1)
                {
                    res.Code = userinfodm.DStatus;
                    res.Message = userinfodm.Message;
                }
                res.Data = user.ID;

                //var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID);
                //if (userinfo == null)
                //{
                //    userinfo = new UserInfo();
                //}
                //UserInfoBusiness.MergeUserInfo(userinfo, request.UserInfo);
                //userinfo.UpdateTime = DateTime.Now;
                //if (userinfo.UID != 0)
                //{
                //    await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo);
                //}
                //else
                //{
                //    userinfo.UID = user.ID;
                //    await userInfoRepo.InsertAsync(userinfo);
                //}

                ////更新第三方会员系统
                //await UserBusniess.PerfectUserInfoBonus(userinfo.MallID, userinfo);
            }

            return res;
        }
        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> Login(UserLoginCModelRequest request)
        {
            UserLoginCModelResponse res = new UserLoginCModelResponse();

            if (request == null || request.MallID == 0 || (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.OauthID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            //var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID,includeFieldExp:t=>new {t.ID });
            //if (mallcardsetting == null)
            //{
            //    res.Code = CodeEnum.Fail.GetValue();
            //    res.Message = "商场基础配置未完成—mallcardSetting不存在";
            //    return res;
            //}

            //验证码登陆
            if (request.LoginType == LoginType.VCode)
            {
                if (string.IsNullOrEmpty(request.VCode))
                {
                    res.Code = CodeEnum.UserCodeIsNull.GetValue();
                    res.Message = CodeEnum.UserCodeIsNull.GetDesc();
                    return res;
                }

                if (string.IsNullOrWhiteSpace(request.Mobile))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
                //DateTime now = DateTime.Now;
                //var smsHistory = await smsRepo.GetAsync(s => s.Mobile == request.Mobile && s.VCode == request.VCode && s.MallID == request.MallID && s.SMSType == Mc.ClientUser.Enum.SMSType.Login && s.ExpiredTime > now, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                //if (smsHistory == null)
                //{
                //    res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                //    res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                //    return res;
                //}
                //ios审核专用手机号
                if (request.Mobile == "13564310034" && request.VCode == "9527")
                {
                    //return res;
                }
                else
                {
                    DateTime now = DateTime.Now;
                    var loginMobile = request.Mobile.Trim();
                    int loginSmsType = (int)Mc.ClientUser.Enum.SMSType.Login;
                    if (await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, loginMobile, loginSmsType))
                    {
                        res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                        res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                        return res;
                    }
                    var smscode = await smsRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == loginMobile && t.SMSType == Mc.ClientUser.Enum.SMSType.Login && t.ExpiredTime > now && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.CreateTime, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                    if (smscode == null)
                    {
                        res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                        res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                        return res;
                    }
                    else
                    {
                        if (smscode.VCode == request.VCode)
                        {
                            await SmsQuotaCache.Instance.ClearVerifyFailAsync(request.MallID, loginMobile, loginSmsType);
                        }
                        else
                        {
                            await SmsQuotaCache.Instance.IncrVerifyFailAsync(request.MallID, loginMobile, loginSmsType);
                            var failLocked = await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, loginMobile, loginSmsType);
                            if (smscode.CheckNumber >= 5 || failLocked)
                            {
                                await smsRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                                res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                                res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                                return res;
                            }
                            else
                            {
                                await smsRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Inc(t => t.CheckNumber, 1));
                                if (await SmsQuotaCache.Instance.IsVerifyLockedAsync(request.MallID, loginMobile, loginSmsType))
                                {
                                    await smsRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                                    res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                                    res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                                    return res;
                                }
                                res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                                res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                                return res;
                            }
                        }
                    }
                }
            }

            User user = null;
            if (!string.IsNullOrEmpty(request.OauthID) && request.LoginType == LoginType.Other && request.SNSType != SNSType.AliPay)
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == request.SNSType);
                if (usersnsinfo != null)
                {
                    //user.ID = usersnsinfo.UserID;
                    user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfo.UserID && t.Status == Mall.Enum.Status.Normal);
                }
            }
            if (user == null && !string.IsNullOrEmpty(request.Mobile))
            {
                user = await userRepo.GetAsync(r => r.Mobile == request.Mobile && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            }
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }
            //密码登陆
            if (request.LoginType == LoginType.Password)
            {
                DateTime currentTime = DateTime.Now;
                var pwdLoginCheck = await pwdLoginCheckRepo.GetAsync(t => t.UserID == user.ID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                // 锁定中：不 Inc、不刷新 UpdateTime，避免续期
                if (pwdLoginCheck != null && pwdLoginCheck.CheckNumber >= 5 && pwdLoginCheck.UpdateTime.AddMinutes(10) >= currentTime)
                {
                    res.Code = CodeEnum.UserPasswordErrExceedCheckNumber.GetValue();
                    // 锁定窗口内剩余时长随最后失败时间变化（0~10分钟不定），不复述固定"10分钟"；具体锁定时长不外泄
                    res.Message = "输错密码次数太多了，请稍后再试或改用短信验证码登录";
                    return res;
                }

                string p = Common.StrToMd5(request.Pwd);
                if (user.Pwd != p)
                {
                    if (pwdLoginCheck == null)
                    {
                        await pwdLoginCheckRepo.InsertAsync(new PwdLoginCheck()
                        {
                            MallID = request.MallID,
                            UserID = user.ID
                        });

                        res.Code = CodeEnum.UserAccountPasswordNotMatch.GetValue();
                        res.Message = CodeEnum.UserAccountPasswordNotMatch.GetDesc();
                        return res;
                    }

                    if (pwdLoginCheck.UpdateTime.AddMinutes(10) < currentTime)
                    {
                        await pwdLoginCheckRepo.FindOneAndUpdateAsync(t => t.ID == pwdLoginCheck.ID, PwdLoginCheckRepo.Update.Set(t => t.CheckNumber, 1).Set(t => t.UpdateTime, currentTime));
                    }
                    else
                    {
                        await pwdLoginCheckRepo.FindOneAndUpdateAsync(t => t.ID == pwdLoginCheck.ID, PwdLoginCheckRepo.Update.Inc(t => t.CheckNumber, 1).Set(t => t.UpdateTime, currentTime));
                    }

                    res.Code = CodeEnum.UserAccountPasswordNotMatch.GetValue();
                    res.Message = CodeEnum.UserAccountPasswordNotMatch.GetDesc();
                    return res;
                }

                // 密码正确：清零锁定计数
                if (pwdLoginCheck != null)
                {
                    await pwdLoginCheckRepo.FindOneAndUpdateAsync(
                        t => t.ID == pwdLoginCheck.ID,
                        PwdLoginCheckRepo.Update.Set(t => t.CheckNumber, 0).Set(t => t.UpdateTime, currentTime));
                }
            }

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");

            //long olduid = 0;
            //OauthID不为空的情况下，绑定或更新user和authid之间关系
            if (!string.IsNullOrEmpty(request.OauthID))
            {
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OauthID, request.SNSType, request.AuthToken, appID: request.AppID);

                if (request.SNSType == SNSType.WeiXin)
                {
                    //获取微信用户信息
                    var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OauthID, user);
                }
            }
            //if (olduid != 0)
            //{
            //    var olduser = await userRepo.GetAsync(t => t.ID == olduid);
            //    if (olduser != null)
            //    {
            //        //登出之前的token
            //        await Mc.ClientUser.Business.UserBusniess.RemoveToken(olduser.Token);
            //    }
            //}
            //更新登录数据，完成登录逻辑
            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);

            //UserToken token = new UserToken(user.ID, user.ProjectType, Common.GetToken(), DateTime.Now);
            //await userTokenRepo.InsertAsync(token);

            res.Data = new UserLoginCModel();

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UID = user.ID;
            res.Data.ProjectType = user.ProjectType;
            res.Data.Mobile = user.Mobile;

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                IP = request.IP,
                LoginWay = UserLoginWays.Web,
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion
            return res;
        }
        /// <summary>
        /// 微信登陆用户         
        /// </summary>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> LoginWX(WXLoginRequest request)
        {
            UserLoginCModelResponse res = new UserLoginCModelResponse();

            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.OauthID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID, includeFieldExp: t => new { t.ID, t.IsWXCreatUser, t.IsThirdCRM });
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—mallcardSetting不存在";
                return res;
            }

            bool isFirstSubscribe = false;
            var wxUserInfo = await wxUserInfoRepo.GetAsync(t => t.Openid == request.OauthID, readPreference: ReadPreference.PrimaryPreferred);
            if (wxUserInfo == null)
            {
                isFirstSubscribe = true;
            }
            //if (request.IsSubscribe&&mallcardsetting.IsThirdCRM)
            //{
            //    //var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            //    //await userContext.RegisterPotentialUser(request.MallID, request.OauthID);
            //    RegisterPotentialUserModel rpuModel = new RegisterPotentialUserModel()
            //    {
            //        MallID = request.MallID,
            //        OpenID = request.OauthID
            //    };

            //    Entity.Task.EventBusTask ebEntity = new Entity.Task.EventBusTask()
            //    {
            //        ExternalRefID = request.OauthID,
            //        ProcessState = ProcessState.NotProcess,
            //        BusinessType = 3,
            //        BusinessChannel = 1,
            //        MallID = request.MallID,
            //        BusData = rpuModel.ToBsonDocument()
            //    };

            //    await eventBusTaskRepo.InsertAsync(ebEntity);
            //}
            //默认生成用户
            if (mallcardsetting.IsWXCreatUser && !request.IsNotCreateUser)
            {
                //检查是否老用户
                Mall.Entity.User user = null;
                //var usersns = await userSNSInfoRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("MallID", request.MallID), writeConcern: WriteConcern.Acknowledged);
                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                if (usersns != null)
                {
                    if (request.IsSubscribe)
                    {
                        SendWxSubscribe(request.MallID, usersns.UserID, request.OauthID, isFirstSubscribe);
                    }
                    user = await userRepo.GetAsync(t => t.ID == usersns.UserID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                    if (user == null)
                    {
                        //注册新用户
                        user = new Mall.Entity.User() { MallID = request.MallID, DataSource = DataSource.Weixin, IP = request.IP };
                        var resuser = await MallCardBusiness.CreateMallCardAndUserForWXLogin(user, request.OauthID, request.IsSubscribe);
                        if (resuser.Code == 1)
                        {
                            user = resuser.Data;
                        }
                        else
                        {
                            res.Code = resuser.Code;
                            res.Message = resuser.Message;
                            return res;
                        }
                    }
                    else
                    {
                        if (user.Status == Status.Freezed)
                        {
                            res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                            res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                            return res;
                        }
                        var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OauthID, user, (request.IsSubscribe ? 1 : 0), isThirdCRM: mallcardsetting.IsThirdCRM);
                        if (issub != null && issub.DStatus == 1)
                        {
                            //补开卡，补获取微信关注用户信息
                            await MallCardBusiness.CheckOpenCard(request.MallID, user);
                        }
                    }
                }
                //注册新用户
                else
                {
                    //var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
                    //if (mall == null)
                    //{
                    //    res.Code = CodeEnum.MallNotExist.GetValue();
                    //    res.Message = CodeEnum.MallNotExist.GetDesc();
                    //}
                    //else if (mall.Status != Status.Normal)
                    //{
                    //    res.Code = CodeEnum.MallNotNormal.GetValue();
                    //    res.Message = CodeEnum.MallNotNormal.GetDesc();
                    //    return res;
                    //}

                    //var weixinmpconfig = await weixinMpConfig.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal);
                    //if (weixinmpconfig == null)
                    //{
                    //    res.Code = CodeEnum.Fail.GetValue();
                    //    res.Message = "商场基础配置未完成—weixinmpconfig不存在";
                    //    return res;
                    //}

                    //注册新用户
                    user = new Mall.Entity.User() { MallID = request.MallID, DataSource = DataSource.Weixin, IP = request.IP };
                    var resuser = await MallCardBusiness.CreateMallCardAndUserForWXLogin(user, request.OauthID, request.IsSubscribe);
                    if (resuser.Code != 1)
                    {
                        res.Code = resuser.Code;
                        res.Message = resuser.Message;
                        return res;
                    }
                    user = resuser.Data;
                    if (request.IsSubscribe)
                    {
                        SendWxSubscribe(request.MallID, user.ID, request.OauthID, isFirstSubscribe);
                    }
                }
                if (user.Status != Status.Normal)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
                //生成token
                //轻UID绑定
                await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
                var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);
                res.Data = new UserLoginCModel()
                {
                    MallID = request.MallID,
                    Token = usertoken.Token,
                    UID = user.ID,
                    ProjectType = user.ProjectType,
                    Mobile = user.Mobile
                };

                #region 用户登录日志
                var userLoginLog = new UserLoginLog()
                {
                    MallID = mall.ID,
                    GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                    ProjectID = user.ProjectType,
                    UserID = user.ID,
                    Token = usertoken.Token,
                    IP = request.IP,
                    LoginWay = UserLoginWays.Weixin,
                };

                await userLoginLogRepo.InsertAsync(userLoginLog);
                #endregion
                #region 用户登录发布订阅
                UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
                #endregion

                //轻UID绑定
                await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
                //激活集团会员
                var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");
            }
            else
            {
                //记录微信关注信息

                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                if (usersns != null)
                {
                    if (request.IsSubscribe)
                    {
                        SendWxSubscribe(request.MallID, usersns.UserID, request.OauthID, isFirstSubscribe);
                    }
                    var user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Status == Status.Normal && t.ID == usersns.UserID);
                    if (user == null)
                    {
                        res.Code = CodeEnum.UserIsNull.GetValue();
                        res.Message = CodeEnum.UserIsNull.GetDesc();
                        return res;
                    }
                    else
                    {
                        var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OauthID, user, (request.IsSubscribe ? 1 : 0), isThirdCRM: mallcardsetting.IsThirdCRM);

                        //轻UID绑定
                        await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
                        //生成token
                        var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);
                        res.Data = new UserLoginCModel()
                        {
                            MallID = request.MallID,
                            Token = usertoken.Token,
                            UID = user.ID,
                            ProjectType = user.ProjectType,
                            Mobile = user.Mobile
                        };

                        #region 用户登录日志
                        var userLoginLog = new UserLoginLog()
                        {
                            MallID = mall.ID,
                            GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                            ProjectID = user.ProjectType,
                            UserID = user.ID,
                            Token = usertoken.Token,
                            IP = request.IP,
                            LoginWay = UserLoginWays.Weixin,
                        };

                        await userLoginLogRepo.InsertAsync(userLoginLog);
                        #endregion
                        #region 用户登录发布订阅
                        UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
                        #endregion
                    }
                    //激活集团会员
                    var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
                    await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");
                }
                else
                {
                    if (request.IsSubscribe)
                    {
                        SendWxSubscribe(request.MallID, 0, request.OauthID, isFirstSubscribe);
                    }
                    var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OauthID, null, (request.IsSubscribe ? 1 : 0), isThirdCRM: mallcardsetting.IsThirdCRM);
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
            }
            /*
            if (request.IsSubscribe)
            {
                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);

                try
                {
                    ClientUser.MQ.Model.MQWXSubscribe mqWXSub = new ClientUser.MQ.Model.MQWXSubscribe()
                    {
                        MallID = request.MallID,
                        UserID = usersns != null ? usersns.UserID : request.UserID,
                        OpenID = request.OauthID,
                        IsSubscribe = true,
                        IsFirstSubscribe = isFirstSubscribe,
                        CreateTime = DateTime.Now
                    };

                    MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqWXSub), "user.wxsubscribe", "user");
                }
                catch (Exception)
                {

                }
               
        } */

            return res;
        }
        /// <summary>
        /// 小程序登录
        /// 执行优先级
        /// 1、手机号登录，创建手机号用户与微信openid和miniopenid关系
        /// 2、微信openid登录，创建miniopenid和微信openid关系
        /// 3、miniopenid登录
        /// </summary>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> LoginWxMini(LoginWxMiniRequest request)
        {
            var trace = Raven.Rpc.Tracing.Util.TracingContextHelper.GetContextItem<Raven.Rpc.Tracing.TraceLogs>(Raven.Rpc.Tracing.Config.ServerRSKey);

            string timeds = "";
            timeds += "start:" + DateTime.Now + "___";

            //trace.Extensions.Add("traceExecuting_time", "totle:" + mi + "ms" + ",ds:" + ds.ToString() + ",de:" + de.ToString());

            UserLoginCModelResponse res = new UserLoginCModelResponse();
            if (request == null || request.MallID == 0 || (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.MiniOpenID)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }
            timeds += "mall:" + DateTime.Now + "___";
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            timeds += "projectconfig:" + DateTime.Now + "___";
            //var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID,includeFieldExp:t=>new {t.ID });
            //if (mallcardsetting == null)
            //{
            //    res.Code = CodeEnum.Fail.GetValue();
            //    res.Message = "商场基础配置未完成—mallcardSetting不存在";
            //    return res;
            //}
            //timeds += "mallcardsetting:" + DateTime.Now + "___";
            User user = null;
            var openId = string.Empty;
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                //if (string.IsNullOrEmpty(request.VCode))
                //{
                //    res.Code = CodeEnum.UserCodeIsNull.GetValue();
                //    res.Message = CodeEnum.UserCodeIsNull.GetDesc();
                //    return res;
                //}
                //DateTime now = DateTime.Now;
                //var smsHistory = await smsRepo.GetAsync(s => s.Mobile == request.Mobile && s.VCode == request.VCode && s.MallID == request.MallID && s.SMSType == request.SMSType && s.ExpiredTime > now, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                //if (smsHistory == null)
                //{
                //    res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                //    res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                //    return res;
                //}
                user = await userRepo.GetAsync(r => r.Mobile == request.Mobile && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                timeds += "user:" + DateTime.Now + "___";
            }
            else
            {
                if (!string.IsNullOrEmpty(request.OpenID) && !string.IsNullOrEmpty(request.MiniOpenID))
                {
                    UserSNSInfo usersnsinfowx = null;
                    UserSNSInfo usersnsinfomini = null;
                    usersnsinfowx = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                    usersnsinfomini = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.MiniOpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram, readPreference: ReadPreference.PrimaryPreferred);
                    //wxandmini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.MiniOpenID == request.MiniOpenID && t.Status == Status.Normal);
                    if (usersnsinfowx != null && usersnsinfomini != null)
                    {
                        if (usersnsinfowx.UserID != usersnsinfomini.UserID)
                        {
                            res.Code = CodeEnum.WXAndMiniDiffrent.GetValue();
                            res.Message = CodeEnum.WXAndMiniDiffrent.GetDesc();
                            return res;
                        }
                        else
                        {
                            user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfowx.UserID && t.Status == Mall.Enum.Status.Normal);
                        }
                    }
                }
                if (user == null)
                {
                    if (!string.IsNullOrEmpty(request.OpenID))
                    {
                        var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                        if (usersnsinfo != null)
                        {
                            user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfo.UserID && t.Status == Mall.Enum.Status.Normal);
                        }
                    }
                    else if (!string.IsNullOrEmpty(request.MiniOpenID))
                    {
                        var wxandmini = await wXOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.MiniOpenID == request.MiniOpenID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                        if (wxandmini != null)
                        {
                            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == wxandmini.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
                            if (usersnsinfo != null)
                            {
                                openId = usersnsinfo.OauthID;
                                user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfo.UserID && t.Status == Mall.Enum.Status.Normal);
                            }
                        }
                    }
                }
            }
            //补充微信小白盒/微信会员卡直接走微信小程序的MiniOpenID查WxMemberUserSNSInfo进行登录（相同MiniAPPID+MiniOpenID找其它商场是否存在绑定）
            if (user == null && !string.IsNullOrEmpty(request.MiniOpenID))
            {
                var response = await WxMemberCardBusiness.GetWxMemberCardConfig(request.MallID);
                if (response.Code == CodeEnum.Success.GetValue() && response.Data!=null )
                {
                    var wxConfig = response.Data;
                    if (wxConfig != null && wxConfig.IsOpen && !string.IsNullOrEmpty(wxConfig.MemberCardTemplateID))
                    {
                        var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.GroupID == wxConfig.GroupID
                          && t.UserBusinessID == wxConfig.UserBusinessID
                          && t.MiniOpenID == request.MiniOpenID
                          && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                          && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                        if (wxMemberUserSNSInfo != null && wxMemberUserSNSInfo.UserID > 0)
                        {
                            //这种情况下的登录一定需要传入OpenID，否则绑定关系会不全
                            if (string.IsNullOrEmpty(request.OpenID))
                            {
                                res.Code = CodeEnum.UserOpenIdIsNull.GetValue();
                                res.Message = CodeEnum.UserOpenIdIsNull.GetDesc();
                                return res;
                            }
                            user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == wxMemberUserSNSInfo.UserID && t.Status == Mall.Enum.Status.Normal);
                        }
                    }
                }
            }
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }
            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");
            timeds += "ActiveMallCard:" + DateTime.Now + "___";

            //long olduid = 0;
            //完善 userid，wxopenid，wxminiopenid关系
            if (!string.IsNullOrEmpty(request.OpenID))
            {
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OpenID, SNSType.WeiXin, miniOpenID: request.MiniOpenID, appID: request.AppID);
                timeds += "BindUserAndUserSNSInfo:" + DateTime.Now + "___";
                //获取微信用户信息
                var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OpenID, user, unionID: request.UnionID);
                timeds += "WXUserInfoCheck:" + DateTime.Now + "___";
            }
            if (!string.IsNullOrEmpty(request.MiniOpenID))
            {
                await UserBusniess.BindUserAndWXAndMiniWx(user.ProjectType, request.MallID, user.ID, request.OpenID, request.MiniOpenID, appID: request.MiniAppID);
                //删除之前usersnsinfo表中错误的miniopenid
                //await userSNSInfoRepo.UpdateOneAsync(t => t.MallID == request.MallID && t.OauthID == request.MiniOpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeChatMiniProgram, UserSNSInfoRepo.Update.Set("Status", Status.Deleted));
                timeds += "BindUserAndWXAndMiniWx:" + DateTime.Now + "___";
            }

            //未传入OpenID且MiniOpenID登录成功时，获取用户微信信息维护UnionID（微信小程序自动登录流程（MiniOpenID登录））
            if (string.IsNullOrEmpty(request.OpenID) && !string.IsNullOrEmpty(openId))
            {
                //获取微信用户信息
                var issub = await UserBusniess.WXUserInfoCheck(request.MallID, openId, user, unionID: request.UnionID);
            }
            //if (olduid != 0)
            //{
            //    //登出当前登录用户token


            //    //登出前用户token
            //    var olduser = await userRepo.GetAsync(t => t.ID == olduid);
            //    if (olduser != null)
            //    {
            //        await Mc.ClientUser.Business.UserBusniess.RemoveToken(olduser.Token);
            //    }
            //}

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
            timeds += "BindLightUserAndUser:" + DateTime.Now + "___";
            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);
            timeds += "AddOrUpdateToken:" + DateTime.Now + "___";
            //UserToken token = new UserToken(user.ID, user.ProjectType, Common.GetToken(), DateTime.Now);
            //await userTokenRepo.InsertAsync(token);

           
            res.Data = new UserLoginCModel();

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UID = user.ID;
            res.Data.ProjectType = user.ProjectType;

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                LoginWay = UserLoginWays.MiniWeixin,
                IP = request.IP
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);
            timeds += "userLoginLoginsert:" + DateTime.Now + "___";
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion

            timeds += "end:" + DateTime.Now + "___";
            trace.Extensions.Add("traceExecuting_time", timeds);

            return res;
        }
        /// <summary>
        /// 登出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> LoginOut(LoginOutRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 && request.UserID == 0)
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
            //token过期
            await UserAuthService.LoginOut(user.Token);
            #region 删除UserSNS关联关系
            //2022-08-11 来自分销App的用户退登不删除SNS关联关系, 20241101来自美团点评的退登不删除SNS关联关系
            if (request.SNSType != SNSType.DistributionApp && request.SNSType != SNSType.MeiTuanByMT && request.SNSType != SNSType.MeiTuanByDP && request.SNSType != SNSType.DouyinByLaike)
            {
                await UserBusniess.UnBindUserSNSInfo(projectConfig, request.MallID, user.ID, request.OpenID, request.SNSType,isDelAll:true);
            }

           /* // 抖音来客解绑卡
            var douyinUserSnsInfo = await douyinUserSnsInfoRepo.GetAsync(x => x.UserID == user.ID && x.Status == Status.Normal);
            if (douyinUserSnsInfo != null)
            {
                var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                await observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = request.MallID, UserID = user.ID, Act = 3, SNSType = SNSType.DouyinByLaike });
            }*/

            #endregion
            ////openid清除
            //var usersnsinfo_uid_list = await userSNSInfoRepo.GetListAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UserID == request.UserID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
            //var usersnsinfo_openid = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
            ////miniopenid清除
            //if (usersnsinfo_uid_list != null && usersnsinfo_uid_list.Count > 0)
            //{
            //    foreach (var usersnsinfo_uid in usersnsinfo_uid_list)
            //    {
            //        //删除小程序关联关系
            //        if (request.SNSType == SNSType.WeiXin)
            //        {
            //            await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.MallID == usersnsinfo_uid.MallID && t.OpenID == usersnsinfo_uid.OauthID && t.Status == Status.Normal, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
            //        }

            //        await userSNSInfoRepo.UpdateOneAsync(t => t.ID == usersnsinfo_uid.ID, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
            //        #region SNS用户绑定事件发布订阅
            //        UserBusniess.SendUserSNSInfoMQ(usersnsinfo_uid, true);
            //        #endregion
            //    }
            //}
            //if (usersnsinfo_openid != null)
            //{
            //    //删除小程序关联关系
            //    if (request.SNSType == SNSType.WeiXin)
            //    {
            //        await wXOpenidAndMimiRepo.UpdateOneAsync(t => t.MallID == request.MallID && t.OpenID == usersnsinfo_openid.OauthID && t.Status == Status.Normal, WXOpenidAndMimiRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
            //    }

            //    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == usersnsinfo_openid.ID, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
            //    #region SNS用户绑定事件发布订阅
            //    UserBusniess.SendUserSNSInfoMQ(usersnsinfo_openid, true);
            //    #endregion
            //}
            return res;
        }
        /// <summary>
        /// 注销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> LoginOff(LoginOffRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null
                || request.MallID == 0
                || request.UserID == 0
                || (request.LoginOffType != 0 && request.LoginOffType != 1))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.LoginOffType = (int)UserLoginOffType.LoginOffAndClearUserData;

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
            //查询该用户绑定的会员信息
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == user.ID && t.IsBindUser && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

            //注销会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var loginOffMallCardRes= await userContext.LoginOffMallCard(request.MallID, request.UserID, request.LoginOffType, request.UserLoginOffWays, request.Remarks, request.OperatorID, request.Operator);
            if (!loginOffMallCardRes)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "注销crm会员失败";
                return res;
            }
            ////登出用户
            //await LoginOut(new LoginOutRequest()
            //{
            //    MallID = request.MallID,
            //    MiniOpenID = request.MiniOpenID,
            //    OpenID = request.OpenID,
            //    UserID = request.UserID
            //});

            //token过期
            await UserAuthService.LoginOut(user.Token);

            #region 删除UserSNS关联关系
            await UserBusniess.UnBindUserSNSInfo(projectConfig, request.MallID, user.ID, request.OpenID, 0, true);
            #endregion

            UserLoginOffHistory userLoginOffHistory = new UserLoginOffHistory()
            {
                MallID = request.MallID,
                ProjectType = user.ProjectType,
                UserID = user.ID,
                Mobile = user.Mobile,
                LoginOffWays = request.UserLoginOffWays,
                Remarks = request.Remarks,
                RegisterTime = user.CreateTime,
                NickName = user.NickName,
                CreatorID = request.OperatorID,
                Creator = request.Operator,
                UpdatorID = request.OperatorID,
                Updator = request.Operator
            };

            if (mallCard != null)
            {
                userLoginOffHistory.MallCardID = mallCard.ID;
                userLoginOffHistory.MallCardNo = mallCard.CardNo;
                userLoginOffHistory.MallCardRefID = mallCard.RefID;
            }

            //注销用户
            //类型赋值
            userLoginOffHistory.LoginOffType = UserLoginOffType.LoginOffAndClearUserData;

            await userRepo.UpdateOneAsync(t => t.ProjectType == projectConfig.ID && t.ID == request.UserID, UserRepo.Update.Set("Status", Status.Deleted).
                Set(t => t.LogicID, request.UserID).
            Set("UpdateTime", DateTime.Now).
            Set("Updator", "loginoff注销").
            Set("IsUserLoginOff", true).
            Set("LoginOffTime", DateTime.Now).Set("Mobile", Common.StrToMd5(user.Mobile)));
            //清空资料
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == request.UserID && t.Status == Status.Normal);
            if (userinfo != null)
            {
                userLoginOffHistory.UserInfo = userinfo.ToBsonDocument();

                var userinfonew = new UserInfo();
                userinfonew.ID = userinfo.ID;
                userinfonew.UpdateTime = DateTime.Now;
                userinfonew.CreateTime = userinfo.CreateTime;
                userinfonew.UID = userinfo.UID;
                userinfonew.MallID = userinfo.MallID;
                userinfonew.ProjectType = userinfo.ProjectType;
                userinfonew.Status = Status.Deleted;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userinfonew.ID, userinfonew);
            }

            //保存用户注销记录
            await userLoginOffHistoryRepo.InsertAsync(userLoginOffHistory);
            #region 用户注销发布订阅
            try
            {
                ClientUser.MQ.Model.MQUserLoginOff mqUserLoginOff = new MQ.Model.MQUserLoginOff()
                {
                    MallID = userLoginOffHistory.MallID,
                    ProjectType = userLoginOffHistory.ProjectType,
                    UserID = userLoginOffHistory.UserID,
                    Mobile = userLoginOffHistory.Mobile,
                    LoginOffWays = userLoginOffHistory.LoginOffWays,
                    LoginOffType = userLoginOffHistory.LoginOffType,
                    Remarks = userLoginOffHistory.Remarks,
                    CreateTime = userLoginOffHistory.CreateTime,
                    MallCardID = userLoginOffHistory.MallCardID,
                    MallCardNo = userLoginOffHistory.MallCardNo,
                    MallCardRefID = userLoginOffHistory.MallCardRefID
                };

                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqUserLoginOff), "usertopic.userloginoff." + mqUserLoginOff.MallID, "usertopic");
            }
            catch { }
            #endregion

            #region 抖音来客处理
            // 如果是抖音来客用户，发送一个异步任务
            var douyinUserSnsInfo = await douyinUserSnsInfoRepo.GetAsync(x => x.UserID == user.ID && x.Status == Status.Normal);
            if (douyinUserSnsInfo != null)
            {
                var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                await observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = request.MallID, UserID = user.ID, Act = 3, SNSType = SNSType.DouyinByLaike });
            }
            #endregion

            return res;
        }

        private static void SendWxSubscribe(long mallID, long uid, string openid, bool isfirst)
        {
            ClientUser.MQ.Model.MQWXSubscribe mqWXSub = new ClientUser.MQ.Model.MQWXSubscribe()
            {
                MallID = mallID,
                UserID = uid,
                OpenID = openid,
                IsSubscribe = true,
                IsFirstSubscribe = isfirst,
                CreateTime = DateTime.Now
            };
            WXSubscribePub.Pub(mqWXSub);
            //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqWXSub), "user.wxsubscribe", "user");
        }
        /// <summary>
        /// 第三方登录
        /// </summary>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> LoginForThird(LoginForThirdRequest request)
        {
            UserLoginCModelResponse res = new UserLoginCModelResponse();
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            User user = null;
            if (request.UserID != 0)
            {
                user = await userRepo.GetAsync(r => r.ID == request.UserID && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userRepo.GetAsync(r => r.Mobile == request.Mobile && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            }
            else if (!string.IsNullOrEmpty(request.OpenID) && request.SNSType != 0)
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.SNSEnum == request.SNSType && t.OauthID == request.OpenID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (usersnsinfo != null)
                {
                    user = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
                }
            }
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);
            res.Data = new UserLoginCModel();

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }
            //完善用户资料

            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UID = user.ID;
            res.Data.ProjectType = user.ProjectType;
            res.Data.Mobile = user.Mobile;

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                LoginWay = UserLoginWays.Third,
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion
            return res;
        }
        /// <summary>
        /// 支付宝用户登录
        /// </summary>
        /// <returns></returns>
        //public static async Task<UserLoginCModelResponse> LoginAlipay(LoginAlipayRequest request)
        //{

        //}

        /// <summary>
        /// 手机号检查for register
        /// </summary> 
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CheckUserByMobileCModelResponse> CheckUserByMobileForRegister(CheckUserByMobileCModelRequest request)
        {
            CheckUserByMobileCModelResponse res = new CheckUserByMobileCModelResponse();
            res.Data = new CheckUserByMobileCModel();

            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            Mall.Entity.User user = null;
            //if (!string.IsNullOrEmpty(request.OauthID))
            //{
            user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            if (user != null)
            {
                res.Data.IsMobileHas = true;
                // 是否已经关联过
                var usersnsinfoHas = await userSNSInfoRepo.GetAsync(t => t.UserID == user.ID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                //首次绑定微信
                if (usersnsinfoHas == null)
                {
                    res.Data.IsBindISV = false;
                }
                else
                {
                    res.Data.IsBindISV = true;
                }
            }
            else
            {
                res.Data.IsMobileHas = false;
                res.Data.IsBindISV = false;
            }
            //}
            //else
            //{
            //    user = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            //    if (user != null)
            //    {
            //        res.Data.IsMobileHas = true;



            //    }
            //    return res;
            //}
            return res;
        }
        /// <summary>
        /// 忘记密码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ChangeUserPwdResponse> UpdateUserPwd(ChangeUserPwdRequest request)
        {
            ChangeUserPwdResponse res = new ChangeUserPwdResponse();
            Mall.Entity.User user = null;
            if (request.MallID == 0 || (request.UserID == 0 && string.IsNullOrEmpty(request.Mobile)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            //根据UserID
            if (request.UserID != 0)
            {
                user = await userRepo.GetAsync(t => t.ID == request.UserID);
            }
            else if (!string.IsNullOrEmpty(request.Mobile))
            {
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
                if (projectconfig != null)
                {
                    user = await userRepo.GetAsync(t => t.Mobile == request.Mobile && t.ProjectType == projectconfig.ID && t.Status == Status.Normal);
                }
            }
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            //mobile+vcode
            if (!string.IsNullOrEmpty(request.Mobile) && !string.IsNullOrEmpty(request.VCode) && !string.IsNullOrEmpty(request.Pwd))
            {
                if (request.Mobile != user.Mobile)
                {
                    res.Code = CodeEnum.UserPhoneIsError.GetValue();
                    res.Message = CodeEnum.UserPhoneIsError.GetDesc();
                    return res;
                }

                DateTime now = DateTime.Now;
                var smscode = await smsRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile.Trim() && t.SMSType == request.SMSType && t.ExpiredTime > now && t.Status == Mall.Enum.Status.Normal, sortExp: t => t.CreateTime, sortType: SortType.Descending, readPreference: ReadPreference.PrimaryPreferred);
                if (smscode == null)
                {
                    res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                    res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                    return res;
                }
                else
                {
                    if (smscode.VCode == request.VCode)
                    {
                        //await smsCodeRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                    }
                    else
                    {
                        if (smscode.CheckNumber >= 5)
                        {
                            await smsRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted));
                            res.Code = SMSCodeEnum.VCodeErrExceedCheckNumber.GetValue();
                            res.Message = SMSCodeEnum.VCodeErrExceedCheckNumber.GetDesc();
                            return res;
                        }
                        else
                        {
                            await smsRepo.FindOneAndUpdateAsync(t => t.ID == smscode.ID, SMSVCodeRepo.Update.Inc(t => t.CheckNumber, 1));
                            res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                            res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                            return res;
                        }
                    }
                }

                //DateTime now = DateTime.Now;
                //var smscode = await smsRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile && t.VCode == request.VCode && t.SMSType == request.SMSType && t.ExpiredTime > now, sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
                //if (smscode == null)
                //{
                //    res.Code = SMSCodeEnum.VCodeIsNullOrExpried.GetValue();
                //    res.Message = SMSCodeEnum.VCodeIsNullOrExpried.GetDesc();
                //    return res;
                //}
                //else
                //{
                //    user = await userRepo.GetAsync(t => t.MallID == request.MallID && t.Mobile == request.Mobile);
                //}
            }
            else if (!string.IsNullOrEmpty(request.OldPwd))
            {
                if (user.Pwd != Common.StrToMd5(request.OldPwd))
                {
                    res.Code = CodeEnum.UserAccountPasswordNotMatch.GetValue();
                    res.Message = CodeEnum.UserAccountPasswordNotMatch.GetDesc();
                    return res;
                }
            }
            else
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (user != null)
            {
                user.Pwd = Common.StrToMd5(request.Pwd);
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.UpdateUser(user);

            return res;
        }
        /// <summary>
        /// 用户开卡状态查询
        /// </summary>
        /// <param name="request"></param>       
        /// <returns></returns>
        public static async Task<GetMallCardStatusResponse> GetMallCardStatus(GetMallCardStatusRequest request)
        {
            GetMallCardStatusResponse res = new GetMallCardStatusResponse();
            if (request == null || request.MallID == 0 || (string.IsNullOrEmpty(request.OauthID) && request.UserID == 0))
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

            Mall.Entity.User user = null;

            if (request.UserID != 0)
            {
                user = await userRepo.GetAsync(t => t.ID == request.UserID);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
            }
            else if (!string.IsNullOrEmpty(request.OauthID))
            {
                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                if (usersns == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
                user = await userRepo.GetAsync(t => t.ID == usersns.UserID);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallcard = await userContext.GetMallCard(request.MallID, user.ID);
            //var mallcard = await mallCardRepo.GetAsync(t => t.UID == user.ID && t.MallID == request.MallID && t.Status == Status.Normal && t.IsBindUser == true);
            if (mallcard != null)
            {
                res.Data = true;
            }
            else
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            return res;

        }

        /// <summary>
        /// 用户开卡状态查询V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardStatusResponseV2> GetMallCardStatusV2(GetMallCardStatusRequest request)
        {
            GetMallCardStatusResponseV2 response = new GetMallCardStatusResponseV2();
            if (request == null || request.MallID == 0 || (string.IsNullOrEmpty(request.OauthID) && request.UserID == 0))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "商场基础配置未完成—projectConfig不存在";
                return response;
            }

            Mall.Entity.User user = null;
            if (request.UserID != 0)
            {
                user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Status.Normal);
                if (user == null)
                {
                    response.Code = CodeEnum.UserIsNull.GetValue();
                    response.Message = CodeEnum.UserIsNull.GetDesc();
                    return response;
                }
            }
            else if (!string.IsNullOrEmpty(request.OauthID))
            {
                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                if (usersns == null)
                {
                    response.Code = CodeEnum.UserIsNull.GetValue();
                    response.Message = CodeEnum.UserIsNull.GetDesc();
                    return response;
                }
                user = await userRepo.GetAsync(t => t.ID == usersns.UserID && t.Status == Status.Normal);
                if (user == null)
                {
                    response.Code = CodeEnum.UserIsNull.GetValue();
                    response.Message = CodeEnum.UserIsNull.GetDesc();
                    return response;
                }
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallcard = await userContext.GetMallCard(request.MallID, user.ID);
            if (mallcard == null)
            {
                response.Code = CodeEnum.MallCardIsNull.GetValue();
                response.Message = CodeEnum.MallCardIsNull.GetDesc();
                return response;
            }

            response.Data = new MemberStateCModel()
            {
                IsMember = true
            };

            var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.SNSType == request.SNSType && t.Status==Status.Normal);
            if (mallcardsns == null && request.SNSType == SNSType.AliPay)
                mallcardsns = await ThirdPartAgentOnline.AliPayGroupCardCoordinator.TryRestoreAsync(request.MallID, user.ID,
                    request.OauthID, scope: null, deferWhenBusy: true);
            if (mallcardsns != null)
            {
                response.Data.OnceExistISVMember = true;
                if (mallcardsns.Status == Status.Normal)
                {
                    response.Data.IsISVMemberNormal = true;
                }
            }

            return response;
        }
        /// <summary>
        /// 判断手机号是否验证（已过期）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetAuthStatusByOauthIDResponse> GetAuthStatusByOauthID(GetAuthStatusByOauthIDRequest request)
        {
            GetAuthStatusByOauthIDResponse res = new GetAuthStatusByOauthIDResponse();
            res.Data = AuthStatus.UnAuthenticate;
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            if (request.UserID != 0)
            {
                var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Status.Normal);
                if (user != null)
                {
                    if (!string.IsNullOrEmpty(user.Mobile))
                    {
                        res.Data = AuthStatus.Authenticated;
                    }

                }
            }
            else if (!string.IsNullOrEmpty(request.OauthID))
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == request.OauthID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                if (usersnsinfo != null)
                {
                    var user = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID && t.Status == Status.Normal);
                    if (user != null)
                    {
                        if (!string.IsNullOrEmpty(user.Mobile))
                        {
                            res.Data = AuthStatus.Authenticated;
                        }

                    }
                }
            }
            return res;

        }
        /// <summary>
        /// 用户merge
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserMergeResponse> UserMerge(UserMergeRequest request)
        {
            UserMergeResponse res = new UserMergeResponse() { Data = new UserMergeModel() };
            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile) || (string.IsNullOrEmpty(request.OauthID) && request.MergeFromUID == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));

            if (projectconfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            long fromuid = 0;
            long touid = 0;
            UserSNSInfo usersnsinfo = null;
            var user = await userRepo.GetAsync(x => x.Mobile == request.Mobile && x.ProjectType == projectconfig.ID && x.Status == Status.Normal);
            if (user != null)
            {
                touid = user.ID;
            }
            if (request.MergeFromUID != 0)
            {
                var userfrom = await userRepo.GetAsync(x => x.ID == request.MergeFromUID && x.ProjectType == projectconfig.ID && x.Status == Status.Normal);
                if (userfrom != null)
                {
                    fromuid = userfrom.ID;
                }
            }
            else if (!string.IsNullOrEmpty(request.OauthID) && request.SNSType == SNSType.WeChatMiniProgram && request.MergeFromUID == 0)
            {
                usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == request.OauthID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                if (usersnsinfo != null)
                {
                    if (usersnsinfo != null)
                    {
                        fromuid = usersnsinfo.UserID;
                    }
                }
            }
            else if (!string.IsNullOrEmpty(request.OauthID))
            {
                if (request.SNSType == SNSType.WeiXin)
                {
                    usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.OauthID == request.OauthID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                    if (usersnsinfo != null && fromuid == 0)
                    {
                        fromuid = usersnsinfo.UserID;
                    }
                }
            }

            usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.UserID == fromuid && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

            if (touid != 0 && fromuid != 0)
            {
                //是否已经关联过
                //var usersnsinfoHas = await userSNSInfoRepo.GetAsync(t => t.UserID == user.ID && t.MallID == request.MallID && t.Status == Status.Normal && t.SNSEnum == request.SNSType);
                //首次绑定微信
                //if (usersnsinfoHas == null)
                //{
                //合并用户
                if (usersnsinfo != null)
                {
                    await UserMergeBusiness.UserMerge(request.MallID, request.Mobile, request.OauthID, user, usersnsinfo);
                }
                //合并积分
                var mallcard = mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == touid && t.Status == Status.Normal && t.IsBindUser == true);
                if (mallcard == null)
                {
                    res.Data.MergeUserHasMallCard = false;
                }
                else
                {
                    res.Data.MergeUserHasMallCard = true;
                    var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID);
                    if (mallcardsetting != null)
                    {
                        if (mallcardsetting.IsMergeBonus)
                        {

                            await UserMergeBusiness.MallCardMerge(request.MallID, fromuid, touid);
                        }
                    }
                }
                //合并券
                await UserMergeBusiness.CouponMerge(request.MallID, fromuid, touid);
                //}
            }
            else
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            return res;

        }

        /// <summary>
        /// 获取商场所属会员池配置的抖音来客AccountId
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns>AccountId，未配置时返回 null</returns>
        private static async Task<string> GetDouyinMemberPoolAccountIdAsync(long mallID)
        {
            var mall = await mallRepo.GetAsync(t => t.ID == mallID);
            if (mall == null || mall.MemberPoolID == null)
            {
                return null;
            }

            var poolConfig = await douyinMemberCardConfigRepo.GetAsync(
                t => t.ConfigType == 1 && t.UserBusinessID == mall.MemberPoolID && t.Status == Status.Normal && t.IsOpen == true,
                sortExp: t => t.ID, sortType: SortType.Descending);
            return poolConfig?.AccountId;
        }

        /// <summary>
        /// 批量查询用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserBatchResponse> GetUserBatch(GetUserBatchRequest request)
        {
            GetUserBatchResponse res = new GetUserBatchResponse();

            res.Data = new UserBatchDicCModel();
            res.Data.UserBatchDic = new Dictionary<string, UserBatchCModel>();

            Action<string, UserBatchCModel> DicAdd = (refid, cmodel) =>
            {
                if (res.Data.UserBatchDic.Keys.Contains(refid))
                {
                    return;
                }
                else
                {
                    res.Data.UserBatchDic.Add(refid, cmodel);
                }
            };

            if (request != null && request.GetList != null && request.GetList.Count > 0)
            {
                // 同一商场且同一类型下RefID不重复（在RefID和ParaValue有值的情况下）
                if (request.GetList.GroupBy(x => new { x.MallID, x.ParaType, x.RefID })
                    .Any(x => x.Count(t => !string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue)) > 1))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = $"{CodeEnum.ParamsError.GetDesc()}: 重复RefID";
                    return res;
                }

                var groupMGetList = request.GetList.Where(t => t.MallID > 0).GroupBy(t => t.MallID).Select(t => t.Key).ToList();

                foreach (var mallID in groupMGetList)
                {
                    var userIDParaList = request.GetList.Where(t => t.ParaType == 1 && t.MallID == mallID).ToList();
                    var mobileParaList = request.GetList.Where(t => t.ParaType == 2 && t.MallID == mallID).ToList();
                    var memberCardParaList = request.GetList.Where(t => t.ParaType == 3 && t.MallID == mallID).ToList();
                    var memberIDParaList = request.GetList.Where(t => t.ParaType == 4 && t.MallID == mallID).ToList();
                    var apliUIDParaList = request.GetList.Where(t => t.ParaType == 5 && t.MallID == mallID).ToList();
                    var wxOpenIDParaList = request.GetList.Where(t => t.ParaType == 6 && t.MallID == mallID).ToList();
                    var miniOpenIDParaList = request.GetList.Where(t => t.ParaType == 7 && t.MallID == mallID).ToList();
                    var yunshanfuUIDParaList = request.GetList.Where(t => t.ParaType == 8 && t.MallID == mallID).ToList();
                    var wxMemberCodeParaList = request.GetList.Where(t => t.ParaType == 9 && t.MallID == mallID).ToList();
                    var douYinOpenIDParaList = request.GetList.Where(t => t.ParaType == 10 && t.MallID == mallID).ToList();
                    var meiTuanOpenIDParaList = request.GetList.Where(t => t.ParaType == 11 && t.MallID == mallID).ToList();
                    var dianPingOpenIDParaList = request.GetList.Where(t => t.ParaType == 12 && t.MallID == mallID).ToList();
                    var douYinMemberOpenIDParaList = request.GetList.Where(t => t.ParaType == 13 && t.MallID == mallID).ToList();

                    ProjectConfig projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));

                    if (projectconfig == null)
                    {
                        var list = request.GetList.Where(t => t.MallID == mallID);
                        foreach (var item in list)
                        {
                            DicAdd(item.RefID, null);
                        }
                        continue;
                    }

                    if (userIDParaList != null && userIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        List<long> uidList = new List<long>();
                        long uid;
                        userIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                if (long.TryParse(t.ParaValue, out uid))
                                {
                                    uidList.Add(uid);
                                }
                            }
                        });

                        var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                        if (userList != null && userList.Count > 0)
                        {
                            var userIDList = userList.Select(x => x.ID).ToList();
                            var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);

                            foreach (var item in dict)
                            {
                                var user = userList.FirstOrDefault(t => t.ID.ToString() == item.Value);
                                if (user != null)
                                {
                                    UserBatchCModel cmodel = new UserBatchCModel()
                                    {
                                        UserID = user.ID,
                                        Mobile = user.Mobile,
                                        NickName = user.NickName,
                                        MallID = mallID,
                                        Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                    };
                                    if (mallCardList != null && mallCardList.Count > 0)
                                    {
                                        var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                        if (mallcard != null)
                                        {
                                            cmodel.CardNo = mallcard.CardNo;
                                            cmodel.CardTypeID = mallcard.CardTypeID;
                                            cmodel.RefID = mallcard.RefID;
                                            cmodel.UserName = mallcard.UserName;
                                        }
                                    }
                                    DicAdd(item.Key, cmodel);
                                }
                                else
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (mobileParaList != null && mobileParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var mobileList = new List<string>();
                        mobileParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                mobileList.Add(t.ParaValue);
                            }
                        });

                        var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && mobileList.Contains(t.Mobile) && t.Status == Status.Normal);

                        if (userList != null && userList.Count > 0)
                        {
                            var userIDList = userList.Select(x => x.ID).ToList();
                            var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                            //userLists.AddRange(userList);
                            foreach (var item in dict)
                            {
                                var user = userList.FirstOrDefault(t => t.Mobile == item.Value);
                                if (user != null)
                                {
                                    UserBatchCModel cmodel = new UserBatchCModel()
                                    {
                                        UserID = user.ID,
                                        Mobile = user.Mobile,
                                        NickName = user.NickName,
                                        MallID = mallID,
                                        Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                    };

                                    if (mallCardList != null && mallCardList.Count > 0)
                                    {
                                        var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                        if (mallcard != null)
                                        {
                                            cmodel.CardNo = mallcard.CardNo;
                                            cmodel.CardTypeID = mallcard.CardTypeID;
                                            cmodel.RefID = mallcard.RefID;
                                            cmodel.UserName = mallcard.UserName;
                                        }
                                    }

                                    DicAdd(item.Key, cmodel);
                                }
                                else
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (apliUIDParaList != null && apliUIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        apliUIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.AliPay);

                        // 从查询结果中提取出oauthID
                        var selectedOauthIDList = usersnsinfoList?.Select(x => x.OauthID).Distinct().ToList() ?? new List<string>();

                        // 分割oauthIDList为找到的和未找到的两个列表
                        var foundOauthIDs = oauthIDList.Intersect(selectedOauthIDList).ToList();
                        var notFoundOauthIDs = oauthIDList.Except(selectedOauthIDList).ToList();
                        //如果根据入参mallID未找到，则继续根据集团去找
                        if (notFoundOauthIDs != null && notFoundOauthIDs.Count > 0)
                        {
                            var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(mallID);
                            var new_usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && notFoundOauthIDs.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.AliPay);
                            if (new_usersnsinfoList != null && new_usersnsinfoList.Count > 0)
                            {
                                usersnsinfoList.AddRange(new_usersnsinfoList);
                            }
                        }

                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).Distinct().ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            var userContext = await ThirdPartContext.GetUserHelper(mallID);
                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                            if (mallcard == null)
                                            {
                                                //如果查询不到，则通过GetMallCard方法进行一次本商场激活
                                                mallcard = await userContext.GetMallCard(mallID, user.ID, isrealBonus: true);
                                            }
                                            if (mallcard != null)
                                            {
                                                cmodel.CardNo = mallcard.CardNo;
                                                cmodel.CardTypeID = mallcard.CardTypeID;
                                                cmodel.RefID = mallcard.RefID;
                                                cmodel.UserName = mallcard.UserName;
                                            }

                                            try
                                            {
                                                if (snsUser.MallID != mallID)
                                                {
                                                    //绑定或更新user和authid之间关系
                                                    await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, mallID, user.ID, snsUser.OauthID,
                                                        SNSType.AliPay, notDelOpenID: snsUser.OauthID, appID: snsUser.APPID);

                                                    //获取用户SNS商场下的会员SNS && 维护SNS会员关系
                                                    var mallCardSNS = await mallCardSNSRepo.GetAsync(t => t.MallID == snsUser.MallID && t.UserID == user.ID && t.SNSType == SNSType.AliPay && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                                                    if (mallCardSNS != null && await ThirdPartAgentOnline.AliPayCardScope.LoadAsync(mallID) == null)
                                                    {
                                                        var copiedAliPayCard = new MallCardSNS()
                                                        {
                                                            MallID = mallID,
                                                            UserID = user.ID,
                                                            OpenID = snsUser.OauthID,
                                                            RefID = mallCardSNS.RefID,
                                                            SNSType = SNSType.AliPay,
                                                            AliPayAppliedTemplateID = mallCardSNS.AliPayAppliedTemplateID,
                                                            AliPaySourceVersion = mallCardSNS.AliPaySourceVersion,
                                                            AliPayMigrationPending = mallCardSNS.AliPayMigrationPending,
                                                            AliPayMigrationTaskID = 0
                                                        };
                                                        await ThirdPartAgentOnline.AliPayCardUpdateCoordinator.StampCopiedAsync(copiedAliPayCard, mallCardSNS);
                                                        await mallCardSNSRepo.InsertAsync(copiedAliPayCard);
                                                    }
                                                }
                                                await ThirdPartAgentOnline.AliPayGroupCardCoordinator.TryRestoreAsync(mallID, user.ID, snsUser.OauthID);
                                            }
                                            catch (Exception ex)
                                            {
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    if (wxOpenIDParaList != null && wxOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        wxOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    if (miniOpenIDParaList != null && miniOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        miniOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var wxMiniList = await wXOpenidAndMimiRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.MiniOpenID) && t.Status == Status.Normal);
                        if (wxMiniList != null && wxMiniList.Count > 0)
                        {
                            var miniOpidList = wxMiniList.Select(t => t.OpenID).ToList();
                            var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && miniOpidList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                            if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                            {
                                var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                                var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                                if (userList != null && userList.Count > 0)
                                {
                                    var userIDList = userList.Select(x => x.ID).ToList();
                                    var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                    foreach (var item in dict)
                                    {
                                        var mini = wxMiniList.FirstOrDefault(t => t.MiniOpenID == item.Value);
                                        if (mini != null)
                                        {
                                            var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == mini.OpenID);
                                            if (snsUser != null)
                                            {
                                                var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                                if (user != null)
                                                {
                                                    UserBatchCModel cmodel = new UserBatchCModel()
                                                    {
                                                        UserID = user.ID,
                                                        Mobile = user.Mobile,
                                                        NickName = user.NickName,
                                                        MallID = mallID,
                                                        Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                                    };

                                                    if (mallCardList != null && mallCardList.Count > 0)
                                                    {
                                                        var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                        if (mallcard != null)
                                                        {
                                                            cmodel.CardNo = mallcard.CardNo;
                                                            cmodel.CardTypeID = mallcard.CardTypeID;
                                                            cmodel.RefID = mallcard.RefID;
                                                            cmodel.UserName = mallcard.UserName;
                                                        }
                                                    }

                                                    DicAdd(item.Key, cmodel);
                                                }
                                                else
                                                {
                                                    DicAdd(item.Key, null);
                                                }
                                            }
                                            else
                                            {
                                                DicAdd(item.Key, null);
                                            }
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var item in dict)
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }

                    }
                    if (memberCardParaList != null && memberCardParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var cardNoList = new List<string>();
                        //memberCardParaList.ForEach(t =>
                        //{
                        //    if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                        //    {
                        //        dict.Add(t.RefID, t.ParaValue);
                        //        cardNoList.Add(t.ParaValue);
                        //    }
                        //});

                        foreach (var mc in memberCardParaList)
                        {
                            if (!string.IsNullOrEmpty(mc.RefID) && !string.IsNullOrEmpty(mc.ParaValue))
                            {
                                #region {会员卡号转换}
                                var mallCardNo = string.Empty;
                                if (!string.IsNullOrWhiteSpace(mc.ParaValue))
                                {
                                    mallCardNo = await MallCardBusiness.GetMallCardNoByDynamicMemberNo(mc.ParaValue);
                                }
                                #endregion
                                if(!string.IsNullOrEmpty(mallCardNo))
                                {
                                    dict.Add(mc.RefID, mallCardNo);
                                    cardNoList.Add(mallCardNo);
                                }
                            }
                        }

                        var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && cardNoList.Contains(t.CardNo) && t.IsBindUser == true && t.Status == Status.Normal);
                        if (mallCardList != null && mallCardList.Count > 0)
                        {
                            var userIDList = mallCardList.Select(t => t.UID).ToList();
                            var userList = await userRepo.GetListAsync(t => userIDList.Contains(t.ID) && t.Status == Status.Normal);

                            foreach (var item in dict)
                            {
                                var mallCard = mallCardList.FirstOrDefault(t => t.CardNo == item.Value);
                                if (mallCard != null)
                                {
                                    var user = userList.FirstOrDefault(t => t.ID == mallCard.UID);
                                    if (user != null)
                                    {
                                        UserBatchCModel cmodel = new UserBatchCModel()
                                        {
                                            UserID = user.ID,
                                            Mobile = user.Mobile,
                                            NickName = user.NickName,
                                            CardNo = mallCard.CardNo,
                                            MallID = mallID,
                                            Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            CardTypeID = mallCard.CardTypeID,
                                            RefID = mallCard.RefID,
                                            UserName = mallCard.UserName
                                        };
                                        DicAdd(item.Key, cmodel);
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                                else
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (memberIDParaList != null && memberIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var cardIDList = new List<string>();
                        memberIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                cardIDList.Add(t.ParaValue);
                            }
                        });

                        var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && cardIDList.Contains(t.RefID) && t.IsBindUser == true && t.Status == Status.Normal);
                        if (mallCardList != null && mallCardList.Count > 0)
                        {
                            var userIDList = mallCardList.Select(t => t.UID).ToList();
                            var userList = await userRepo.GetListAsync(t => userIDList.Contains(t.ID) && t.Status == Status.Normal);

                            foreach (var item in dict)
                            {
                                var mallCard = mallCardList.FirstOrDefault(t => t.RefID == item.Value);
                                if (mallCard != null)
                                {
                                    var user = userList.FirstOrDefault(t => t.ID == mallCard.UID);
                                    if (user != null)
                                    {
                                        UserBatchCModel cmodel = new UserBatchCModel()
                                        {
                                            UserID = user.ID,
                                            Mobile = user.Mobile,
                                            NickName = user.NickName,
                                            CardNo = mallCard.CardNo,
                                            MallID = mallID,
                                            Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            CardTypeID = mallCard.CardTypeID,
                                            RefID = mallCard.RefID,
                                            UserName = mallCard.UserName
                                        };
                                        DicAdd(item.Key, cmodel);
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                                else
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    if (yunshanfuUIDParaList != null && yunshanfuUIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        yunshanfuUIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.Yunshanfu);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    if (douYinOpenIDParaList != null && douYinOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        douYinOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.DouYin);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (douYinMemberOpenIDParaList != null && douYinMemberOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        douYinMemberOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await douyinUserSnsInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OpenId) && t.Status == Status.Normal);
                        if (usersnsinfoList == null || usersnsinfoList.Count == 0)
                        {
                            var douyinAccountId = await GetDouyinMemberPoolAccountIdAsync(mallID);
                            if (!string.IsNullOrWhiteSpace(douyinAccountId))
                            {
                                usersnsinfoList = await douyinUserSnsInfoRepo.GetListAsync(t => t.AccountId == douyinAccountId && oauthIDList.Contains(t.OpenId) && t.Status == Status.Normal);
                            }
                        }
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList
                                        .Where(t => t.OpenId == item.Value)
                                        .FirstOrDefault(t => userList.Any(u => u.ID == t.UserID));
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }
                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (meiTuanOpenIDParaList != null && meiTuanOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        meiTuanOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.MeiTuanByMT);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    if (dianPingOpenIDParaList != null && dianPingOpenIDParaList.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var oauthIDList = new List<string>();
                        dianPingOpenIDParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                oauthIDList.Add(t.ParaValue);
                            }
                        });

                        var usersnsinfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && oauthIDList.Contains(t.OauthID) && t.Status == Status.Normal && t.SNSEnum == SNSType.MeiTuanByDP);
                        if (usersnsinfoList != null && usersnsinfoList.Count > 0)
                        {
                            var uidList = usersnsinfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = usersnsinfoList.FirstOrDefault(t => t.OauthID == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = (!string.IsNullOrWhiteSpace(user.Avatar) ? user.Avatar : CommonBLL.DefaultAvatar),
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }

                    if (wxMemberCodeParaList?.Count > 0)
                    {
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        var wxCodeList = new List<string>();
                        wxMemberCodeParaList.ForEach(t =>
                        {
                            if (!string.IsNullOrEmpty(t.RefID) && !string.IsNullOrEmpty(t.ParaValue))
                            {
                                dict.Add(t.RefID, t.ParaValue);
                                wxCodeList.Add(t.ParaValue);
                            }
                        });

                        var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
                        if (mall == null)
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                            continue;
                        }

                        //会员池
                        var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                        if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                            continue;
                        }

                        var wxMemberUserSNSInfoList = await wxMemberUserSNSInfoRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.UserBusinessID == userBusinessPool.ID && wxCodeList.Contains(t.WxCode) && t.Status == Status.Normal);

                        if (wxMemberUserSNSInfoList?.Count > 0)
                        {
                            var uidList = wxMemberUserSNSInfoList.Select(t => t.UserID).ToList();
                            var userList = await userRepo.GetListAsync(t => t.ProjectType == projectconfig.ID && uidList.Contains(t.ID) && t.Status == Status.Normal);

                            if (userList != null && userList.Count > 0)
                            {
                                var userIDList = userList.Select(x => x.ID).ToList();
                                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallID && userIDList.Contains(t.UID) && t.IsBindUser == true && t.Status == Status.Normal);
                                foreach (var item in dict)
                                {
                                    var snsUser = wxMemberUserSNSInfoList.FirstOrDefault(t => t.WxCode == item.Value);
                                    if (snsUser != null)
                                    {
                                        var user = userList.FirstOrDefault(t => t.ID == snsUser.UserID);
                                        if (user != null)
                                        {
                                            UserBatchCModel cmodel = new UserBatchCModel()
                                            {
                                                UserID = user.ID,
                                                Mobile = user.Mobile,
                                                NickName = user.NickName,
                                                MallID = mallID,
                                                Avatar = user.Avatar,
                                            };

                                            if (mallCardList != null && mallCardList.Count > 0)
                                            {
                                                var mallcard = mallCardList.FirstOrDefault(t => t.UID == user.ID);
                                                if (mallcard != null)
                                                {
                                                    cmodel.CardNo = mallcard.CardNo;
                                                    cmodel.CardTypeID = mallcard.CardTypeID;
                                                    cmodel.RefID = mallcard.RefID;
                                                    cmodel.UserName = mallcard.UserName;
                                                }
                                            }

                                            DicAdd(item.Key, cmodel);
                                        }
                                        else
                                        {
                                            DicAdd(item.Key, null);
                                        }
                                    }
                                    else
                                    {
                                        DicAdd(item.Key, null);
                                    }
                                }
                            }
                            else
                            {
                                foreach (var item in dict)
                                {
                                    DicAdd(item.Key, null);
                                }
                            }
                        }
                        else
                        {
                            foreach (var item in dict)
                            {
                                DicAdd(item.Key, null);
                            }
                        }
                    }
                    //获取第三方平台ID
                    if (res.Data.UserBatchDic != null && res.Data.UserBatchDic.Count > 0 && res.Data.UserBatchDic.Values != null)
                    {
                        var vlist = res.Data.UserBatchDic.Values.Where(t => t != null && t.MallID == mallID).ToList();
                        if (vlist != null && vlist.Count > 0)
                        {
                            var uidlist = vlist.Select(t => t.UserID).Distinct().ToList();
                            if (uidlist != null && uidlist.Count > 0)
                            {
                                var usnslist = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && uidlist.Contains(t.UserID), includeFieldExp: t => new { t.MallID, t.UserID, t.SNSEnum, t.OauthID,t.APPID });
                                if (usnslist != null && usnslist.Count > 0)
                                {
                                    foreach (var v in vlist)
                                    {
                                        var selectusns = usnslist.Where(t => t.UserID == v.UserID);
                                        if (selectusns != null && selectusns.Count() > 0)
                                        {
                                            foreach (var s in selectusns)
                                            {
                                                if (s.SNSEnum == SNSType.WeiXin)
                                                {
                                                    v.WXOauthID = s.OauthID;
                                                    v.AppID = s.APPID;
                                                }
                                                else if (s.SNSEnum == SNSType.MeiTuan)
                                                {
                                                    v.MeiTuanUID = s.OauthID;
                                                    v.AppID = s.APPID;
                                                }
                                                else if (s.SNSEnum == SNSType.AliPay)
                                                {
                                                    v.AliPayUID = s.OauthID;
                                                    v.AppID = s.APPID;
                                                }
                                                else if (s.SNSEnum == SNSType.EnterpriseWeChat)
                                                {
                                                    v.EnterpriseWeChatOauthID = s.OauthID;
                                                    v.AppID = s.APPID;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }


                    }
                }
            }

            return res;
        }
        #region 获取未读消息数、关注品牌数、签到次数
        /// <summary>
        /// 获取未读消息数、关注店铺数、签到次数
        /// </summary>
        /// <param name="m">UID</param>r
        /// <param name="mid">商场ID</param>
        /// <returns>m|访问结果,nc|未读消息数字,fc|收藏品牌数,cc|签到总数,unc|新版消息中心消息数,p|积分,g|卡名称</returns>
        public static async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCount(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            GetNoticeFavoriteAndCheckinCountResponse res = new GetNoticeFavoriteAndCheckinCountResponse();
            //未读消息数
            long unReadNoticeCount = 0;
            //关注品牌数
            long brandFavoriteCount = 0;
            //签到次数
            long checkinCount = 0;
            //是否开启签到
            bool isOpenCheckIn = false;
            var checkinRewardRuleType = CheckinRewardRuleType.Continuity;

            if (request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
            if (mall != null)
            {

                //var readLog = await readlogRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Type == ReadType.Notification);
                //if (readLog != null)
                //{
                //    unReadNoticeCount = await notificationRepo.CountAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.CreateTime > readLog.LastReadTime);
                //}
                //else
                //{
                //    unReadNoticeCount = await notificationRepo.CountAsync(t => t.MallID == request.MallID && t.Status == Status.Normal);
                //}


                //商场内收藏品牌关联的商家数量
                List<long> shopIDList = await FavoriteBusiness.GetFavoriteShopIDSByMallID(request.UserID, request.MallID);
                if (shopIDList != null)
                {
                    brandFavoriteCount = shopIDList.Count;
                }

                //获取当前的签到匹配到的活动规则
                var now = DateTime.Now;
                var checkinActivity = await checkinActivityRepo.GetAsync(t => t.MallID == request.MallID && t.EffectTime <= now && t.EffectEndTime >= now && t.IsOpenCheckin);

                if (checkinActivity != null)
                {
                    isOpenCheckIn = checkinActivity.IsOpenCheckin;
                    checkinRewardRuleType = checkinActivity.CheckinRewardRuleType;
                }

                var checkinas = await checkinActivityStatisticsRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID);

                //var checkinStat = await checkinStatisticsRepo.GetAsync(t => t.UID == request.UserID && t.MallID == request.MallID);
                if (checkinas != null)
                {
                    checkinCount = checkinas.CheckinDays;// checkinStat.TotalCount;
                }
                //今日签到状态d
                DateTime date = DateTime.Now.Date;
                var checkincount = await checkinRepo.CountAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.CheckinTime > date);

                res.Data = new NoticeFavoriteAndCheckinCountCModel();

                res.Data.IsOpenCheckin = isOpenCheckIn;
                res.Data.BrandFavoriteCount = brandFavoriteCount;
                res.Data.checkinCount = checkinCount;
                res.Data.UnReadNoticeCount = unReadNoticeCount;
                res.Data.IsCheckInToday = checkincount > 0 ? true : false;
                res.Data.CheckinRewardRuleType = checkinRewardRuleType;
            }

            return res;
        }
        #endregion

        #region 用户未读消息


        #endregion

        #region 大礼包

        public static async Task<GetUserGiftPackageResponse> GetUserGiftPackage(GetUserGiftPackageRequest request)
        {
            GetUserGiftPackageResponse res = new GetUserGiftPackageResponse();
            res.Data = new List<UserGiftPackageCModel>();
            if (request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }


            List<UserGiftPackage> userGiftList = null;
            if (request.GiftPackageType.HasValue)
            {
                userGiftList = await userGiftPackageRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.GiftPackageType == request.GiftPackageType && t.IsGet == false);
            }
            else
            {
                userGiftList = await userGiftPackageRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.IsGet == false);
            }

            if (userGiftList == null || userGiftList.Count == 0)
            {
                return res;
            }

            var gift = userGiftList.FirstOrDefault();

            if (gift == null)
            {
                return res;
            }

            //获取礼包配置
            var giftPackage = await giftPackageRepo.GetAsync(t => t.ID == gift.GiftPackageID);
            var getDays = giftPackage?.GetDays;
            //领取有效期判断
            if (getDays > 0 && DateTime.Now.AddDays(-(double)getDays) > gift.CreateTime)
            {
                return res;
            }

            res.Data.Add(new UserGiftPackageCModel()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                GiftPackageID = gift.GiftPackageID,
                GiftPackageName = gift.GiftPackageName,
                GiftPackageRefID = gift.GiftPackageRefID,
                GiftPackageType = gift.GiftPackageType,
                IsGet = gift.IsGet
            });

            return res;
        }

        #endregion
        /// <summary>
        /// 用户查询拓展方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserExpandResponse> GetUserExpand(GetUserExpandRequst request)
        {
            GetUserExpandResponse res = new GetUserExpandResponse();
            if (string.IsNullOrEmpty(request.CarNo))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectconfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var userinfolist = await userInfoRepo.GetListAsync(t => t.CarNO == request.CarNo);
            if (userinfolist != null && userinfolist.Count > 0)
            {
                var uidlist = userinfolist.Select(t => t.UID).ToList();

                var userlist = await userRepo.GetListAsync(t => uidlist.Contains(t.ID));
                if (userlist != null)
                {
                    var user = userlist.FirstOrDefault(t => t.ProjectType == projectconfig.ID);
                    if (user != null)
                    {
                        res.Data = new UserExpandCModel();
                        res.Data.UserID = user.ID;
                    }
                }

            }
            return res;
        }
        /// <summary>
        /// 通过手机号开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<CreateMallCardForOpenResponse> CreateMallCardForOpen(CreateMallCardForOpenRequest request)
        {
            CreateMallCardForOpenResponse res = new CreateMallCardForOpenResponse();

            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallcardsetting = await mallcardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            string key = string.Format("{0}{1}", projectConfig.ID, request.Mobile);
            var isexis = await UniqueIndexCache.Instance.Exist(1, key);
            if (isexis)
            {
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            //判断是否已经开卡或者已经处于开卡中状态
            string keymallcard = string.Format("{0}{1}", request.MallID, request.Mobile);
            var isexismallcard = await UniqueIndexCache.Instance.Exist(2, keymallcard);
            if (isexismallcard)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "正在为您开卡请稍后";
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);

            //手机号获取修改手机号业务任务-存在不允许注册
            var changeMobileBusTask = await userContext.GetChangeMobileBusTaskByMobile(request.MallID, request.Mobile);
            if (changeMobileBusTask != null)
            {
                res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }

            var user = new User();

            //if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0 && mallcardsetting.RequiredFieldsList.Where(t => t.IsMust).ToList().Count > 0)
            //{
            //    res.Code = CodeEnum.Fail.GetValue();
            //    res.Message = "开卡字段不完整";
            //    return res;
            //}
            //判断user数据是否存在

            user.Mobile = request.Mobile;
            user.DataSource = request.DataSource;
            user.MallID = request.MallID;
            user.BusinessSourceID = request.BusinessSourceID;
            user.BusinessSourceData = request.BusinessSourceData;
            var hasuser = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == request.Mobile && t.Status != Mall.Enum.Status.Deleted, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (hasuser == null)
            {
                user.ProjectType = projectConfig.ID;
                user.ID = await userRepo.CreateIncIDAsync();

                //新增用户
                var resuser = await UserBusniess.AddUser(user);
                if (resuser.Code == UserCodeEnum.NotGlobalPhoneRegister.GetValue())
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = resuser.Message;
                    return res;
                }
            }
            else if (hasuser.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }
            else
            {
                user.ID = hasuser.ID;
                user.ProjectType = hasuser.ProjectType;
            }
            if (!string.IsNullOrEmpty(request.OpenID))
            {
                //生成微信关联关系
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OpenID, SNSType.WeiXin,appID:request.AppID);
            }
            //判断是否已经开卡或者已经处于开卡中状态
            // var addmem = await addMemberRepo.GetAsync(t => t.Mobile == addmember.Mobile && t.MallID == request.MallCardCModel.MallID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var addmem = await addMemberRepo.GetAsync(t => t.Mobile == request.Mobile && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (addmem != null)
            {
                if (addmem.SyncState == SyncState.Processing || addmem.SyncState == SyncState.Fail)
                {
                    res.Code = CodeEnum.MallCardOpenProcessing.GetValue();
                    res.Message = CodeEnum.MallCardOpenProcessing.GetDesc();
                    res.Data = addmem.UID;
                    return res;
                }
            }
            //验证是否已经开过卡
            var mallcardOld = await mallCardRepo.GetAsync(t => t.Mobile == request.Mobile && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcardOld != null)
            {
                res.Code = CodeEnum.UserIsMember.GetValue();
                res.Message = CodeEnum.UserIsMember.GetDesc();
                res.Data = mallcardOld.UID;
                return res;
            }

            //CRM1.0与第三方CRM存在冻结会员时不允许开卡
            var crmTypeList = new List<int> { 1, 2 };
            if (crmTypeList.Contains(await userContext.CRMType(request.MallID)))
            {
                var mallCardByFreezed = await mallCardRepo.GetAsync(t => t.Mobile == request.Mobile && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCardByFreezed != null)
                {
                    res.Code = CodeEnum.MallCardIsFreezed.GetValue();
                    res.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                    res.Data = mallCardByFreezed.UID;
                    return res;
                }
            }

            //开卡
            var addmember = new AddMember();
            var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.MallID, user.ID, request.UserInfo, false, false);
            addmember.UID = user.ID;
            addmember.ProjectType = user.ProjectType;
            addmember.SyncState = SyncState.Processing;

            UserInfoBusiness.MergeAddMember(addmember, userinfodm.UserInfo);
            addmember.Mobile = request.Mobile;
            addmember.DataSource = request.DataSource;
            addmember.MallID = request.MallID;
            addmember.CardTypeID = request.MemberCardConfigID;
            addmember.OauthID = request.OpenID;
            addmember.BusinessSourceID = request.BusinessSourceID;
            addmember.BusinessSourceData = request.BusinessSourceData;
            addmember.CardNo = request.CardNo;

            await MallCardBusiness.AddOpenCardAsync(addmember);

            res.Data = user.ID;


            return res;
        }

        public static async Task<ShippingAddressResponse> GetDefaultShippingAddres(ShippingAddressRequest request)
        {
            ShippingAddressResponse res = new ShippingAddressResponse();
            res.Data = new ShippingAddressModel();
            if (request == null || request.UID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var shippingAddress = await shippingAddressRepo.GetDefaultById(request.UID);
            if (shippingAddress != null)
            {
                res.Data.ID = shippingAddress.ID;
                res.Data.UID = shippingAddress.UID;
                res.Data.ShippingName = shippingAddress.ShippingName;
                res.Data.Mobile = shippingAddress.Mobile;
                res.Data.Post = shippingAddress.Post;
                res.Data.ProvincialAreas = shippingAddress.ProvincialAreas;
                res.Data.Address = shippingAddress.Address;
                res.Data.IsDefaultAddress = shippingAddress.IsDefaultAddress;
            }

            return res;

        }

        /// <summary>
        /// 批量获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchUserResponse> GetBatchUser(GetBatchUserRequest request)
        {
            GetBatchUserResponse res = new GetBatchUserResponse();
            res.Data = new List<GetBatchPagingUserCModel>();
            if (request == null || ((request.MallIDList == null || request.MallIDList.Count == 0) && (request.UserIDList == null || request.UserIDList.Count == 0)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserIDList = request.UserIDList.Distinct().ToList();
            request.UserIDList.Remove(0);
            var list = await userRepo.GetBatchUser(request.MallIDList, request.UserIDList, request.Status);
            if (list != null && list.Count > 0)
            {
                foreach (var l in list)
                {
                    res.Data.Add(new GetBatchPagingUserCModel() { ID = l.ID, Mobile = l.Mobile,Status=l.Status });
                }
                //res.Data = ModelConverter.ConvertObject<List<Mc.Mall.Entity.User>, List<UserCModel>>(list);
            }
            return res;
        }
        /// <summary>
        /// 通过手机号给会员打标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> AddMemberTag(AddMemberTagRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.Mobile) || request.MemberTagIDList == null || request.MemberTagIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var response = await GetUser(new UserGetRequest() { MallID = request.MallID, Mobile = request.Mobile });
            if (response.Code == CodeEnum.Success.GetValue())
            {
                var userinfo = await userInfoRepo.GetAsync(t => t.UID == response.Data.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (userinfo != null)
                {
                    if (userinfo.MemberTagIDList == null || userinfo.MemberTagIDList.Count == 0)
                    {
                        await userInfoRepo.FindOneAndUpdateAsync(t => t.ID == userinfo.ID, UserInfoRepo.Update.Set(t => t.MemberTagIDList, request.MemberTagIDList).Set(t => t.UpdateTime, DateTime.Now));
                    }
                    else
                    {
                        var newTagList = request.MemberTagIDList.Where(t => !userinfo.MemberTagIDList.Contains(t)).ToList();
                        if (newTagList != null && newTagList.Count > 0)
                        {
                            newTagList.ForEach(t => userinfo.MemberTagIDList.Add(t));
                            await userInfoRepo.FindOneAndUpdateAsync(t => t.ID == userinfo.ID, UserInfoRepo.Update.Set(t => t.MemberTagIDList, userinfo.MemberTagIDList).Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                }
            }
            else
            {
                res.Code = response.Code;
                res.Message = response.Message;
            }

            return res;
        }
        /// <summary>
        /// 通过手机号删除会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DeleteMemberTag(DeleteMemberTagRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.Mobile) || request.MemberTagIDList == null || request.MemberTagIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var response = await GetUser(new UserGetRequest() { MallID = request.MallID, Mobile = request.Mobile });
            if (response.Code == CodeEnum.Success.GetValue())
            {
                var userinfo = await userInfoRepo.GetAsync(t => t.UID == response.Data.ID, readPreference: ReadPreference.PrimaryPreferred);
                if (userinfo != null)
                {
                    if (userinfo.MemberTagIDList != null && userinfo.MemberTagIDList.Count > 0)
                    {
                        var newTagList = userinfo.MemberTagIDList.Where(t => !request.MemberTagIDList.Contains(t)).ToList();
                        await userInfoRepo.FindOneAndUpdateAsync(t => t.ID == userinfo.ID, UserInfoRepo.Update.Set(t => t.MemberTagIDList, newTagList).Set(t => t.UpdateTime, DateTime.Now));
                    }
                }
            }
            else
            {
                res.Code = response.Code;
                res.Message = response.Message;
            }

            return res;
        }
        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchUserResponse> GetBatchPagingUser(GetBatchPagingUserRequest request)
        {
            GetBatchUserResponse res = new GetBatchUserResponse();
            res.Data = new List<GetBatchPagingUserCModel>();
            if (request == null || ((request.MallIDList == null || request.MallIDList.Count == 0) && (request.UserIDList == null || request.UserIDList.Count == 0)) || request.PageSize <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.UserIDList != null && request.UserIDList.Count > 0)
            {
                request.UserIDList = request.UserIDList.Distinct().ToList();
                request.UserIDList.Remove(0);
            }
            var list = await userRepo.GetBatchPagingUser(request.ProjectType, request.MallIDList, request.UserIDList, request.Status, request.PagingUserID, request.PageSize);
            if (list != null && list.Count > 0)
            {
                foreach (var l in list)
                {
                    res.Data.Add(new GetBatchPagingUserCModel() { ID = l.ID, Mobile = l.Mobile, MallID = l.MallID, ProjectType = l.ProjectType });
                }
                //res.Data = ModelConverter.ConvertObject<List<Mc.Mall.Entity.User>, List<UserCModel>>(list);
            }

            return res;
        }

        /// <summary>
        /// 批量获取用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchUserIDResponse> GetBatchUserID(GetBatchUserIDRequest request)
        {
            GetBatchUserIDResponse res = new GetBatchUserIDResponse();
            res.Data = new List<long>();
            if (request == null || request.UserIDList == null || request.UserIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserIDList = request.UserIDList.Distinct().ToList();
            request.UserIDList.Remove(0);
            var list = await userInfoRepo.GetBatchUserID(request.UserIDList, request.Sex, request.StartTime, request.EndTime, request.MinAge, request.MaxAge);
            if (list != null && list.Count > 0)
            {
                res.Data = list;
            }

            return res;
        }

        /// <summary>
        /// 批量获取用户资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetBatchUserInfoResposne> GetBatchUserInfo(GetBatchUserInfoRequest request)
        {
            GetBatchUserInfoResposne res = new GetBatchUserInfoResposne();
            res.Data = new List<UserInfoModel>();
            if (request == null || request.UserIDList == null || request.UserIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.UserIDList = request.UserIDList.Distinct().ToList();
            request.UserIDList.Remove(0);

            var list = await userInfoRepo.GetListAsync(t => request.UserIDList.Contains(t.UID), includeFieldExp: t => new { t.Age, t.Birthday, t.Gender, t.UID, t.UserName });
            if (list != null && list.Count > 0)
            {
                foreach (var l in list)
                {
                    res.Data.Add(new UserInfoModel() { Age = l.Age, Birthday = l.Birthday, Gender = l.Gender, UID = l.UID, UserName = l.UserName });
                }
            }
            return res;
        }

        /// <summary>
        /// 根据用户ID获取会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMemberTagByUserIDResponse> GetMemberTagByUserID(GetMemberTagByUserIDRequest request)
        {
            GetMemberTagByUserIDResponse res = new GetMemberTagByUserIDResponse();
            res.Data = new UserMemberTagCModel();
            res.Data.MemberTagList = new List<MemberTagCModel>();

            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userRes = await GetUser(new UserGetRequest() { MallID = request.MallID, UID = request.UserID });
            if (userRes.Code != CodeEnum.Success.GetValue())
            {
                res.Code = userRes.Code;
                res.Message = userRes.Message;
                return res;
            }

            res.Data.MallID = userRes.Data.MallID;
            res.Data.UserID = userRes.Data.ID;

            var userinfo = await userInfoRepo.GetAsync(t => t.UID == userRes.Data.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo != null && userinfo.MemberTagIDList != null && userinfo.MemberTagIDList.Count > 0)
            {
                var memberTagList = await memberTagRepo.GetListAsync(t => userinfo.MemberTagIDList.Contains(t.ID));
                if (memberTagList != null && memberTagList.Count > 0)
                {
                    memberTagList.ForEach(t => res.Data.MemberTagList.Add(new MemberTagCModel()
                    {
                        ID = t.ID,
                        MallID = t.MallID,
                        TagName = t.TagName,
                        Content = t.Content
                    }));
                }
            }

            return res;
        }

        /// <summary>
        /// 获取会员标签（商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMemberTagListResponse> GetMemberTagList(GetMemberTagListRequest request)
        {
            GetMemberTagListResponse res = new GetMemberTagListResponse();
            res.Data = new List<MemberTagCModel>();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var memberTagList = await memberTagRepo.GetListAsync(t => t.MallID == request.MallID && !t.IsDel, sortExp: t => t.ID, sortType: SortType.Ascending);
            if (memberTagList != null && memberTagList.Count > 0)
            {
                memberTagList.ForEach(t => res.Data.Add(new MemberTagCModel()
                {
                    ID = t.ID,
                    MallID = t.MallID,
                    TagName = t.TagName,
                    Content = t.Content
                }));
            }
            return res;
        }
        /// <summary>
        /// 获取lightuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetLightUIDResponse> GetLightUID(GetLightUIDRequest request)
        {
            GetLightUIDResponse res = new GetLightUIDResponse();

            if (request.MallID == 0 || string.IsNullOrEmpty(request.APPUUID) || request.AppType.GetValue() == 0)
            {
                res.Code = Mc.Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }
           
            var lightuser = await lightUserRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.APPUUID == request.APPUUID && t.AppType == request.AppType, readPreference: ReadPreference.PrimaryPreferred);
            if (lightuser == null)
            {
                string key = request.MallID + "_" + request.AppType.GetValue() + "_" + request.APPUUID;
                if (await UniqueIndexCache.Instance.Exist(6, key))
                {
                    res.Code = -1;
                    res.Message = "2s内连续提交";
                    return res;
                }

                lightuser = new LightUser()
                {
                    AppType = request.AppType,
                    APPUUID = request.APPUUID,
                    MallID = request.MallID,
                    LightUID = Guid.NewGuid().ToString().Replace("-", "")
                };
                await lightUserRepo.InsertAsync(lightuser);
                res.Data = new LightUserCModel();
                res.Data.LightUID = lightuser.LightUID;
                res.Data.MallID = lightuser.MallID;
                res.Data.AppType = lightuser.AppType;
                res.Data.APPUUID = lightuser.APPUUID;
            }
            else
            {
                res.Data = new LightUserCModel();
                res.Data.LightUID = lightuser.LightUID;
                res.Data.MallID = lightuser.MallID;
                res.Data.AppType = lightuser.AppType;
                res.Data.APPUUID = lightuser.APPUUID;
            }
            return res;
        }

        /// <summary>
        /// Post用户V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserPostResponse> PostUserV2(UserPostRequestV2 request)
        {
            UserPostResponse res = new UserPostResponse();
            if (request == null
                || request.UserPostCModel == null
                || request.UserPostCModel.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.UserPostCModel.MallID);

            if (request.UserPostCModel.ID == 0)
            {
                if (string.IsNullOrEmpty(request.UserPostCModel.Mobile))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.UserPostCModel.MallID));
                if (projectConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—projectConfig不存在";
                    return res;
                }

                //判断user数据是否存在
                string key = string.Format("{0}{1}", projectConfig.ID, request.UserPostCModel.Mobile);
                var isexis = await UniqueIndexCache.Instance.Exist(1, key);
                if (isexis)
                {
                    res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                    res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                    return res;
                }
                var hasuser = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.Mobile == request.UserPostCModel.Mobile && (t.Status == Mall.Enum.Status.Normal || t.Status == Status.Freezed), readPreference: ReadPreference.PrimaryPreferred);
                if (hasuser != null)
                {
                    res.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                    res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                    return res;
                }

                if (!string.IsNullOrEmpty(request.UserPostCModel.NewPwd))
                {
                    request.UserPostCModel.NewPwd = Common.StrToMd5(request.UserPostCModel.NewPwd);
                }

                var userid = await userRepo.CreateIncIDAsync();
                request.UserPostCModel.ID = userid;

                User user = new Mall.Entity.User() { ID = userid, ProjectType = projectConfig.ID, MallID = request.UserPostCModel.MallID, Mobile = request.UserPostCModel.Mobile, Pwd = request.UserPostCModel.NewPwd, DataSource = request.UserPostCModel.DataSource, IP = request.UserPostCModel.IP, BusinessSourceID = request.UserPostCModel.BusinessSourceID, BusinessSourceData = request.UserPostCModel.BusinessSourceData };
                var resuser = await UserBusniess.AddUser(user);
                if (resuser.Code != 1)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = resuser.Message;
                    return res;
                }
                if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                {
                    await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserPostCModel.OpenID, request.UserPostCModel.SNSType,appID:request.UserPostCModel.AppID);
                }

                var userinfo = new UserInfo();
                userinfo.UID = user.ID;
                userinfo.ProjectType = user.ProjectType;
                userinfo.MallID = user.MallID;
                //生成userinfo
                var hasuserinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID && t.Status == Status.Normal);
                if (hasuserinfo != null)
                {
                    userinfo = hasuserinfo;
                }

                try
                {
                    ///用户确认用户协议
                    //await AgreementService.UserAgreementConfirm(new UserAgreementConfirmRequest() { MallID = request.UserPostCModel.MallID, UserID = user.ID });
                    await AgreementV2Service.UserAgreementConfirmV2(new UserAgreementConfirmV2Request() { MallID = request.UserPostCModel.MallID, UserID = user.ID });
                }
                catch { }

                await UserInfoBusiness.MergeUserInfo(request.UserPostCModel.MallID, userinfo, request.UserInfo);
                if (userinfo.ID == 0)
                {
                    await userInfoRepo.InsertAsync(userinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    await userInfoRepo.UpdateOneAsync(t => t.ID == user.ID, userinfo);
                }

                await UserBusniess.PerfectUserInfoBonus(request.UserPostCModel.MallID, userinfo, isOpenCard: true, isSendMQPerfectUserInfo: false);

                res.Data = user.ID;
            }
            else
            {
                //更改
                var user = await userContext.GetUser(request.UserPostCModel.MallID, request.UserPostCModel.ID);
                if (user == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                user.NickName = !string.IsNullOrWhiteSpace(request.UserPostCModel.NickName) ? request.UserPostCModel.NickName : user.NickName;
                user.Avatar = !string.IsNullOrWhiteSpace(request.UserPostCModel.Avatar) ? request.UserPostCModel.Avatar : user.Avatar;
                user.UpdateTime = DateTime.Now;
                await userContext.UpdateUser(user);
                //更新openid
                if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                {
                    //OauthID不为空的情况下，绑定或更新user和authid之间关系
                    if (!string.IsNullOrEmpty(request.UserPostCModel.OpenID))
                    {
                        await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserPostCModel.OpenID, request.UserPostCModel.SNSType,appID:request.UserPostCModel.AppID);

                        if (request.UserPostCModel.SNSType == SNSType.WeiXin)
                        {
                            //获取微信用户信息
                            var issub = await UserBusniess.WXUserInfoCheck(request.UserPostCModel.MallID, request.UserPostCModel.OpenID, user);
                        }
                    }
                }

                //更新会员信息
                var userinfodm = await UserInfoBusiness.UpdateUserInfo(user.ProjectType, request.UserPostCModel.MallID, user.ID, request.UserInfo, updatorID: request.UserPostCModel.UpdatorID, updator: request.UserPostCModel.Updator,modifySource: request.ModifySource);
                if (userinfodm.DStatus != 1)
                {
                    res.Code = userinfodm.DStatus;
                    res.Message = userinfodm.Message;
                }
                res.Data = user.ID;
            }

            return res;
        }

        /// <summary>
        /// 获取LightUser
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetLightUserResponse> GetLightUser(GetLightUserRequest request)
        {
            GetLightUserResponse res = new GetLightUserResponse();

            if (request.MallID == 0 || string.IsNullOrEmpty(request.LightUID) || request.AppType.GetValue() == 0)
            {
                res.Code = Mc.Mall.Code.CodeEnum.ParamsError.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var lightUser = await lightUserRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.LightUID == request.LightUID && t.AppType == request.AppType, readPreference: ReadPreference.PrimaryPreferred);
            if (lightUser != null)
            {
                res.Data = new LightUserCModel();
                res.Data.MallID = lightUser.MallID;
                res.Data.AppType = lightUser.AppType;
                res.Data.LightUID = lightUser.LightUID;
                res.Data.APPUUID = lightUser.APPUUID;
            }
            return res;
        }

        /// <summary>
        /// 修改用户手机（带国际区号）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ChangeMobileWithCountryCodeAsync(ChangeMobileWithoutNotificationRequest request)
        {
            var response = new ResponseModel();
            // 参数校验
            if (request.MallID == 0 || string.IsNullOrEmpty(request.Mobile) || request.UID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            // 商场校验
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                response.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                response.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return response;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByID(request.MallID, request.UID);
            if (user == null)
            {
                response.Code = CodeEnum.UserIsNull.GetValue();
                response.Message = "用户不存在";
                return response;
            }

            if (!request.Mobile.EndsWith($"-{user.Mobile}") || request.Mobile == user.Mobile)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "不符合手机号更新条件";
                return response;
            }

            var mobileCheck = await userContext.GetUserByMobile(request.MallID, request.Mobile);
            if (mobileCheck != null)
            {
                response.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                response.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return response;
            }

            var result = await userContext.ChangeUserMobileWithoutNotificationAsync(request.MallID, request.UID, request.Mobile, user.Mobile, request.Remark);
            if (result.DStatus == 1)
            {
                return response;
            }

            response.Code = result.DStatus;
            response.Message = result.Message;
            return response;
        }

        /// <summary>
        /// 获取用户信息集合（暂提供给分销App）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserListByInvitedUIDResponse> GetUserListByInvitedUID(GetUserListByInvitedUIDRequest request)
        {
            var res = new GetUserListByInvitedUIDResponse
            {
                Data = new List<GetUserListCModel>()
            };
            if (request == null || request.MallID <= 0 || request.InvitedUID <= 0 || request.PageSize <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置-projectConfig不存在";
                return res;
            }

            // 先根据邀请人ID查询会员信息
            var mallCards = await mallCardRepo.GetUserListPaging(projectConfig.ID, request.InvitedUID, request.CreateStartTime, request.CreateEndTime, request.PagingUserID, request.PageSize);
            if (mallCards == null || !mallCards.Any())
            {
                return res;
            }

            // 根据会员用户ID列表查询用户信息
            var userIds = mallCards.Select(x => x.UID).ToList();
            var users = await userRepo.GetUserListByIds(projectConfig.ID, userIds);
            if (users == null || !users.Any())
            {
                return res;
            }

            foreach (var item in users)
            {
                res.Data.Add(new GetUserListCModel()
                {
                    ID = item.ID,
                    Mobile = item.Mobile,
                    MallID = item.MallID,
                    Avatar = (!string.IsNullOrWhiteSpace(item.Avatar) ? item.Avatar : CommonBLL.DefaultAvatar),
                    NickName = item.NickName,
                    CreateTime = item.CreateTime,
                    ProjectType = item.ProjectType,
                });
            }

            return res;
        }

        /// <summary>
        /// 登录-根据OpenID+SNSType（暂提供给分销App）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UserLoginCModelResponse> LoginBySnsType(LoginBySnsTypeRequest request)
        {
            UserLoginCModelResponse res = new UserLoginCModelResponse();
            if (request == null
                || request.MallID == 0
                || request.SNSType == 0
                || (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.OpenID)))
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

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            User user = null;
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userRepo.GetAsync(r => r.Mobile == request.Mobile && r.ProjectType == projectConfig.ID && r.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
            }
            else
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == request.SNSType, readPreference: ReadPreference.PrimaryPreferred);
                if (usersnsinfo != null)
                {
                    user = await userRepo.GetAsync(t => t.ProjectType == projectConfig.ID && t.ID == usersnsinfo.UserID && t.Status == Mall.Enum.Status.Normal);
                }
            }

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }

            //完善 userid，wxopenid
            if (!string.IsNullOrEmpty(request.OpenID))
            {
                await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OpenID, request.SNSType,appID:request.AppID);

                if (request.SNSType == SNSType.WeiXin)
                {
                    //获取微信用户信息
                    var issub = await UserBusniess.WXUserInfoCheck(request.MallID, request.OpenID, user);
                }
            }

            //轻UID绑定
            await LightUserBusiness.BindLightUserAndUser(request.LightUID, user.ID);
            //更新登录数据，完成登录逻辑
            var usertoken = await UserBusniess.AddOrUpdateToken(user.Token, user.ID, user.ProjectType);

            //激活集团会员
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            await userContext.ActiveMallCard(request.MallID, user.ID, "", "", "");

            res.Data = new UserLoginCModel();

            if (string.IsNullOrWhiteSpace(usertoken.Token))
            {
                res.Code = CodeEnum.UserTokenIsNull.GetValue();
                res.Message = CodeEnum.UserTokenIsNull.GetDesc();
            }

            res.Data.MallID = request.MallID;
            res.Data.Token = usertoken.Token;
            res.Data.UID = user.ID;
            res.Data.Mobile = user.Mobile;
            res.Data.ProjectType = user.ProjectType;

            var userLoginWays = UserLoginWays.Unknown;
            switch (request.SNSType)
            {
                case SNSType.WeiXin:
                    userLoginWays = UserLoginWays.Weixin;
                    break;
                case SNSType.WeChatMiniProgram:
                    userLoginWays = UserLoginWays.MiniWeixin;
                    break;
                case SNSType.AliPay:
                    userLoginWays = UserLoginWays.AliPayMini;
                    break;
                case SNSType.Yunshanfu:
                    userLoginWays = UserLoginWays.YunShanFu;
                    break;
                case SNSType.DistributionApp:
                    userLoginWays = UserLoginWays.DistributionApp;
                    break;
                default:
                    userLoginWays = UserLoginWays.Third;
                    break;
            }

            #region 用户登录日志
            var userLoginLog = new UserLoginLog()
            {
                MallID = mall.ID,
                GroupID = mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                ProjectID = user.ProjectType,
                UserID = user.ID,
                Token = usertoken.Token,
                LoginWay = userLoginWays,
            };

            await userLoginLogRepo.InsertAsync(userLoginLog);
            #endregion
            #region 用户登录发布订阅
            UserBusniess.SendUserLoginMQ(userLoginLog.ProjectID, userLoginLog.MallID, userLoginLog.UserID, user.Mobile, userLoginLog.CreateTime, userLoginLog.LoginWay, userLoginLog.Token);
            #endregion
            return res;
        }

        /// <summary>
        /// 查询用户V2
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<GetUserV2Response> GetUserV2(GetUserV2Request request)
        {
            GetUserV2Response res = new GetUserV2Response();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var user = await UserBusniess.GetUser(request.MallID, request.UserID, request.Mobile, request.OpenID, request.SNSType);

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }

            if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }

            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                user.Avatar = CommonBLL.DefaultAvatar;
            }

            res.Data = ModelConverter.ConvertObject<Mall.Entity.User, UserV2CModel>(user);
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                res.Data.IsHasPwd = true;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

            if (userSnsInfo != null)
            {
                res.Data.OpenID = userSnsInfo.OauthID;
                res.Data.AppID = userSnsInfo.APPID;
            }

            //只查询用户
            if (!request.IsQueryUserInfo)
            {
                return res;
            }

            #region 用户资料
            var userInfo = await userInfoRepo.GetAsync(t => t.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userInfo == null)
            {
                return res;
            }
            res.Data.UserInfo = ConvertUserV2CModel(userInfo);
            #endregion

            return res;
        }

        /// <summary>
        /// 查询用户V2
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<GetFreezedUserResponse> GetFreezedUser(GetFreezedUserRequest request)
        {
            GetFreezedUserResponse res = new GetFreezedUserResponse();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置-projectConfig不存在";
                return res;
            }

            var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.ProjectType == projectConfig.ID && t.Status == Status.Freezed);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNullForLogin.GetValue();
                res.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                return res;
            }

            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                user.Avatar = CommonBLL.DefaultAvatar;
            }

            res.Data = ModelConverter.ConvertObject<Mall.Entity.User, UserV2CModel>(user);
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                res.Data.IsHasPwd = true;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);

            if (userSnsInfo != null)
            {
                res.Data.OpenID = userSnsInfo.OauthID;
                res.Data.AppID = userSnsInfo.APPID;
            }

            //只查询用户
            if (!request.IsQueryUserInfo)
            {
                return res;
            }

            #region 用户资料
            var userInfo = await userInfoRepo.GetAsync(t => t.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userInfo == null)
            {
                return res;
            }
            res.Data.UserInfo = ConvertUserV2CModel(userInfo);
            #endregion

            return res;
        }

        /// <summary>
        /// 冻结/解冻用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UserChangeStatus(UserChangeStatusRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            List<Status> supportStatus = new List<Status>() {Status.Normal,Status.Freezed };
            if (supportStatus.Contains(request.Status) == false)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "仅支持冻结或者解冻操作";
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID) && t.Status == Status.Normal);
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var user = await userRepo.GetAsync(x => x.ID == request.UserID && x.ProjectType == projectConfig.ID);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            
            if (request.Status == Status.Freezed)
            {
                try
                {
                    //冻结用户时,强制退登
                    LoginOutRequest loginOutRequest = new LoginOutRequest();
                    request.Header.Token = user.Token;
                    request.MallID = user.MallID;
                    request.UserID = user.ID;
                    var loginOutRes = await LoginOut(loginOutRequest);
                }
                catch { }

                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Freezed).Set(t => t.LogicID, user.ID).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, request.UpdateID).Set(x => x.Updator, request.Updator));
                //  抖音来客处理
                //try
                //{
                //    var douyinUserSnsInfo = await douyinUserSnsInfoRepo.GetAsync(x => x.UserID == user.ID && x.Status == Status.Normal);
                //    if (douyinUserSnsInfo != null)
                //    {
                //        var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                //        await observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = request.MallID, UserID = user.ID, Act = 3, SNSType = SNSType.DouyinByLaike });
                //    }
                //}
                //catch { }

            }
            else if (request.Status == Status.Normal)
            {
                await userRepo.FindOneAndUpdateAsync(x => x.ID == user.ID, u => u.Set(x => x.Status, Status.Normal).Set(t => t.LogicID, null).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, request.UpdateID).Set(x => x.Updator, request.Updator));
            }
            else {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "仅支持冻结或者解冻操作";
                return res;
            }

            //记录用户冻结/解冻记录
            ChangeUserStatusHistory changeUserStatusObj = new ChangeUserStatusHistory
            {
                CreateTime = DateTime.Now,
                Remark = request.Remark,
                MallID = user.MallID,
                Updator = request.Updator,
                UpdatorID = request.UpdateID,
                UpdateStatus = request.Status,
                TableKeyID = user.ID,
                UserUpdateStatusType = UserUpdateStatusType.User
            };
            await changeUserStatusHistoryRepo.InsertAsync(changeUserStatusObj);

            //用户冻结/解冻发布订阅
            UserBusniess.SendUserChangeStatusMQ(user.ProjectType, user.MallID, user.ID, user.Mobile, DateTime.Now, request.Status, request.Remark, request.Updator, request.UpdateID);

            return res;

        }

        /// <summary>
        /// UserV2CModel 实体赋值
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        private static UserInfoV2CModel ConvertUserV2CModel(UserInfo userInfo)
        {
            UserInfoV2CModel model = new UserInfoV2CModel();
            if (userInfo == null)
            {
                return null;
            }
            model.UserName = userInfo.UserName;
            model.Gender = userInfo.Gender;
            model.Age = userInfo.Age;
            model.Birthday = userInfo.Birthday;
            if (model.Birthday.HasValue)
            {
                //生日填写过的以生日为准计算年龄
                var nowNum = 0;
                var birNum = 0;
                if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                    int.TryParse(model.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                {
                    model.Age = (nowNum - birNum) / 10000;
                }
            }
            //出生年份有值的以出生年份为准计算年龄
            if (userInfo.BirthorYear.HasValue && userInfo.BirthorYear.Value > 0)
            {
                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                model.Age = (curYear - userInfo.BirthorYear.Value) > 0 ? (curYear - userInfo.BirthorYear.Value) : 0;
            }
            model.IDNum = userInfo.IDNum;
            model.Email = userInfo.Email;
            model.Education = userInfo.Education;
            model.Marital = userInfo.Marital;
            model.HasChildren = userInfo.HasChildren;
            model.ChildrenCount = userInfo.ChildrenCount.HasValue ? userInfo.ChildrenCount.Value : 0;
            model.ProvincialAreas = userInfo.ProvincialAreas;
            model.Address = userInfo.Address;
            model.Business = userInfo.Business;
            model.Income = userInfo.Income;
            model.Conveyance = userInfo.Conveyance;
            model.Wechat = userInfo.Wechat;
            model.Reference = userInfo.Reference;
            model.InviteCode = userInfo.InviteCode;
            model.HobbyList = userInfo.HobbyList;
            model.ThirdCardNo = userInfo.ThirdCardNo;
            model.IsPostal = userInfo.IsPostal.HasValue ? userInfo.IsPostal.Value : false;
            model.FocusInfoList = userInfo.FocusInfoList;
            model.AcceptInfoTypeList = userInfo.AcceptInfoTypeList;
            model.ShoppingInterestList = userInfo.ShoppingInterestList;
            model.ActiveInterestList = userInfo.ActiveInterestList;
            model.CarNO = userInfo.CarNO;
            model.CredentialsType = userInfo.CredentialsType;
            model.Credentials = userInfo.Credentials;
            model.ChildrenBirthday1 = userInfo.ChildrenBirthday1;
            model.ChildrenBirthday2 = userInfo.ChildrenBirthday2;
            model.ChildrenBirthday3 = userInfo.ChildrenBirthday3;
            model.Remark1 = userInfo.Remark1;
            model.Remark2 = userInfo.Remark2;
            model.Remark3 = userInfo.Remark3;
            model.Remark4 = userInfo.Remark4;
            model.Remark5 = userInfo.Remark5;
            model.Remark6 = userInfo.Remark6;
            model.Remark7 = userInfo.Remark7;
            model.Remark8 = userInfo.Remark8;
            model.Remark9 = userInfo.Remark9;
            model.Remark10 = userInfo.Remark10;
            model.Remark11 = userInfo.Remark11;
            model.Remark12 = userInfo.Remark12;
            model.Remark13 = userInfo.Remark13;
            model.Remark14 = userInfo.Remark14;
            model.Remark15 = userInfo.Remark15;
            model.Remark16 = userInfo.Remark16;
            model.Remark17 = userInfo.Remark17;
            model.Remark18 = userInfo.Remark18;
            model.Remark19 = userInfo.Remark19;
            model.Remark20 = userInfo.Remark20;

            return model;
        }

        /// <summary>
        /// 绑定用户与SNS关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> BindUserAndUserSNSInfo(BindUserAndUserSNSInfoRequest request)
        {
            ResponseModel res = new ResponseModel();
            #region 参数验证
            if (request == null
                    || request.MallID <= 0
                    || request.UserID <= 0
                    || string.IsNullOrWhiteSpace(request.OpenID)
                    || string.IsNullOrWhiteSpace(request.APPID)
                    || request.SNSType == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            #endregion

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var user = await userContext.GetUserByID(request.MallID, request.UserID);

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            else if (user.Status == Status.Deleted)
            {
                res.Code = CodeEnum.UserIsDeleteForLogin.GetValue();
                res.Message = CodeEnum.UserIsDeleteForLogin.GetDesc();
                return res;
            }
            else if (user.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }

            //绑定第三方平台UID和用户关系
            await UserBusniess.BindUserAndUserSNSInfo(user.ProjectType, request.MallID, user.ID, request.OpenID, request.SNSType, appID: request.APPID);
            return res;
        }

        /// <summary>
        /// 根据UnionID获取用户
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<UserGetResponse> GetUserByUnionID(UserGetByUnionIDRequest request)
        {
            UserGetResponse res = new UserGetResponse();
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.UnionID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var wxUserInfo =await wxUserInfoRepo.GetAsync(x => x.MallID == request.MallID && x.Unionid.Equals(request.UnionID), readPreference: ReadPreference.PrimaryPreferred);
            if (wxUserInfo == null || string.IsNullOrEmpty(wxUserInfo.Openid))
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == wxUserInfo.Openid && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
            if (userSnsInfo == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            Mall.Entity.User user = null;
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            user = await userContext.GetUser(request.MallID, userSnsInfo.UserID);

            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            if (string.IsNullOrWhiteSpace(user.Avatar))
            {
                user.Avatar = CommonBLL.DefaultAvatar;
            }

            res.Data = ModelConverter.ConvertObject<Mall.Entity.User, UserCModel>(user);
            if (!string.IsNullOrEmpty(user.Pwd))
            {
                res.Data.IsHasPwd = true;
            }

            res.Data.OpenID = userSnsInfo.OauthID;
            res.Data.AppID = userSnsInfo.APPID;

            #region 用户资料
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
            if (userinfo == null)
            {
                return res;
            }
            res.Data.UserName = userinfo.UserName;
            res.Data.Gender = userinfo.Gender.HasValue ? userinfo.Gender.Value : GenderType.Unknown;
            res.Data.Gender_New = userinfo.Gender;
            res.Data.Age = userinfo.Age.HasValue ? userinfo.Age.Value : 0;
            res.Data.Age_New = userinfo.Age;
            res.Data.Birthday = userinfo.Birthday;
            if (res.Data.Birthday.HasValue)
            {
                //生日填写过的以生日为准计算年龄
                var nowNum = 0;
                var birNum = 0;
                if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                    int.TryParse(res.Data.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                {
                    res.Data.Age = (nowNum - birNum) / 10000;
                    res.Data.Age_New = (nowNum - birNum) / 10000;
                }
            }
            //出生年份有值的以出生年份为准计算年龄
            if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
            {
                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                res.Data.Age_New = res.Data.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
            }
            res.Data.IDNum = userinfo.IDNum;
            res.Data.Email = userinfo.Email;
            res.Data.Education = userinfo.Education;
            res.Data.Marital = userinfo.Marital;
            res.Data.HasChildren = userinfo.HasChildren;
            res.Data.ChildrenCount = userinfo.ChildrenCount.HasValue ? userinfo.ChildrenCount.Value : 0;
            res.Data.ChildrenCount_New = userinfo.ChildrenCount;
            res.Data.ProvinceID = userinfo.ProvinceID;
            res.Data.Province = userinfo.Province;
            res.Data.CityID = userinfo.CityID;
            res.Data.City = userinfo.City;
            res.Data.DistrictsID = userinfo.DistrictsID;
            res.Data.Districts = userinfo.Districts;
            res.Data.ProvincialAreas = userinfo.ProvincialAreas;
            res.Data.Address = userinfo.Address;
            res.Data.Business = userinfo.Business;
            res.Data.Income = userinfo.Income;
            res.Data.Conveyance = userinfo.Conveyance;
            res.Data.Wechat = userinfo.Wechat;
            res.Data.Reference = userinfo.Reference;
            res.Data.InviteCode = userinfo.InviteCode;
            res.Data.HobbyList = userinfo.HobbyList;
            res.Data.ThirdCardNo = userinfo.ThirdCardNo;
            res.Data.IsPostal = userinfo.IsPostal.HasValue ? userinfo.IsPostal.Value : false;
            res.Data.IsPostal_New = userinfo.IsPostal.HasValue ? userinfo.IsPostal : null;
            res.Data.FocusInfoList = userinfo.FocusInfoList;
            res.Data.AcceptInfoTypeList = userinfo.AcceptInfoTypeList;
            res.Data.ShoppingInterestList = userinfo.ShoppingInterestList;
            res.Data.ActiveInterestList = userinfo.ActiveInterestList;
            res.Data.CarNO = userinfo.CarNO;
            res.Data.CredentialsType = userinfo.CredentialsType;
            res.Data.Credentials = userinfo.Credentials;
            res.Data.ChildrenBirthday1 = userinfo.ChildrenBirthday1;
            res.Data.ChildrenBirthday2 = userinfo.ChildrenBirthday2;
            res.Data.ChildrenBirthday3 = userinfo.ChildrenBirthday3;
            res.Data.Remark1 = userinfo.Remark1;
            res.Data.Remark2 = userinfo.Remark2;
            res.Data.Remark3 = userinfo.Remark3;
            res.Data.Remark4 = userinfo.Remark4;
            res.Data.Remark5 = userinfo.Remark5;
            res.Data.Remark6 = userinfo.Remark6;
            res.Data.Remark7 = userinfo.Remark7;
            res.Data.Remark8 = userinfo.Remark8;
            res.Data.Remark9 = userinfo.Remark9;
            res.Data.Remark10 = userinfo.Remark10;
            res.Data.Remark11 = userinfo.Remark11;
            res.Data.Remark12 = userinfo.Remark12;
            res.Data.Remark13 = userinfo.Remark13;
            res.Data.Remark14 = userinfo.Remark14;
            res.Data.Remark15 = userinfo.Remark15;
            res.Data.Remark16 = userinfo.Remark16;
            res.Data.Remark17 = userinfo.Remark17;
            res.Data.Remark18 = userinfo.Remark18;
            res.Data.Remark19 = userinfo.Remark19;
            res.Data.Remark20 = userinfo.Remark20;
            #endregion

            #region 用户曾注销标记
            var userLoginOffHistory = await userLoginOffHistoryRepo.GetByMobile(user.ProjectType, user.Mobile);
            if (userLoginOffHistory != null)
            {
                res.Data.IsLoginOffOnce = true;
                res.Data.LastLoginOffTime = userLoginOffHistory.CreateTime;
            }

            #endregion

            return res;
        }


        /// <summary>
        /// 根据MiniOpenID获取用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserForOpenResponse> GetUserByMiniOpenID(UserGetByMiniOpenIDRequest request)
        {
            GetUserForOpenResponse res = new GetUserForOpenResponse();
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.MiniOpenID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var wXOpenidAndMimi = await wXOpenidAndMimiRepo.GetAsync(x => x.MallID == request.MallID && x.MiniOpenID.Equals(request.MiniOpenID) && x.Status == Status.Normal);
            if (wXOpenidAndMimi == null || string.IsNullOrEmpty(wXOpenidAndMimi.OpenID))
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == wXOpenidAndMimi.OpenID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
            if (userSnsInfo == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            GetUserForOpenRequest getUserForOpenRequest = new GetUserForOpenRequest()
            {
                MallID = request.MallID,
                UID = userSnsInfo.UserID,
                ISRealBonus = false,
                MallCardSNStype = null
            };

            return await GetUserForOpen(getUserForOpenRequest);
        }

        /// <summary>
        /// 获取风控中心分级处置配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetUserRiskCenterDisposeConfigResponse> GetUserRiskCenterDisposeConfig(GetUserRiskCenterDisposeConfigRequest request)
        {
            GetUserRiskCenterDisposeConfigResponse res = new GetUserRiskCenterDisposeConfigResponse();
            if (request == null || request.MallID == 0 || request.Scene == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userRiskCenterDisposeConfig = await userRiskCenterDisposeConfigRepo.GetAsync(x => x.MallID == request.MallID && x.Scene==request.Scene && x.Status == Status.Normal);
            if (userRiskCenterDisposeConfig == null)
            {
                res.Code = CodeEnum.DataIsNull.GetValue();
                res.Message = CodeEnum.DataIsNull.GetDesc();
                return res;
            }

            DisposeConfigItem disposeConfigItem = new DisposeConfigItem()
            {
                Scene = userRiskCenterDisposeConfig.Scene,
                IsEnable = userRiskCenterDisposeConfig.IsEnable,
                EnableStartTime = userRiskCenterDisposeConfig.EnableStartTime,
                EnableEndTime = userRiskCenterDisposeConfig.EnableEndTime,
                DispositionRules = userRiskCenterDisposeConfig.DispositionRules,
                LossAmount = userRiskCenterDisposeConfig.LossAmount,
            };

            res.Data = disposeConfigItem;

            return res;
        }

    }

}
