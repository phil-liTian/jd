using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.MQ.Model.SubModel;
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

namespace Mc.ClientUser.Service.MQSubscribe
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
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_ConsumeBonus>("crm2.consumebonus.usercenter", "crm2", "crm2.consumebonus", ConsumeBonus);
        }

        private static bool ConsumeBonus(MQ_Sub_ConsumeBonus sub_consumeBonus)
        {
            var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_consumeBonus.MallID && t.IsBindUser == true && t.RefID == sub_consumeBonus.UserID.ToString()).Result;

            if (mallcard == null)
            {
                return true;
            }

            var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == sub_consumeBonus.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == sub_consumeBonus.CardTypeID.ToString()).Result;
            var request = new ConsumeBonusDModel()
            {
                Amount = sub_consumeBonus.Amount,
                AppChannelID = sub_consumeBonus.AppChannelID,
                AppChannelName = sub_consumeBonus.AppChannelName,
                BasicConsumeBonus = sub_consumeBonus.BasicConsumeBonus,
                Bonus = sub_consumeBonus.Bonus,
                BusinessSourceData = sub_consumeBonus.BusinessSourceData,
                BusinessSourceID = sub_consumeBonus.BusinessSourceID,
                CardNo = "",
                CardTypeID = membercardconfig != null ? membercardconfig.ID : 0,
                ConsBonusOrigin = sub_consumeBonus.ConsBonusOrigin,
                ConsumePhotoList = sub_consumeBonus.ConsumePhotoList,
                CreateTime = DateTime.Now,
                CurrentBonus = sub_consumeBonus.CurrentBonus,
                Desc = sub_consumeBonus.Desc,
                MallID = sub_consumeBonus.MallID,
                DeviceID = sub_consumeBonus.DeviceID,
                Mobile = "",
                Other = "",
                CardRefID = sub_consumeBonus.UserID.ToString(),
                ShopID = sub_consumeBonus.ShopID.Value,
                TradeID = "",
                TradeNo = sub_consumeBonus.TradeNo,
                TradeSerialNo = sub_consumeBonus.TradeSerialNo,
                RefID = sub_consumeBonus.RefID,
                TradeTime = sub_consumeBonus.TradeTime,
            };

            if (sub_consumeBonus.MBonusActivityRuleInfoList?.Count > 0)
            {
                request.MBonusActivityRuleInfoList = ModelConverter.ConvertObject<List<MQ.Model.SubModel.MBonusActivityRuleInfoQModel>, List<MQ.Model.MBonusActivityRuleInfoMQModel>>(sub_consumeBonus.MBonusActivityRuleInfoList);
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
