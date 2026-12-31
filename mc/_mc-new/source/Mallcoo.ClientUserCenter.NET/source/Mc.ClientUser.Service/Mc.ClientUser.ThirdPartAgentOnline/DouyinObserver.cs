using Mc.ClientUser.DouyinOP.Client.DataContracts;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline;


/// <summary>
/// 抖音会员卡
/// </summary>
public class DouyinObserver : Observer
{

    private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
    private static readonly MallCardSNSRepo mallCardSnsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
    private static readonly MemberCardConfigRepo memberCardConfigRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
    private static readonly UserSNSInfoRepo userSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
    private static readonly DouyinUserSNSInfoRepo douyinUserSNSInfoRepo = RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
    private static readonly UserRepo userRepo = RepositoryContainer.Resolve<UserRepo>();
    private static readonly UserBusinessPoolRepo userBusinessPoolRepo = RepositoryContainer.Resolve<UserBusinessPoolRepo>();
    private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();



    public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
    {
        var response = new ResponseModel();
        var snsType = SNSType.DouyinByLaike;

        if (request.Act == 1)
        {
            // 获取抖音 openId 
            var douyinUserSnsInfo = await douyinUserSNSInfoRepo.GetAsync(t => t.UserID == request.UserID && t.MallID == request.MallID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (douyinUserSnsInfo == null)
            {
                return response;
            }

            request.OpenID = douyinUserSnsInfo.OpenId;
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                return response;
            }

            var memberCardConfigs = await memberCardConfigRepo.GetList(request.MallID);
            if (memberCardConfigs == null)
            {
                return response;
            }

            var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
            // 获取当前商场默认卡等级
            var memberCardConfig = memberCardConfigs.FirstOrDefault(t => t.MallID == request.MallID && t.IsDefault && t.Status == Status.Normal);
            if (memberCardConfig == null)
            {
                return response;
            }


            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
                // 推送信息
                var updateMemberInfo = new DouyinMemberUpdateRequest.MemberInfoDto
                {
                OpenId = douyinUserSnsInfo.OpenId,
                PointsAccountCent = (long) mallCard.Bonus * 100,
                    UserLevel = mallCard.CardTypeID.HasValue && currentMemberCardLevel != null ? currentMemberCardLevel.CardLevel.GetValue() : 1,
                    UpdateTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };
                var updateRequest = new DouyinMemberUpdateRequest
                {
                AccountId = douyinUserSnsInfo.AccountId,
                Members = new List<DouyinMemberUpdateRequest.MemberInfoDto> {updateMemberInfo}
                };
            var updateResponse = await Mc.ClientUser.DouyinOP.Client.ApiClient.GetInstance.UpdateMemberAsync(updateRequest);
            if (updateResponse.Code == CodeEnum.Success.GetValue())
            {
                var mallCardSns = await CreateMallCardSnsAsync(request, snsType, douyinUserSnsInfo.OpenId);
                MallCardSnsNotifyEventAsync(request.MallID, snsType, mallCard, mallCardSns);
            }
            response.Code = updateResponse.Code;
            response.Message = updateResponse.Message;
            return response;

        }

        // 更新操作
        if (request.Act == 2)
        {
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                return response;
            }
            //正常更新
            return await CommonUpdate(request, mallCard);
        }
        // 删除操作
        if (request.Act == 3)
        {

            var queryFilter = Builders<MallCard>.Filter.Where(x => x.MallID == request.MallID && x.UID == request.UserID && x.IsBindUser == true);
            var querySort = Builders<MallCard>.Sort.Descending(x => x.ID);
            var mallCard = await mallCardRepo.GetAsync(filter: queryFilter, sort: querySort, readPreference: ReadPreference.PrimaryPreferred);

            //var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID  && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            //if (mallCard == null )
            //{
            //    mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Freezed && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            //}
            if (mallCard == null)
            {
                return response;
            }

            return await UnbindUpdate(request,snsType,mallCard.CardTypeID, mallCard.Bonus);
        }

