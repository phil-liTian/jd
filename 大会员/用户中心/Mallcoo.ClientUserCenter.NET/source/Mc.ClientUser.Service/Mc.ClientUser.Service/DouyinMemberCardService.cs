using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Raven.Rpc.Tracing.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;


namespace Mc.ClientUser.Service;

public static class DouyinMemberCardService
{
    private static readonly DouyinMemberCardConfigRepo douyinMemberCardConfigRepo =
        RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();

    private static readonly UserRepo userRepo = RepositoryContainer.Resolve<UserRepo>();
    private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
    private static readonly ProjectConfigRepo projectConfigRepo = RepositoryContainer.Resolve<ProjectConfigRepo>();

    private static readonly MallCardSettingRepo
        mallCardSettingRepo = RepositoryContainer.Resolve<MallCardSettingRepo>();

    private static readonly DouyinUserSNSInfoRepo douyinUserSnsInfoRepo =
        RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();

    private static readonly UserInfoRepo userInfoRepo = RepositoryContainer.Resolve<UserInfoRepo>();

    private static readonly MallCardSNSTaskRepo
        mallCardSnsTaskRepo = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();

    private static readonly UserSNSInfoRepo userSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();

    private static readonly MemberCardConfigRepo memberCardConfigRepo =
        RepositoryContainer.Resolve<MemberCardConfigRepo>();

    private static readonly MallCardSNSRepo mallCardSnsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();

    private static readonly UserBusinessPoolRepo userBusinessPoolRepo =
        RepositoryContainer.Resolve<UserBusinessPoolRepo>();


    public static async Task<ResponseModel<DouyinMemberCardCreateModel>> OpenMemberCardAsync(
        DouyinMemberCardCreateRequest spec)
    {
        var response = new ResponseModel<DouyinMemberCardCreateModel>();

        // 请求参数校验
        if (string.IsNullOrWhiteSpace(spec.OpenId) || string.IsNullOrWhiteSpace(spec.AccountId)
                                                   || string.IsNullOrWhiteSpace(spec.Mobile))
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        var snsType = SNSType.DouyinByLaike;
        var dataSource = DataSource.DouyinLaike;

        #region 商场、集团、卡配置校验

        // 获取mallId
        long mallId = await GetMallIdAsync(spec.PoiId, spec.DouYinId, spec.AccountId);
        if (mallId == 0)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（MallID未找到）";
            return response;
        }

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
            response.Message = "商场基础配置未完成（集团配置）";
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

