using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MeiTuanOP.Client.DataContracts;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Core.Operations;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.ThirdPartAgentOnline;

/// <summary>
/// 美团2024-美团
/// </summary>
public class MeiTuanByMTObserver : Observer
{
    private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
    private static readonly MallConfigRepo mallConfigRepo = RepositoryContainer.Resolve<MallConfigRepo>();
    private static readonly MallCardSNSRepo mallCardSnsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
    private static readonly UserSNSInfoRepo userSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
    private static readonly MemberCardConfigRepo memberCardConfigRepo = RepositoryContainer.Resolve<MemberCardConfigRepo>();
    private static readonly MemberCardConfigSNSRepo memberCardConfigSnsRepo = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
    private static readonly MallCardDistributeRecordRepo mallCardDistributeRecordRepo = RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
    private static readonly ConsumeRepo consumeRepo = RepositoryContainer.Resolve<ConsumeRepo>();
    private static readonly ReturnBonusHistoryRepo returnBonusHistoryRepo = RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
    private static readonly ConsBonusHistoryRepo consBonusHistoryRepo = RepositoryContainer.Resolve<ConsBonusHistoryRepo>();

    /// <summary>
    /// 会员卡变更
    /// </summary>
    /// <param name="request"></param>
    public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
    {
        var response = new ResponseModel();

        var snsType = SNSType.MeiTuanByMT; // 美团平台美团会员卡

        var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
        if (mallCard == null)
        {
            return response;
        }

        var mallCardSns = await mallCardSnsRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.UserID == request.UserID && t.SNSType == snsType, readPreference: ReadPreference.PrimaryPreferred);
        if (mallCardSns == null)
        {
            request.Act = 1;
        }