        response.Message = "未知操作类型";
        return response;
    }

    private static async Task<List<DouyinUserSNSInfo>> GetPendingPushAccountList(long userID, long mallID)
    {

        var response = new List<DouyinUserSNSInfo>();
        // 获取当前用户ID的所有绑定信息
        var douyinUserSnsInfoList = await douyinUserSNSInfoRepo.GetListAsync(t => t.UserID == userID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        if (douyinUserSnsInfoList == null || douyinUserSnsInfoList.Count==0)
        {
            return response;
        }

        var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
        if (mall == null)
        {
            return response;
        }
        // 获取当前mall所属会员池下的所有mall信息
        var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mallID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
        if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
        {
            return response;
        }
        // 获取同会员池的下的抖音关系
        return douyinUserSnsInfoList.Where(item => userBusinessPool.IDList.Contains(item.MallID)).ToList();
    }

    /// <summary>
    /// 正常更新
    /// </summary>
    /// <param name="request"></param>
    /// <param name="mallCard"></param>
    /// <returns></returns>
    private static async Task<ResponseModel> CommonUpdate(MallCardNotifyRequest request, MallCard mallCard)
    {
        var response = new ResponseModel();

        // 获取应推送的Account列表
        var pushSNSList = await GetPendingPushAccountList(request.UserID, request.MallID);
        if (pushSNSList == null)
        {
            return response;
        }

        //获取卡等级
        int userLevel = 1;
        if (mallCard.CardTypeID.HasValue)
        {
            var memberCardConfigs = await memberCardConfigRepo.GetList(request.MallID);
            if (memberCardConfigs == null)
            {
                return response;
            }

            var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
            if (currentMemberCardLevel != null)
            {
                userLevel = currentMemberCardLevel.CardLevel.GetValue();
            }
        }

        foreach (var item in pushSNSList)
        {
            // 推送信息
            var updateMemberInfo = new DouyinMemberUpdateRequest.MemberInfoDto
            {
                OpenId = item.OpenId,
                PointsAccountCent = (long)mallCard.Bonus * 100,
                UserLevel = userLevel,
                UpdateTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            // 有实际积分，给UpdateCent字段，展示流水
            if (request.Bonus != 0)
            {
                updateMemberInfo.PointsUpdateCent = (long)request.Bonus * 100;
            }
            var updateRequest = new DouyinMemberUpdateRequest
            {
                AccountId = item.AccountId,
                Members = new List<DouyinMemberUpdateRequest.MemberInfoDto> { updateMemberInfo }
            };
            await Mc.ClientUser.DouyinOP.Client.ApiClient.GetInstance.UpdateMemberAsync(updateRequest);
        }

        return response;
    }

    /// <summary>
    /// 解绑更新
    /// </summary>
    /// <param name="request"></param>
    /// <param name="snsType"></param>
    /// <param name="cardTypeID"></param>
    /// <param name="Bonus"></param>
    /// <returns></returns>
    private static async Task<ResponseModel> UnbindUpdate(MallCardNotifyRequest request,SNSType snsType, long? cardTypeID,double Bonus)
    {
        var response = new ResponseModel();
        DateTime curTime = DateTime.Now;

        // 查询抖音绑定关系，循环通知解绑使用
        List<DouyinUserSNSInfo> douyinSNSList = await douyinUserSNSInfoRepo.GetListAsync(t => t.UserID == request.UserID && t.Status == Status.Normal);
        if(douyinSNSList == null || douyinSNSList.Count == 0)
        {
            return response;
        }
        //1、 解绑所有抖音关系
        await douyinUserSNSInfoRepo.UpdateManyAsync(t => t.UserID == request.UserID && t.Status == Status.Normal,
                                 DouyinUserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", curTime));

        // 2、删除绑定 user_sns_info
        var userSNSInfoList = await userSnsInfoRepo.GetListAsync(t => t.UserID == request.UserID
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

        // 3、删除绑定mall_card_sns
        await mallCardSnsRepo.UpdateOneAsync(x => x.UserID == request.UserID && x.SNSType == snsType && x.Status == Status.Normal,
                                     MallCardSNSRepo.Update.Set("Status", Status.Deleted).Set("UpdateTime", curTime));


        // 4、获取卡等级，这里的卡等级和最新积分使用操作注销的商场会员卡来传值，抖音侧不会处理，只会解绑会员关系
        int userLevel = 1;
        if (cardTypeID.HasValue)
        {
            var memberCardConfigs = await memberCardConfigRepo.GetList(request.MallID);
            if (memberCardConfigs == null)
            {
                return response;
            }

            var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == cardTypeID);
            if (currentMemberCardLevel != null)
            {
                userLevel = currentMemberCardLevel.CardLevel.GetValue();
            }
        }

        // 5、推送所有项目
        foreach (var item in douyinSNSList)
        {

            var updateMemberInfo = new DouyinMemberUpdateRequest.MemberInfoDto
            {
                OpenId = item.OpenId,
                PointsAccountCent = (long)Bonus * 100,
                UserLevel = userLevel,
                Unbind = true,
                UpdateTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            var updateRequest = new DouyinMemberUpdateRequest
            {
                AccountId = item.AccountId,
                Members = new List<DouyinMemberUpdateRequest.MemberInfoDto> { updateMemberInfo }
            };
            var updateResponse = await Mc.ClientUser.DouyinOP.Client.ApiClient.GetInstance.UpdateMemberAsync(updateRequest);

        }
        return response;
    }


    /// <summary>
    /// SNS 开卡事件推送
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="snsType"></param>
    /// <param name="mallCard"></param>
    /// <param name="mallCardSns"></param>
    private static void MallCardSnsNotifyEventAsync(long mallId, SNSType snsType, MallCard mallCard, MallCardSNS mallCardSns)
    {
        try
        {
            var request = new MQMallCardSNS()
            {
                ID = mallCardSns.ID,
                RefID = mallCardSns.RefID,
                MallID = mallId,
                UserID = mallCard.UID,
                CardNo = mallCard.CardNo,
                SNSType = snsType,
                CardTitle = mallCard.CardTitle,
                CardTypeID = mallCard.CardTypeID ?? 0,
                CreateTime = DateTime.Now,
            };

            MQClientTopic.Instance.mqClientTopic.Publish(JsonConvert.SerializeObject(request), $"usertopic.mallcardsns.{request.MallID}", "usertopic");
        }
        catch (Exception ex)
        {
        }
    }

    /// <summary>
    /// 创建会员卡信息：MallCardSNS
    /// </summary>
    /// <param name="request"></param>
    /// <param name="snsType"></param>
    /// <param name="refId"></param>
    /// <param name="openId"></param>
    /// <returns></returns>
    private static async Task<MallCardSNS> CreateMallCardSnsAsync(MallCardNotifyRequest request, SNSType snsType, string openId)
    {
        var mallCardSns = new MallCardSNS()
        {
            RefID = openId,
            MallID = request.MallID,
            UserID = request.UserID,
            OpenID = openId,
            SNSType = snsType,
        };
        await mallCardSnsRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Status.Normal && t.UserID == request.UserID && t.SNSType == snsType);
        await mallCardSnsRepo.InsertAsync(mallCardSns);
        return mallCardSns;
    }

    public override Task MemberBenefit(AliPayMemberBenefitRequest request)
    {
        throw new NotImplementedException();
    }

    public override Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
    {
        throw new NotImplementedException();
    }

    public override Task OpenCardin(OpenCardInNotifyRequest request)
    {
        throw new NotImplementedException();
    }

    public override Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
    {
        throw new NotImplementedException();
    }

    public override Task<ResponseModel> GetUserCard(GetUserCardRequest request)
    {
        throw new NotImplementedException();
    }
}