        // 卡等级配置校验
        var membercardconfig =
            await memberCardConfigRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal);
        if (membercardconfig == null || membercardconfig.Count == 0)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = "商场基础配置未完成（会员卡等级配置）";
            return response;
        }

        #endregion


        #region 用户注册

        // 手机号
        var mobile = spec.Mobile;
        // 获取user信息
        var user = await GetUserAsync(projectConfig.ID, mallId, mobile, spec.OpenId, spec.AccountId);
        if (user == null)
        {
            // user不存在或已删除，注册用户
            var userRes = await CreateUserAsync(spec, mallId, dataSource, projectConfig.ID);
            if (userRes.Code == UserCodeEnum.GetNotUserId.GetValue())
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = userRes.Message;
                return response;
            }
            else if (userRes.Code == UserCodeEnum.NotGlobalPhoneRegister.GetValue())
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = userRes.Message;
                return response;
            }

            if (userRes.Data != null)
            {
                user = userRes.Data;
            }
            else
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "获取UserId失败";
                return response;
            }
        }

        // 用户冻结则拒绝开卡
        if (user.Status == Status.Freezed)
        {
            response.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
            response.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
            return response;
        }

        TracingHelper.AddTraceLogsExtensions("User_ID", user.ID);

        #endregion


        #region 用户绑定

        // 用户绑定状态，新增绑定
        // 实现同一会员池内，各商场使用不同的抖音来客品牌ID时，用户在某一商场积分变更，需通知其他在该会员池内的其他商场绑定的抖音卡信息（不同品牌ID）
        var douyinUserSnsInfo = await douyinUserSnsInfoRepo.GetAsync(
            x => x.OpenId == spec.OpenId && x.AccountId == spec.AccountId && x.Status == Status.Normal,
            readPreference: ReadPreference.PrimaryPreferred);
        if (douyinUserSnsInfo == null)
        {
            var queryFilter =
                Builders<DouyinUserSNSInfo>.Filter.Where(x => x.OpenId == spec.OpenId && x.AccountId == spec.AccountId);
            var querySort = Builders<DouyinUserSNSInfo>.Sort.Descending(x => x.ID);
            var oldDouYinUserSns = await douyinUserSnsInfoRepo.GetAsync(filter: queryFilter, sort: querySort,
                readPreference: ReadPreference.PrimaryPreferred);

            douyinUserSnsInfo = new DouyinUserSNSInfo()
            {
                OpenId = spec.OpenId,
                PoiId = spec.PoiId,
                MallID = mallId,
                UserID = user.ID,
                AccountId = spec.AccountId,
                ProjectConfigID = projectConfig.ID,
                // 插入数据时可能为Null. 后面需更新
                IsNewMember = oldDouYinUserSns?.IsNewMember,
                DouYinId = spec.DouYinId,
                GroupID = mall.GroupID
            };
            /**
             *  删除u在该商场的其他绑定记录
             *  目的: 在MP客服台查询三方绑定信息、卡积分等级变更、注销解绑 都依赖于mallID+uid定位抖音会员卡绑定关系,来获取与抖音交互时需要的accountID、openID;
             *  需要确保mallID+uid只能查到一条关系；规避同一个商场更换accountID后产生多条关系情况
             */
            await douyinUserSnsInfoRepo.UpdateManyAsync(
                t => t.UserID == user.ID && t.MallID == mallId && t.Status == Status.Normal,
                DouyinUserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now)
            );
            await douyinUserSnsInfoRepo.InsertAsync(douyinUserSnsInfo);
        }

        var userSnsInfo = await userSnsInfoRepo.GetAsync(x =>
            x.OauthID == spec.OpenId && x.MallID == mall.ID && x.SNSEnum == snsType && x.Status == Status.Normal);
        if (userSnsInfo == null)
        {
            userSnsInfo = new UserSNSInfo()
            {
                OauthID = spec.OpenId,
                MallID = mallId,
                UserID = user.ID,
                UserID_Bac = user.ID,
                ProjectType = projectConfig.ID,
                SNSEnum = snsType,
            };
            await userSnsInfoRepo.InsertAsync(userSnsInfo);
        }
        else
        {
            // 判断UID是否当前，不是先删再增加
            if (userSnsInfo.UserID != user.ID)
            {
                await userSnsInfoRepo.UpdateOneAsync(t => t.ID == userSnsInfo.ID,
                    UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));
                userSnsInfo = new UserSNSInfo()
                {
                    OauthID = spec.OpenId,
                    MallID = mallId,
                    UserID = user.ID,
                    UserID_Bac = user.ID,
                    ProjectType = projectConfig.ID,
                    SNSEnum = snsType,
                };
                await userSnsInfoRepo.InsertAsync(userSnsInfo);
            }
        }

        #endregion


        #region 开卡

        // 获取会员卡 GetMallCard 在会员池下某商场已开卡后，在该会员池其他商场会激活
        var userContext = await ThirdPartContext.GetUserHelper(mallId);
        // GetMallCard 后，= null 的情况就是在当前会员池的商场内没有开过
        var mallCard = await userContext.GetMallCard(mallId, user.ID, isrealBonus: true);
        TracingHelper.AddTraceLogsExtensions("MallCard_ID", mallCard?.ID ?? 0);
        if (mallCard != null)
        {
            await mallCardSnsTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask()
            {
                UserID = user.ID,
                Act = 1,
                MallID = mallId,
                OpenID = spec.OpenId,
                SNSType = snsType,
            });
            var isNewMember = await GetAndUpdateNewMember(spec.OpenId, spec.AccountId, false);
            response.Data = await GenerateResponseData(mallCard, isNewMember);
            return response;
        }

        var userInfo =
            await userInfoRepo.GetAsync(x => x.UID == user.ID, readPreference: ReadPreference.PrimaryPreferred);
        var userInfoDict = new Dictionary<string, string>();
        var mallCardRequest = new MallCardPostRequestV2
        {
            UserInfo = JsonConvert.SerializeObject(userInfoDict),
            MallCardPostCModel = new MallCardPostCModel
            {
                ID = 0,
                UID = user.ID,
                MallID = mallId,
                Mobile = mobile,
                SNSType = snsType,
                OauthID = spec.OpenId,
                DataSource = dataSource,
            }
        };
        var mallCardResponse = await MallCardService.PostMallCard(mallCardRequest);
        var hasMallCard = mallCardResponse.Code == CodeEnum.UserIsMember.GetValue();
        if (hasMallCard)
        {
            // 已存在的会员，调用三方推送会员信息
            await mallCardSnsTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask()
            {
                UserID = user.ID,
                Act = 1,
                MallID = mallId,
                OpenID = spec.OpenId,
                SNSType = snsType,
            });
            var isNewMember = await GetAndUpdateNewMember(spec.OpenId, spec.AccountId, false);
            response.Data = await GenerateResponseData(mallCard, isNewMember);
            return response;
        }

        #endregion


        var isOldMember = hasMallCard;
        var allowSuccessCodes = new List<int>
        {
            CodeEnum.Success.GetValue(),
            CodeEnum.MallCardOpenProcessing.GetValue(),
        };
        // 如果是新开卡,给默认的返回
        if (allowSuccessCodes.Contains(mallCardResponse.Code))
        {
            // 发送事件
            ClientUser.MQ.Model.MQDouyinMallCard mqDouyinMallCard = new ClientUser.MQ.Model.MQDouyinMallCard()
            {
                OpenId = spec.OpenId,
                ProjectType = projectConfig.ID,
                Mobile = spec.Mobile,
                UserID = user.ID,
                MallID = mallId,
                CreateTime = DateTime.Now
            };
            DouyinMallCardPub.Pub(mqDouyinMallCard);
            await mallCardSnsTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask()
            {
                UserID = user.ID,
                Act = 1,
                MallID = mallId,
                OpenID = spec.OpenId,
                SNSType = snsType,
            });
            // 默认卡信息返回
            response.Data = new DouyinMemberCardCreateModel
            {
                NewMember = !hasMallCard,
                Points = 0,
                UserLevel = 1,
            };
            var isNewMember = await GetAndUpdateNewMember(spec.OpenId, spec.AccountId, true);
            response.Data.NewMember = isNewMember;
            return response;
        }
        else
        {
            response.Code = mallCardResponse.Code;
            response.Message = mallCardResponse.Message;
        }

        return response;
    }


    public static async Task<ResponseModel> UnBindAsync(DouyinLeaveMembershipRequest spec)
    {
        DateTime curTime = DateTime.Now;
        var snsType = SNSType.DouyinByLaike;
        var douyinSNS = await douyinUserSnsInfoRepo.GetAsync(t => t.OpenId == spec.OpenId
                                                                  && t.AccountId == spec.AccountId
                                                                  && t.Status == Status.Normal);
        if (douyinSNS == null)
        {
            return new ResponseModel();
        }

        // 解绑抖音关系表
        await douyinUserSnsInfoRepo.UpdateOneAsync(t => t.ID == douyinSNS.ID,
            DouyinUserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));

        // mallCardSns
        await mallCardSnsRepo.UpdateManyAsync(
            x => x.OpenID == spec.OpenId && x.MallID == douyinSNS.MallID && x.SNSType == snsType &&
                 x.Status == Status.Normal,
            MallCardSNSRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", DateTime.Now));

        // userSnsInfo
        var userSNSInfoList = await userSnsInfoRepo.GetListAsync(t => t.OauthID == spec.OpenId
                                                                      && t.MallID == douyinSNS.MallID
                                                                      && t.SNSEnum == snsType
                                                                      && t.Status == Status.Normal,
            includeFieldExp: t => new { t.ID, t.MallID, t.OauthID });
        if (userSNSInfoList != null && userSNSInfoList.Count > 0)
        {
            foreach (var userSNSInfoItem in userSNSInfoList)
            {
                await userSnsInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                    UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                        .Set(t => t.LogicID, userSNSInfoItem.ID)
                        .Set(t => t.UpdateTime, curTime));
            }
        }

        return new ResponseModel();
    }


    /// <summary>
    /// 获取是否新会员
    /// </summary>
    /// <param name="openId"></param>
    /// <param name="isNewMember"></param>
    /// <returns></returns>
    private static async Task<bool> GetAndUpdateNewMember(string openId, string accountId, bool isNewMember)
    {
        var info = await douyinUserSnsInfoRepo.GetAsync(
            x => x.OpenId == openId && x.AccountId == accountId && x.Status == Status.Normal,
            readPreference: ReadPreference.PrimaryPreferred);
        if (info.IsNewMember.HasValue)
        {
            return info.IsNewMember.Value;
        }

        info.IsNewMember = isNewMember;
        await douyinUserSnsInfoRepo.UpdateOneAsync(x => x.ID == info.ID, info);
        return isNewMember;
    }


    /// <summary>
    /// 注册用户
    /// </summary>
    /// <param name="spec"></param>
    /// <param name="mallId"></param>
    /// <param name="dataSource"></param>
    /// <param name="projectType"></param>
    /// <returns></returns>
    private static async Task<ResponseModel<User>> CreateUserAsync(DouyinMemberCardCreateRequest spec, long mallId,
        DataSource dataSource, long projectType)
    {
        ResponseModel<User> res = new ResponseModel<User>();
        // todo 这里模仿进行了修改
        var uid = await userRepo.CreateIncIDAsync();
        if (uid <= 0)
        {
            res.Code = UserCodeEnum.GetNotUserId.GetValue();
            res.Message = UserCodeEnum.GetNotUserId.GetDesc();
            res.Data = null;
            return res;
        }

        var user = new User
        {
            MallID = mallId,
            Mobile = spec.Mobile,
            DataSource = dataSource,
            BusinessSourceID = 0,
            BusinessSourceData = "",
            ProjectType = projectType,
            ID = uid
        };


        var resuser = await UserBusniess.AddUser(user);
        res.Code = resuser.Code;
        res.Message = resuser.Message;
        res.Data = user;
        return res;
    }


    /// <summary>
    /// 组合返回信息
    /// </summary>
    /// <returns></returns>
    private static async Task<DouyinMemberCardCreateModel> GenerateResponseData(MallCard mallCard, bool newMember)
    {
        var data = new DouyinMemberCardCreateModel
        {
            NewMember = newMember,
            Points = (int)mallCard.Bonus * 100,
            UserLevel = 1,
        };
        var memberCardConfigs = await memberCardConfigRepo.GetList(mallCard.MallID);
        if (memberCardConfigs == null)
        {
            return data;
        }

        var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
        var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
        data.UserLevel = mallCard.CardTypeID.HasValue && currentMemberCardLevel != null
            ? currentMemberCardLevel.CardLevel.GetValue()
            : 1;
        return data;
    }


    /// <summary>
    /// 根据openId或mobile获取用户信息
    /// </summary>
    /// <param name="projectType"></param>
    /// <param name="mallId"></param>
    /// <param name="mobile"></param>
    /// <param name="openId"></param>
    /// <returns></returns>
    private static async Task<User> GetUserAsync(long projectType, long mallId, string mobile, string openId,
        string accountId)
    {
        /*// 1. 根据抖音openId获取关联u信息。集团ID + openID
        var douyinUserSnsInfo = await douyinUserSnsInfoRepo.GetAsync(x => x.OpenId == openId && x.AccountId == accountId && x.Status == Status.Normal);

        if (douyinUserSnsInfo?.UserID > 0)
        {
            return await userRepo.GetAsync(x => x.ID == douyinUserSnsInfo.UserID && x.ProjectType == projectType && x.Status != Status.Deleted);
        }

        if (string.IsNullOrWhiteSpace(mobile))
        {
            return null;
        }
        // 2. 根据手机号获取用户信息
        return await userRepo.GetAsync(x => x.Mobile == mobile && x.ProjectType == projectType && x.Status != Status.Deleted);*/


        return await userRepo.GetAsync(
            t => t.ProjectType == projectType && t.Mobile == mobile &&
                 (t.Status == Mall.Enum.Status.Normal || t.Status == Status.Freezed),
            readPreference: ReadPreference.PrimaryPreferred);
    }


    // 获取MallId
    private static async Task<long> GetMallIdAsync(string poiId, string douyinId, string accountId)
    {
        // 如果poiId或主播id都为空，查默认商场
        if (string.IsNullOrWhiteSpace(poiId) && string.IsNullOrWhiteSpace(douyinId))
        {
            return await GetDefaultMallIdAsync(accountId);
        }

        long mallId = await douyinMemberCardConfigRepo.GetMallIdAsync(poiId, douyinId, accountId);
        if (mallId != 0)
        {
            return mallId;
        }

        // 没查到则查默认商场
        return await GetDefaultMallIdAsync(accountId);
    }

    private static async Task<long> GetDefaultMallIdAsync(string accountId)
    {
        var configList = await douyinMemberCardConfigRepo.GetByAccountIdAsync(accountId);
        if (configList == null || configList.Count == 0)
        {
            return 0;
        }

        return configList[0].DefaultMallId;
    }

    public static async Task<ResponseModel> DouYinAuthNotify(DouyinAuthRequest spec)
    {
        var response = new ResponseModel();
        /*if (!spec.AuthSuccess)
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "授权失败的信息暂不处理";
            return response;
        }*/
        if (spec.AuthInfo == null)
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "授权信息不能为空";
            return response;
        }

        var authInfo = spec.AuthInfo;

        if ((string.IsNullOrWhiteSpace(spec.NewAuthObjectId) && string.IsNullOrWhiteSpace(spec.NewAuthObjectType))
            || string.IsNullOrWhiteSpace(authInfo.AccountId) || authInfo.SolutionKeys == null ||
            authInfo.SolutionKeys.Count == 0)
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "请求参数异常";
            return response;
        }

        int configeType = 0;
        long? groupId = null;
        long mallId = 0;
        long userBusinessID = 0;
        List<SolutionKeyInfo> SolutionKeys = new List<SolutionKeyInfo>();
        if (spec.NewAuthObjectType.Equals("member_pool"))
        {
            configeType = 1;
            userBusinessID = long.Parse(spec.NewAuthObjectId);
            var userBusinessPool = await userBusinessPoolRepo.GetAsync(x => x.ID == userBusinessID);
            if (userBusinessPool != null)
            {
                groupId = userBusinessPool.GroupID;
            }
        }
        else if (spec.NewAuthObjectType.Equals("mall"))
        {
            configeType = 2;
            mallId = long.Parse(spec.NewAuthObjectId);
            var mall = await mallRepo.GetAsync(x => x.ID == mallId);
            if (mall != null)
            {
                groupId = mall.GroupID;
            }
        }

        if (groupId.HasValue == false || groupId <= 0)
        {
            response.Code = CodeEnum.ParamsError.GetValue();
            response.Message = "集团数据获取异常";
            return response;
        }

        authInfo.SolutionKeys.ForEach(x =>
        {
            SolutionKeys.Add(new SolutionKeyInfo()
            {
                SolutionKey = x,
                AuthTime = DateTime.Now,
            });
        });

        var douyinMemberConfig = await douyinMemberCardConfigRepo.GetForAuthNotify(configeType, mallId, userBusinessID);
        if (douyinMemberConfig == null)
        {
            //未找到时，则进行新增(新增前，需要判断accountId是否已经存在了，进行判重)
            string authErrorMessage = spec.Message;
            bool authSuccess = spec.AuthSuccess;
            var exsitByAccount = await douyinMemberCardConfigRepo.GetAsync(
                t => t.AccountId == authInfo.AccountId && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
            if (exsitByAccount != null)
            {
                authSuccess = false;
                authErrorMessage = "授权失败，该商户账号（account ID：" + authInfo.AccountId + "）已被其他项目授权使用";
            }

            douyinMemberConfig = new DouyinMemberCardConfig();
            douyinMemberConfig.GroupID = groupId.Value;
            douyinMemberConfig.UserBusinessID = userBusinessID;
            douyinMemberConfig.MallID = mallId;
            douyinMemberConfig.ConfigType = configeType;

            douyinMemberConfig.AuthSuccess = authSuccess;
            douyinMemberConfig.AuthMessage = authErrorMessage;
            if (spec.AuthSuccess)
            {
                //不需要抖音团单授权了
                // if (authInfo.SolutionKeys.Contains("16"))
                // {
                //     douyinMemberConfig.AccountId = authInfo.AccountId;
                // }
                douyinMemberConfig.AccountId = authInfo.AccountId;
                douyinMemberConfig.SolutionKeys = SolutionKeys;
            }
            else
            {
                douyinMemberConfig.SolutionKeys = new List<SolutionKeyInfo>();
                //如果只有抖音团单取消授权，不取消会员通的授权
                if (!authInfo.SolutionKeys.Contains("16"))
                {
                    douyinMemberConfig.AccountId = "";
                }
            }

            if (configeType == 2)
            {
                douyinMemberConfig.DefaultMallId = mallId;
            }

            douyinMemberCardConfigRepo.Insert(douyinMemberConfig);
        }
        else
        {
            //找到时，则进行更新
            douyinMemberConfig.AuthSuccess = spec.AuthSuccess;
            douyinMemberConfig.AuthMessage = spec.Message;
            if (spec.AuthSuccess)
            {
                //  去掉
                // if (authInfo.SolutionKeys.Contains("16"))
                // {
                //     douyinMemberConfig.AccountId = authInfo.AccountId;
                // }
                douyinMemberConfig.AccountId = authInfo.AccountId;
                douyinMemberConfig.SolutionKeys = SolutionKeys;
            }
            else
            {
                if (!authInfo.SolutionKeys.Contains("16"))
                {
                    douyinMemberConfig.SolutionKeys = new List<SolutionKeyInfo>();
                    douyinMemberConfig.AccountId = "";
                }
            }

            await douyinMemberCardConfigRepo.UpdateOneAsync(t => t.ID == douyinMemberConfig.ID, douyinMemberConfig);
        }


        return response;
    }


    public static async Task<ResponseModel<DouyinMemberCardConfig>> GetDouyinConfig(
        [FromBody] GetDouyinConfigRequest request)
    {
        ResponseModel<DouyinMemberCardConfig> response = new ResponseModel<DouyinMemberCardConfig>();

        DouyinMemberCardConfig config = null;
        if (string.IsNullOrEmpty(request.AccountID) == false)
        {
            config = await douyinMemberCardConfigRepo.GetAsync(t =>
                t.AccountId == request.AccountID && t.Status == Status.Normal);
        }

        response.Data = config;
        return response;
    }
}