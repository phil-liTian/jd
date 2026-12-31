using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Activity;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Upgrade;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class ConsumeController : BaseApiController
    {
        private static ConsumptionInfoRepo consumptionInfoRepo => RepositoryContainer.Resolve<ConsumptionInfoRepo>();
        private static UpgradeConfigRepo upgradeConfigRepo => RepositoryContainer.Resolve<UpgradeConfigRepo>();
        private static SpecialBonusRecordRepo specialBonusRecordRepo => RepositoryContainer.Resolve<SpecialBonusRecordRepo>();


        public async Task<MQNoResultResponse> MQUserConsume(MQConsumeModel request)
        {
            // 查询消费信息是否已被处理
            var isExist = await consumptionInfoRepo.ExistsAsync(e => e.MallID == request.MallID && e.UID == request.UserID && e.TradeSerialNo == request.TradeSerialNo);
            if (!isExist)
            {
                var consumeListRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    PageIndex = 1,
                    PageSize = 50,
                    ConsumeStartTime = DateTime.Now.Date,
                    ConsumeEndTime = DateTime.Now.Date.AddDays(1)
                });
                if (consumeListRes.Code == 1 && consumeListRes.Data != null && consumeListRes.Data.consumeHistoryList != null)
                {
                    // 总消费金额
                    var totalAmount = consumeListRes.Data.consumeHistoryList.Sum(e => e.Amount);
                    // 送券逻辑

                }
                // 记录消费信息
                await consumptionInfoRepo.InsertAsync(new Entity.ConsumptionInfo
                {
                    CreateTime = DateTime.Now,
                    MallID = request.MallID,
                    UID = request.UserID,
                    ShopCode = request.ShopCode,
                    TradeAmount = request.Amount,
                    TradeSerialNo = request.TradeSerialNo,
                    TradeTime = (request.TradeTime.HasValue ? request.TradeTime.Value : DateTime.Now),
                    PosID = request.DeviceID,
                });
            }
            return new MQNoResultResponse();
        }

        /// <summary>
        /// 会员卡升级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> ConsumeCardUpgrade(MQConsumeModel request)
        {
            var upgradeConfig = await upgradeConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (upgradeConfig != null)
            {
                var isSpecialUpgrade = false;
                // 会员信息
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (cardRes.Code != 1)
                {
                    return new MQNoResultResponse { };
                }
                var card = cardRes.Data;

                CommonPolicy commonPolicy = null;
                if (upgradeConfig.CommonPolicys != null)
                {
                    commonPolicy = upgradeConfig.CommonPolicys.Where(e => (e.OldCardType.ID == card.CardTypeID && e.Amount <= request.Amount) || (e.OldCardType.ID == -1 && e.Amount <= request.Amount))
                        .OrderByDescending(e => e.Amount).FirstOrDefault();
                }
                if (upgradeConfig.SpecialPolicys != null)
                {
                    var specialPolicy = upgradeConfig.SpecialPolicys.FirstOrDefault(e => e.OldCardType.ID == card.CardTypeID && e.Shops.Any(f => f.ShopID == request.ShopID));
                    if (specialPolicy != null)
                    {
                        isSpecialUpgrade = true;
                        commonPolicy = specialPolicy;
                    }
                }
                if (commonPolicy != null)
                {
                    bool canUpCard = true;
                    if(commonPolicy.BeginTime.HasValue&& commonPolicy.EndTime.HasValue)
                    {
                        canUpCard = false;
                        if (DateTime.Now >= commonPolicy.BeginTime.Value && DateTime.Now < commonPolicy.EndTime.Value)
                        {
                            canUpCard = true;
                        }
                    }
                    if (canUpCard)
                    {
                        var graderecordRemark = $"单笔满{commonPolicy.Amount}升级为{commonPolicy.NewCardType.Name}";
                        if (isSpecialUpgrade)
                        {
                            graderecordRemark = $"特殊商户消费升级为{commonPolicy.NewCardType.Name}";
                        }
                        // 升级会员卡
                        var updateRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new UpdateMallCardRequest
                        {
                            MallID = request.MallID,
                            UID = request.UserID,
                            Updator = "消费自动升级",
                            UpdateDic = new Dictionary<string, string> {
                            {"MemberCardConfigID",commonPolicy.NewCardType.ID.ToString() },
                            {"GraderecordRemark",graderecordRemark}
                        }
                        });
                        if (updateRes.Code != 1)
                        {
                            return new MQNoResultResponse
                            {
                                Code = 0,
                                Message = updateRes.Message
                            };
                        }

                    }
                }
            }
            return new MQNoResultResponse();
        }


        /// <summary>
        /// 特殊积分规则
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQNoResultResponse> ConsumeBonus(SubMQConsumeBonus request)
        {
            MQConsumeRequest<SubMQConsumeBonus> Brequest = new MQConsumeRequest<SubMQConsumeBonus>()
            {
                Data = request
            };
            return (await ConsumeMQ.ConsumeMQFactory("ConsumeBonus", request.MallType).Execute(Brequest)) as MQNoResultResponse;
        }
    }
}