        // 新增操作
        if (request.Act == 1)
        {
            if (mallCardSns != null)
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

            // 用户SNS
            var userSnsInfo = await userSnsInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.UID && t.Status == Status.Normal && t.SNSEnum == snsType, readPreference: ReadPreference.PrimaryPreferred);
            if (userSnsInfo == null)
            {
                return response;
            }

            
            // 获取自生成卡号（美团无第三方卡号）
            var mallCardDistributeRecord = await mallCardDistributeRecordRepo.GetAsync(userSnsInfo.UserID, request.MallID, snsType);
            if (mallCardDistributeRecord == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "未生成对应的美团临时会员卡信息";
                return response;
            }
            var refId = mallCardDistributeRecord.RefID;

            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
            // 美团点评会员卡更新（美团没有开卡）
            var updateRequest = new MeiTuanMemberUpdateRequest
            {
                MallId = request.MallID,
                MemberCard = refId,
                Level = mallCard.CardTypeID.HasValue && currentMemberCardLevel != null ? currentMemberCardLevel.CardLevel.GetValue() : 1,
                Points = mallCard.Bonus.ToString(),
                UpdateFieldSet = new List<string> { "level" }
            };
            var updateResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.UpdateMemberAsync(updateRequest);
            if (updateResponse.Code == CodeEnum.Success.GetValue())
            {
                mallCardSns = await CreateMallCardSnsAsync(request, snsType, refId, userSnsInfo.OauthID);
                MallCardSnsNotifyEventAsync(request.MallID, snsType, mallCard, mallCardSns);
            }
            response.Code = updateResponse.Code;
            response.Message = updateResponse.Message;
            return response;
        }

        // 删卡和更新操作必须要校验是否有MallCardSNS信息
        if (mallCardSns == null)
        {
            return response;
        }

        // 更新操作
        if (request.Act == 2)
        {
            // 用户SNS
            var userSnsInfo = await userSnsInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.UID && t.Status == Status.Normal && t.SNSEnum == snsType,
                readPreference: ReadPreference.PrimaryPreferred);
            if (userSnsInfo == null)
            {
                return response;
            }
            var memberCardConfigs = await memberCardConfigRepo.GetList(request.MallID);
            if (memberCardConfigs == null)
            {
                return response;
            }

            var memberCardLevels = memberCardConfigs.OrderBy(x => x.CardLevel).ToList();
            
            // 获取自生成卡号（美团无第三方卡号）
            var mallCardDistributeRecord = await mallCardDistributeRecordRepo.GetAsync(userSnsInfo.UserID, request.MallID, snsType);
            if (mallCardDistributeRecord == null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "未生成对应的美团临时会员卡信息";
                return response;
            }
            var refId = mallCardDistributeRecord.RefID;

            var currentMemberCardLevel = memberCardLevels.FirstOrDefault(x => x.ID == mallCard.CardTypeID);
            // 美团点评会员卡更新（美团没有开卡）
            var updateRequest = new MeiTuanMemberUpdateRequest
            {
                MallId = request.MallID,
                MemberCard = refId,
                Level = mallCard.CardTypeID.HasValue && currentMemberCardLevel != null ? currentMemberCardLevel.CardLevel.GetValue() : 1,
                Points = mallCard.Bonus.ToString(),
                UpdateFieldSet = new List<string> { "level" }
            };
            var updateResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.UpdateMemberAsync(updateRequest);
            response.Code = updateResponse.Code;
            response.Message = updateResponse.Message;

            await SyncBonusAndDetail(request, mallCard, snsType, refId);
            return response;
        }

        // 删除操作
        if (request.Act == 3)
        {
            // 美团暂无删卡操作
            return response;
        }

        response.Message = "未知操作类型";
        return response;
    }

    private static async Task SyncBonusAndDetail(MallCardNotifyRequest request, MallCard mallCard, SNSType snsType,string outCardNum)
    {
        //todo ,当request.Bonus>0时，认为是支付即积分，refId为消费积分表的tradeId，调用【更新积分事务】接口
        //todo, 当request.Bonus<0时, 认为是撤销核销或者退款，refId=returnBonusHistory.CurrentReturnID=bonusHistoryUser.RefID，调用【更新积分事务】接口
        //todo , 当request.Bonus!=0时，认为总积分发生了变化，调用【会员积分总数更新】接口
        if (string.IsNullOrEmpty(outCardNum))
        {
            return;
        }
        try
        {
            if (request.Bonus > 0)
            {
                string transactionId = "";

                var consume = consumeRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID, readPreference: ReadPreference.PrimaryPreferred).Result;
                if (consume != null && (consume.ConsBonusOrigin == Enum.ConsBonusOrigin.MeiTuanByMT))
                {
                    transactionId = consume.TradeNO;
                }
                if (string.IsNullOrEmpty(transactionId) == false)
                {
                    var updateResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.UpdateTransactionAsyncPoint(new MeiTuanBonusTransactionlRequest()
                    {
                        MallId = request.MallID,
                        OutCardNum = outCardNum,
                        TransactionType = 1,
                        Points = request.Bonus.ToString(),
                        TransactionId = transactionId
                    });
                }
            }
            else if (request.Bonus < 0)
            {
                string transactionId = "";
                long currentReturnID = 0;

                if (long.TryParse(request.RefID, out currentReturnID))
                {
                    var curReturnBonusHistory = await returnBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID
                    && t.CurrentReturnID == currentReturnID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

                    if (curReturnBonusHistory != null && string.IsNullOrEmpty(curReturnBonusHistory.ReturnSerialNo) == false && curReturnBonusHistory.ConsBonusHistoryID>0)
                    {
                        var consBonusHistory =await consBonusHistoryRepo.GetAsync(curReturnBonusHistory.ConsBonusHistoryID);
                        if (consBonusHistory != null && (consBonusHistory.ConsBonusOrigin == Enum.ConsBonusOrigin.MeiTuanByMT))
                        {
                            transactionId = curReturnBonusHistory.ReturnSerialNo;
                        }
                    }
                    if (string.IsNullOrEmpty(transactionId) == false)
                    {
                        var updateResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.UpdateTransactionAsyncPoint(new MeiTuanBonusTransactionlRequest()
                        {
                            MallId = request.MallID,
                            OutCardNum = outCardNum,
                            TransactionType = 2,
                            Points = Math.Abs(request.Bonus).ToString(),
                            TransactionId = transactionId
                        });
                    }
                }
            }

            if (request.Bonus != 0)
            {
                var updateTotalResponse = await Mc.ClientUser.MeiTuanOP.Client.ApiClient.GetInstance.UpdateTotalAsyncPoint(new MeiTuanBonusUpdateTotalRequest()
                {
                    MallId = request.MallID,
                    OutCardNum = outCardNum,
                    AllChannelPoints = mallCard.Bonus.ToString()
                }); ;
            }
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("推送美团点评会员卡无感积分变动异常:" + ex.Message);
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
    private static async Task<MallCardSNS> CreateMallCardSnsAsync(MallCardNotifyRequest request, SNSType snsType, string refId, string openId)
    {
        var mallCardSns = new MallCardSNS()
        {
            RefID = refId,
            MallID = request.MallID,
            UserID = request.UserID,
            OpenID = openId,
            SNSType = snsType,
        };
        await mallCardSnsRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Status.Normal && t.UserID == request.UserID && t.SNSType == snsType);
        await mallCardSnsRepo.InsertAsync(mallCardSns);
        return mallCardSns;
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
    /// 会员卡删卡（美团暂无）
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public override async Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
    {
        return await Task.FromResult(new ResponseModel());
    }

    public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
    {
        await Task.CompletedTask;
    }

    public override async Task OpenCardin(OpenCardInNotifyRequest request)
    {
        await Task.CompletedTask;
    }

    public override async Task<ResponseModel> GetUserCard(GetUserCardRequest request)
    {
        return await Task.FromResult(new ResponseModel());
    }

    public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
    {
        await Task.CompletedTask;
    }
}