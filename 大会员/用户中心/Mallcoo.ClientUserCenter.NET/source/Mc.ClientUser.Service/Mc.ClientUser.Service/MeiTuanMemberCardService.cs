using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using Raven.Rpc.Tracing.Helpers;
using Mc.ClientUser.Util;
using Mc.ClientUser.Code;

namespace Mc.ClientUser.Service;

/// <summary>
/// 美团点评会员卡服务
/// </summary>
public static class MeiTuanMemberCardService
{
    private static readonly UserRepo userRepo = RepositoryContainer.Resolve<UserRepo>();
    private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
    private static readonly UserInfoRepo userInfoRepo = RepositoryContainer.Resolve<UserInfoRepo>();
    private static readonly MallCardSNSRepo mallCardSnsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
    private static readonly UserSNSInfoRepo userSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
    private static readonly ProjectConfigRepo projectConfigRepo = RepositoryContainer.Resolve<ProjectConfigRepo>();
    private static readonly MallCardSettingRepo mallCardSettingRepo = RepositoryContainer.Resolve<MallCardSettingRepo>();
    private static readonly MallCardSNSTaskRepo mallCardSnsTaskRepo = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
    private static readonly MemberCardConfigRepo memberCardConfigRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
    private static readonly MeiTuanMemberCardConfigRepo meiTuanMemberCardConfigRepo = RepositoryContainer.Resolve<MeiTuanMemberCardConfigRepo>();
    private static readonly MallCardDistributeRecordRepo mallCardDistributeRecordRepo = RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
    private static readonly MeiTuanMemberPointAuthHisRepo meiTuanMemberPointAuthHisRepo = RepositoryContainer.Resolve<MeiTuanMemberPointAuthHisRepo>();

    

    public static async Task<ResponseModel<MeiTuanMemberCardCreateModel>> OpenMemberCardAsync(MeiTuanMemberCardCreateRequest spec)
    {
        var response = new ResponseModel<MeiTuanMemberCardCreateModel>();
        if (string.IsNullOrWhiteSpace(spec.Source))
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        if (spec.Source != "MT" && spec.Source != "DP")
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        if (string.IsNullOrWhiteSpace(spec.Phone))
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        var dataSource = DataSource.MeiTuanByMT; // 区分美团和点评
        var snsType = SNSType.MeiTuanByMT; // 区分美团和点评
        if (spec.Source == "DP")
        {
            snsType = SNSType.MeiTuanByDP;
            dataSource = DataSource.MeiTuanByDP;
        }

        // 美团点评会员卡配置校验
        var memberCardConfig = await meiTuanMemberCardConfigRepo.GetByMallIdAsync(spec.MallId);
        if (memberCardConfig == null || !memberCardConfig.IsEnabled)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（未开启美团点评会员卡）";
            return response;
        }
        var mallId = memberCardConfig.MallID;
        
        // 商场信息校验
        var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
        if (mall == null)
        {
            response.Code = CodeEnum.MallNotExistOrNormal.GetValue();
            response.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
            return response;
        }
        
