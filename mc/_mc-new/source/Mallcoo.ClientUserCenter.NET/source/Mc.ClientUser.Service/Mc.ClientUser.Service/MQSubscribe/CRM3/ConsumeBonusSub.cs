using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    public class ConsumeBonusSub
    {
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_ConsumeBonus>("crm3.consumebonus.usercenter", "crm3.event", "crm3.consumebonus", ConsumeBonus);
        }

        private static bool ConsumeBonus(MQ_SubCRM3_ConsumeBonus sub_consumeBonus)
        {
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_consumeBonus.projectId && t.IsBindUser == true && t.RefID == sub_consumeBonus.userRefId).Result;
            if (mallcard == null)
            {
                return true;
            }
            var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == sub_consumeBonus.projectId && t.Status == Mall.Enum.Status.Normal && t.Code == sub_consumeBonus.cardTypeId.ToString()).Result;
            var request = new ConsumeBonusDModel()
            {
                Amount = sub_consumeBonus.amount,
                AppChannelID = sub_consumeBonus.appChannelID,
                AppChannelName = sub_consumeBonus.appChannelName,
                BasicConsumeBonus = sub_consumeBonus.basicConsumeBonus,
                Bonus = sub_consumeBonus.updatedBonus,
                BusinessSourceData = sub_consumeBonus.businessSourceData,
                //BusinessSourceID =0,
                CardNo = "",
                CardTypeID = membercardconfig != null ? membercardconfig.ID : 0,
                ConsBonusOrigin = sub_consumeBonus.consBonusOrigin,
                ConsumePhotoList = sub_consumeBonus.consumePhotoList,
                CreateTime = DateTime.Now,
                CurrentBonus = sub_consumeBonus.currentBonus,
                Desc = sub_consumeBonus.remark,
                MallID = sub_consumeBonus.projectId,
                DeviceID = sub_consumeBonus.deviceId,
                Mobile = "",
                Other = "",
                CardRefID = sub_consumeBonus.userRefId,
                ShopID = sub_consumeBonus.shopId,
                TradeID = "",
                TradeNo = sub_consumeBonus.tradeNo,
                TradeSerialNo = sub_consumeBonus.tradeSerialNo,
                RefID = sub_consumeBonus.refId,
                TradeTime = sub_consumeBonus.tradeTime,
            };
            int businessSourceID = 0;
            if (int.TryParse(sub_consumeBonus.businessSourceId, out businessSourceID))
            {
                request.BusinessSourceID = businessSourceID;
            }

            if (sub_consumeBonus.bonusActivityRuleInfoList?.Count > 0)
            {
                List<MQ.Model.MBonusActivityRuleInfoMQModel> bonusActivityRuleInfoList = new List<MQ.Model.MBonusActivityRuleInfoMQModel>();
                sub_consumeBonus.bonusActivityRuleInfoList.ForEach(t =>
                {
                    bonusActivityRuleInfoList.Add(new MQ.Model.MBonusActivityRuleInfoMQModel()
                    {
                        Multiple = t.multiple,
                        Bonus = t.bonus,
                        MBonusActivityRuleID = t.mBonusActivityRuleId,
                        RuleName = t.ruleName,
                        EnjoyAlone = t.enjoyAlone,
                        ActivityClaerTimeType = t.activityClearTimeType,
                        BonusClearTime = t.bonusClearTime,
                        AdditionalGiveBonusMax = t.additionalGiveBonusMax,
                        BasicsBonus = t.basicsBonus,
                        AdditionalBonus = t.additionalBonus,
                        BonusType = t.bonusType
                    });
                });
                request.MBonusActivityRuleInfoList = bonusActivityRuleInfoList;
            }

            if (!string.IsNullOrEmpty(request.RefID))
            {
                var consume = consumeRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.RefID, includeFieldExp: o => new { o.ID, o.ShopID }, readPreference: ReadPreference.PrimaryPreferred).Result;
                if (consume != null)
                {
                    var consumePayList = consumePayRepo.GetListAsync(t => t.ConsumeID == consume.ID, readPreference: ReadPreference.PrimaryPreferred).Result;
                    if (consumePayList?.Count > 0)
                    {
                        request.ConsumePayList = ModelConverter.ConvertObject<List<Entity.Consumes.ConsumePay>, List<MQ.Model.ConsumePay>>(consumePayList);
                    }
                }
            }
            
            var dres = Mc.ClientUser.Business.MQSubscribe.ConsumeBonusSub.Sub(request).Result;

            #region 触发会员数据同步
            //同步会员数据
            var res = MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallcard.MallID,
                Mobile = mallcard.Mobile,
                UserID = mallcard.UID,
                ISRealBonus = true
            }).Result;
            #endregion

            return true;
        }
    }
}
