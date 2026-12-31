using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    ///消费积分作废订阅
    /// </summary>
    public class BonusInvalidSub
    {
        #region 仓储
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }

        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusInvalid>("crm3.bonusdiscard.usercenter", "crm3.event", "crm3.userbonusdiscard", SendBonusInvalidMQ);
        }

        /// <summary>
        /// 消费积分作废订阅
        /// </summary>
        private static bool SendBonusInvalidMQ(MQ_SubCRM3_BonusInvalid sub_BonusInvalid)
        {
            if (sub_BonusInvalid == null
                || sub_BonusInvalid.projectId <= 0
                || string.IsNullOrEmpty(sub_BonusInvalid.refId))
            {
                return true;
            }

            //商场信息
            var mall = mallRepo.GetAsync(t => t.ID == sub_BonusInvalid.projectId && t.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = bonusHistoryUserRepo.GetAsync(t => t.MallID == sub_BonusInvalid.projectId && t.RefID == sub_BonusInvalid.refId && t.BonusAction == sub_BonusInvalid.bonusAction).Result;
            if (bonusHistoryUser == null)
            {
                return true;
            }

            //会员信息
            var mallCard = mallCardRepo.GetAsync(t => t.MallID == sub_BonusInvalid.projectId && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
            if (mallCard == null)
            {
                return true;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Invalid;
            DateTime invalidTime = curTime;
            var invalidDesc = sub_BonusInvalid.remark;

            bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.InvalidDesc, invalidDesc)
                 .Set(t => t.UpdateTime, curTime));

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = consBonusHistoryRepo.GetAsync(t => t.MallID == sub_BonusInvalid.projectId && t.TradeID == sub_BonusInvalid.refId).Result;
                if (consBonusHistory != null)
                {
                    consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.InvalidDesc, invalidDesc)
                                 .Set(t => t.UpdateTime, curTime));

                    //消费积分记录相关消费信息作废
                    var consume =  consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID).Result;
                    if (consume != null)
                    {
                        consumeRepo.FindOneAndUpdateAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID,
                            ConsumeRepo.Update.Set(t => t.DataStatus, dataStatus)
                            .Set(t => t.InvalidTime, invalidTime)
                            .Set(t => t.UpdateTime, curTime));
                    }

                    //退货退积分记录作废
                     returnBonusHistoryRepo.UpdateManyAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.Status == Status.Normal, ReturnBonusHistoryRepo.Update.Set(t => t.DataStatus, dataStatus)
                                  .Set(t => t.InvalidTime, invalidTime)
                                  .Set(t => t.UpdateTime, curTime));
                }
            }

            #region 积分作废事件发布订阅
            //积分作废事件发布订阅
            ClientUser.MQ.Model.MQBonusInvalid mqBonusInvalid = new ClientUser.MQ.Model.MQBonusInvalid()
            {
                MallID = mallCard.MallID,
                BonusAction = bonusHistoryUser.BonusAction,
                RefID = bonusHistoryUser.RefID,
                Bonus = bonusHistoryUser.Bonus,
                InvalidTime = invalidTime,
                InvalidDesc = invalidDesc
            };

            if (consBonusHistory != null)
            {
                mqBonusInvalid.ShopID = consBonusHistory.ShopID;
                mqBonusInvalid.ShopName = consBonusHistory.ShopName;
                mqBonusInvalid.ShopCode = consBonusHistory.ShopCode;
                mqBonusInvalid.Amount = consBonusHistory.Amount;
                mqBonusInvalid.TradeNo = consBonusHistory.TradeNo;
                mqBonusInvalid.TradeSerialNo = consBonusHistory.TradeSerialNo;
                mqBonusInvalid.TradeTime = consBonusHistory.TradeTime;
                mqBonusInvalid.TradeID = consBonusHistory.TradeID;
            }

            try
            {
                BonusInvalidPub.Pub(mqBonusInvalid);
            }
            catch (Exception)
            {
            }
            #endregion

            #region 触发会员数据同步
            //同步会员数据
            var res = MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallCard.MallID,
                Mobile = mallCard.Mobile,
                UserID = mallCard.UID,
                ISRealBonus = true
            }).Result;
            #endregion

            #region 触发通知第三方平台积分变更
            if (bonusHistoryUser.Bonus != 0)
            {
                try
                {
                    MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallCard.UID, MallID = mallCard.MallID, Bonus = - bonusHistoryUser.RealBonus, RefID = bonusHistoryUser.RefID }).Wait();
                }
                catch { }
            }
            #endregion

            return true;
        }
    }
}