        // 集团信息校验
        var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallId));
        if (projectConfig == null)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（商场配置）";
            return response;
        }

        // 会员卡配置校验
        var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallId);
        if (mallCardSetting == null)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（会员卡配置）";
            return response;
        }
        
        var mobile = spec.Phone;
        var msgId = string.IsNullOrWhiteSpace(spec.UniqueId) ? Guid.NewGuid().ToString("N") : spec.UniqueId; // 美团的请求消息ID，方便分辨是否是重试，返回对应新会员还是旧会员
        
        // 1. 查询用户信息
        var user = await GetUserAsync(projectConfig.ID, mallId, mobile, spec.OpUserId, snsType);
        if (user == null || user.Status == Status.Deleted)
        {
           var resuser = await CreateUserAsync(spec, mallId, dataSource, projectConfig.ID);
            if (resuser.Code == UserCodeEnum.NotGlobalPhoneRegister.GetValue())
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = resuser.Message;
                return response;
            }
            if (resuser.Data == null)
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = UserCodeEnum.GetNotUserId.GetDesc();
                return response;
            }
            user = resuser.Data;
        }
       
        
        // 用户冻结则拒绝开卡
        if (user.Status == Status.Freezed)
        {
            response.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
            response.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
            return response;
        }
        TracingHelper.AddTraceLogsExtensions("User_ID", user.ID);

        TracingHelper.AddTraceLogsExtensions("User_NickName", user.NickName);
        
        var userContext = await ThirdPartContext.GetUserHelper(mallId);
        var mallCard = await userContext.GetMallCard(mallId, user.ID);
        
        TracingHelper.AddTraceLogsExtensions("MallCard_ID", mallCard?.ID ?? 0);

        // 查询用户是否绑定
        var userSnsInfo = await userSnsInfoRepo.GetAsync(spec.OpUserId, snsType, mallId);
        if (userSnsInfo == null)
        {
            userSnsInfo = new UserSNSInfo()
            {
                OauthID = spec.OpUserId,
                MallID = mallId,
                UserID = user.ID,
                UserID_Bac = user.ID,
                ProjectType = projectConfig.ID,
                SNSEnum = snsType,
                // APPID = spec.opPoiId
            };
            await userSnsInfoRepo.InsertAsync(userSnsInfo);
        }
        
        // 判断是否是美团的重试请求（重试请求中需要判断用户是否是新会员）
        var mallCardDistributeRecord = await mallCardDistributeRecordRepo.GetNormalAsync(user.ID, mallId, snsType);
        var isRetryRequest = mallCardDistributeRecord != null && mallCardDistributeRecord.MsgID == msgId;
        
        var defaultCardLevel = await GetMallCardLevelAsync(mallId, mallCard);
        TracingHelper.AddTraceLogsExtensions("defaultCardLevel_after", defaultCardLevel);
        // 查询MallCardSNS信息，判断是否已开卡，因为美团点评会员卡没有删卡相关操作，会存在猫酷有卡但美团有卡
        var mallCardSns = await mallCardSnsRepo.GetAsync(mallId, user.ID, snsType);
        if (mallCardSns != null)
        {
            // 已存在的会员，同步第三方应用
            await mallCardSnsTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask()
            {
                UserID = user.ID, 
                Act = 2, 
                MallID = mallId, 
                OpenID = spec.OpUserId,
                SNSType = snsType,
            });
            TracingHelper.AddTraceLogsExtensions("MallCardSNS_ID", mallCardSns.ID);
            // WARNING: 需要判断不存在会员卡信息，但存在MallCardSNS信息的情况
            response.Data = new MeiTuanMemberCardCreateModel
            {
                IsNewMember = isRetryRequest,
                MemberCard = mallCardSns.RefID,
                MemberLevel = defaultCardLevel.ToString(),
                ExpireDate = DateTimeOffset.UtcNow.AddYears(100).ToUnixTimeMilliseconds()
            };
            return response;
        }

        // 增加临时卡号生成功能
        if (mallCardDistributeRecord == null)
        {
            var mallCardDistributeRecordId = await mallCardDistributeRecordRepo.CreateIncIDAsync();
            var selfCardNo = mallCardDistributeRecordId.ToString().PadLeft(11, '0');
            mallCardDistributeRecord = new MallCardDistributeRecord
            {
                ID = mallCardDistributeRecordId,
                MsgID = msgId, 
                UserID = user.ID,
                MallID = mallId,
                RefID = $"MT{DateTime.Today:yyyyMM}{selfCardNo}",
                SNSType = snsType,
            };
            await mallCardDistributeRecordRepo.InsertAsync(mallCardDistributeRecord, writeConcern: WriteConcern.Acknowledged);
        }

        var userInfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
        TracingHelper.AddTraceLogsExtensions("UserInfo_Gender", userInfo?.Gender?.ToString() ?? "--");
        var userInfoDict = BuildUserInfoDictionary(spec, mallCard, userInfo);
        // 开通会员卡
        var mallCardRequest = new MallCardPostRequestV2
        {
            UserInfo = JsonConvert.SerializeObject(userInfoDict),
            MallCardPostCModel = new MallCardPostCModel
            {
                ID = mallCard?.ID ?? 0,
                UID = user.ID,
                MallID = mallId,
                Mobile = mobile,
                SNSType = snsType,
                OauthID = spec.OpUserId,
                DataSource = dataSource,
            }
        };
        var mallCardResponse = await MallCardService.PostMallCard(mallCardRequest);
        var hasMallCard = mallCardRequest.MallCardPostCModel.ID > 0 || mallCardResponse.Code == CodeEnum.UserIsMember.GetValue();
        if (hasMallCard)
        {
            // 已存在的会员，同步第三方应用
            await mallCardSnsTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask()
            {
                UserID = user.ID, 
                Act = 1, 
                MallID = mallId, 
                OpenID = spec.OpUserId,
                SNSType = snsType,
            });
        }
        var isOldMember = hasMallCard && !isRetryRequest;

        var allowSuccessCodes = new List<int>
        {
            CodeEnum.Success.GetValue(),
            CodeEnum.UserIsMember.GetValue(),
            CodeEnum.MallCardOpenProcessing.GetValue(),
        };
        if (allowSuccessCodes.Contains(mallCardResponse.Code))
        {
            await UserBusniess.UpdateNickNameAsync(user, spec.Name);
            response.Data = new MeiTuanMemberCardCreateModel
            {
                IsNewMember = !isOldMember,
                MemberCard = mallCardDistributeRecord.RefID,
                MemberLevel = defaultCardLevel.ToString(), // 没有会员卡则设置默认卡等级，后续更新 
                ExpireDate = DateTimeOffset.UtcNow.AddYears(100).ToUnixTimeMilliseconds()
            };
        }
        else
        {
            response.Code = mallCardResponse.Code;
            response.Message = mallCardResponse.Message;
        }
        return response;
    }

    /// <summary>
    /// 获取用户会员卡等级
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="mallCard"></param>
    /// <returns></returns>
    private static async Task<int> GetMallCardLevelAsync(long mallId, MallCard mallCard)
    {
        const int defaultLevel = 1;
        try
        {
            if (mallCard == null || !mallCard.CardTypeID.HasValue)
            {
                return defaultLevel;
            }
            var memberCardConfigs = await memberCardConfigRepo.GetList(mallId);
            if (memberCardConfigs == null)
            {
                return defaultLevel;
            }

            var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
            return currentMemberCardLevel != null ? currentMemberCardLevel.CardLevel.GetValue() : defaultLevel;
        }
        catch (Exception ex)
        {
            TracingHelper.AddTraceLogsExtensions("defaultCardLevel_ex", ex.Message);
            return defaultLevel;
        }
    }

    /// <summary>
    /// 组装用户信息字典（UserInfo）
    /// </summary>
    /// <param name="spec"></param>
    /// <param name="mallCard">会员信息</param>
    /// <param name="userInfo">用户信息</param>
    /// <returns></returns>
    private static Dictionary<string, string> BuildUserInfoDictionary(MeiTuanMemberCardCreateRequest spec, MallCard mallCard, UserInfo userInfo)
    {

        var data = new Dictionary<string, string>();
        var withoutIdNum = string.IsNullOrWhiteSpace(mallCard?.IDNum) && string.IsNullOrWhiteSpace(userInfo?.IDNum);
        if (withoutIdNum && !string.IsNullOrWhiteSpace(spec.IdentityNum))
        {
            data.Add("IDNum", spec.IdentityNum);
        }
        // if (!string.IsNullOrWhiteSpace(spec.Name))
        // {
        //     data.Add("UserName", spec.Name);
        // }
        var withoutGender = (mallCard?.Gender == null || mallCard.Gender == GenderType.Unknown) && (userInfo?.Gender == null || userInfo.Gender == GenderType.Unknown);
        if (withoutGender && !string.IsNullOrWhiteSpace(spec.Gender) && int.TryParse(spec.Gender, out var gender) && (gender == 1 || gender == 2))
        {
            data.Add("Gender", GetGender(spec.Gender).GetValue().ToString());
        }
        var withoutBirthday = mallCard?.Birthday == null && userInfo?.Birthday == null;
        if (withoutBirthday && !string.IsNullOrWhiteSpace(spec.Birthday))
        {
            data.Add("Birthday", spec.Birthday);
        }

        return data;
    }

    /// <summary>
    /// 性别参数转换
    /// </summary>
    /// <param name="gender"></param>
    /// <returns></returns>
    private static GenderType GetGender(string gender)
    {
        if (gender == "1")
        {
            return GenderType.Female;
        }

        if (gender == "2")
        {
            return GenderType.Male;
        }
        return GenderType.Unknown;
    }

    /// <summary>
    /// 注册用户
    /// </summary>
    /// <param name="spec"></param>
    /// <param name="mallId"></param>
    /// <param name="dataSource"></param>
    /// <param name="projectType"></param>
    /// <returns></returns>
    private static async Task<ResponseModel<User>> CreateUserAsync(MeiTuanMemberCardCreateRequest spec, long mallId, DataSource dataSource, long projectType)
    {
        var user = new User
        {
            MallID = mallId,
            Mobile = spec.Phone,
            DataSource = dataSource,
            BusinessSourceID = 0,
            BusinessSourceData = "",
            ProjectType = projectType,
            ID = await userRepo.CreateIncIDAsync()
        };
        var resuser= await UserBusniess.AddUser(user);
        //if (resuser.Code == 0 && !string.IsNullOrWhiteSpace(resuser.Message) && resuser.Message == "暂不支持使用该国家/地区手机号，您可使用其他号码重试。")
        //{
        //    return null;
        //}
        ResponseModel<User> res = new ResponseModel<User>();
        res.Code = resuser.Code;
        res.Message = resuser.Message;
        res.Data = user;
        return res;
    }

    /// <summary>
    /// 根据openId或mobile获取用户信息
    /// </summary>
    /// <param name="projectType"></param>
    /// <param name="mallId"></param>
    /// <param name="mobile"></param>
    /// <param name="openId"></param>
    /// <param name="snsType"></param>
    /// <returns></returns>
    private static async Task<User> GetUserAsync(long projectType, long mallId, string mobile, string openId, SNSType snsType)
    {
        // 1. 根据 美团平台用户ID（混淆）查询UserSNSInfo
        var userSnsInfo = await userSnsInfoRepo.GetAsync(x => x.MallID == mallId && x.OauthID == openId && x.SNSEnum == snsType && x.Status == Status.Normal,readPreference:ReadPreference.PrimaryPreferred);
        if (userSnsInfo?.UserID > 0)
        {
            return await userRepo.GetAsync(x => x.ID == userSnsInfo.UserID && x.ProjectType == projectType && x.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
        }

        if (string.IsNullOrWhiteSpace(mobile))
        {
            return null;
        }
        // 2. 根据手机号获取用户信息
        return await userRepo.GetAsync(x => x.Mobile == mobile && x.ProjectType == projectType && x.Status != Status.Deleted);
    }

    /// <summary>
    /// 获取美团点评会员卡配置
    /// </summary>
    /// <param name="mallId"></param>
    /// <returns></returns>
    public static async Task<ResponseModel<MeiTuanMemberCardConfig>> GetConfigAsync(MeiTuanMemberCardConfigRequest request)
    {
        var response = new ResponseModel<MeiTuanMemberCardConfig>();
        if (request == null)
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = CodeEnum.ParamsError.GetDesc();
            return response;
        }
        // 美团点评会员卡配置校验
        var memberCardConfig = await meiTuanMemberCardConfigRepo.GetByMallIdAsync(request.MallId);
        if (memberCardConfig == null || !memberCardConfig.IsEnabled)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（未开启美团点评会员卡）";
            return response;
        }
        response.Data = memberCardConfig;
        return response;
    }


    public static async Task<ResponseModel<MeiTuanMemberPointAuthModel>> PointAuthAsync(MeiTuanMemberPointAuthRequest spec)
    {
        var response = new ResponseModel<MeiTuanMemberPointAuthModel>();

        #region 基础数据校验

        if (string.IsNullOrWhiteSpace(spec.OpPoiId) || string.IsNullOrWhiteSpace(spec.Source) || string.IsNullOrWhiteSpace(spec.UniqueId))
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        if (spec.Source != "MT" && spec.Source != "DP")
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        var snsType = SNSType.MeiTuanByMT; // 区分美团和点评
        if (spec.Source == "DP")
        {
            snsType = SNSType.MeiTuanByDP;
        }

        // 美团点评会员卡配置校验
        var memberCardConfig = await meiTuanMemberCardConfigRepo.GetByMallIdAsync(spec.MallId);
        if (memberCardConfig == null || !memberCardConfig.IsEnabled || !memberCardConfig.IsEnablePointAuth)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（未开启美团点评会员卡）";
            return response;
        }
        var mallId = memberCardConfig.MallID;

        // 商场信息校验
        var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
        if (mall == null)
        {
            response.Code = CodeEnum.MallNotExistOrNormal.GetValue();
            response.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
            return response;
        }

        // 集团信息校验
        var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallId));
        if (projectConfig == null)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（商场配置）";
            return response;
        }

        // 会员卡配置校验
        var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallId);
        if (mallCardSetting == null)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（会员卡配置）";
            return response;
        }

        #endregion

        var authHis = await meiTuanMemberPointAuthHisRepo.GetAsync(mallId, spec.UniqueId);
        if (authHis != null)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "请勿重复授权";
            return response;
        }

        // 1. 查询用户信息
        var user = await GetUserAsync(projectConfig.ID, mallId, "", spec.OpUserId, snsType);
        if (user ==null)
        {
            // 用户不存在时，拒绝授权
            response.Code = CodeEnum.UserIsNull.GetValue();
            response.Message = CodeEnum.UserIsNull.GetDesc();
            return response;
        }

        //创建授权记录
        authHis = new MeiTuanMemberPointAuthHis
        {
            UniqueId = spec.UniqueId,
            OpUserId=spec.OpUserId,
            MemberCard=spec.MemberCard,
            UserID = user.ID,
            MallID = mallId,
            Source = spec.Source,
            SNSType= snsType,
            OpPoiId =spec.OpPoiId,
            PlanShopExternalCode=spec.PlanShopExternalCode
        };
        await meiTuanMemberPointAuthHisRepo.InsertAsync(authHis, writeConcern: WriteConcern.Acknowledged);

        var userContext = await ThirdPartContext.GetUserHelper(mallId);
        var mallCard = await userContext.GetMallCard(mallId, user.ID,isrealBonus:true);
        response.Data = new MeiTuanMemberPointAuthModel();
        if (mallCard != null)
        {
            response.Data.Points = mallCard.Bonus.ToString();

            try
            {
                var pointAuthHis = new MQMeiTuanMemberPointAuthHis()
                {
                    UniqueId = authHis.UniqueId,
                    OpUserId = authHis.OpUserId,
                    MemberCard = authHis.MemberCard,
                    UserID = authHis.UserID,
                    MallID = authHis.MallID,
                    Source = authHis.Source,
                    SNSType = authHis.SNSType,
                    OpPoiId = authHis.OpPoiId,
                    PlanShopExternalCode = authHis.PlanShopExternalCode,
                    CreateTime= authHis.CreateTime,
                    ID = authHis.ID
                };

                MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(pointAuthHis), "usertopic.meituan.pointauth." + pointAuthHis.MallID, "usertopic");
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("推送【美团点评会员卡无感积分授权事件】异常:" + ex.Message);
            }
        }

        return response;
    }

    /// <summary>
    /// 美团点评会员注销解绑（仅当前商场软删关系，幂等）
    /// </summary>
    public static async Task<ResponseModel> CancelMemberAsync(MeiTuanMemberCardCancelRequest spec)
    {
        var response = new ResponseModel();
        if (spec == null || spec.MallId <= 0 || string.IsNullOrWhiteSpace(spec.OpUserId) || string.IsNullOrWhiteSpace(spec.Source))
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        if (spec.Source != "MT" && spec.Source != "DP")
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        var snsType = spec.Source == "DP" ? SNSType.MeiTuanByDP : SNSType.MeiTuanByMT;
        if (!string.IsNullOrWhiteSpace(spec.UniqueId))
        {
            TracingHelper.AddTraceLogsExtensions("CancelMember_UniqueId", spec.UniqueId);
        }

        var observer = ThirdPartAgentOnlineContext.GetObserver(snsType);
        if (observer == null)
        {
            response.Code = CodeEnum.Success.GetValue();//这种情况无需重试，返回成功即可
            response.Message = "平台观察者未注册";
            return response;
        }

        return await observer.DeleteUserCard(new DeleteUserCardRequest
        {
            MallID = spec.MallId,
            AlipayUID = spec.OpUserId,
            AliCardID = spec.MemberCard
        });
    }
}