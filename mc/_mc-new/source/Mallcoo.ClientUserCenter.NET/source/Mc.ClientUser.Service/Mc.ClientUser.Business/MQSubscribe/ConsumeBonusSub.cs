using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MQSubscribe
{
    public class ConsumeBonusSub
    {
        #region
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
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        #endregion

        public static async Task<BaseModel> Sub(ConsumeBonusDModel request)
        {
            BaseModel baseModel = new BaseModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.IsBindUser == true && t.RefID == request.CardRefID.ToString() && t.Status==Mall.Enum.Status.Normal);

            if (mallcard == null)
            {
                return baseModel;
            }
            Shop shop = null;
            if (request.ShopID != 0)
            {
                shop = await shopRepo.GetAsync(t => t.MallID == request.MallID && t.ID == request.ShopID && t.Status == Mall.Enum.Status.Normal);
            }


            //var membercardconfig =await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.ID == request.CardTypeID);
            ///当获得积分大于或者小于0时触发积分推送
            if (request.Bonus != 0)
            {
                #region 消息中心推送1.0
                try
                {
                    //触发消费积分变更推送
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (request.CurrentBonus).ToString());
                    parameters.Add("changeScore", request.Bonus.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("money", request.Amount.ToString());
                    parameters.Add("shop", shop != null ? shop.Name : "");
                    parameters.Add("changeRemark", request.Desc);
                    parameters.Add("tradeTime", (request.TradeTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss")));
                    TemplateMessage templateMessage = new TemplateMessage()
                    {
                        BusinessModuleId = "point",
                        BusinessNodeId = "pointchange_consume",
                        MallId = (int)request.MallID,
                        Parameters = parameters,
                        UserId = mallcard.UID
                    };
                    //推送消息
                    TemplateMessageService.Instance.SendAsync(templateMessage);
                }
                catch (Exception ex)
                {

                }
                #endregion
                #region 消息中心推送2.0
                try
                {
                    //触发积分变更推送
                    //消息推送参数
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("curScore", (request.CurrentBonus).ToString());
                    parameters.Add("changeScore", request.Bonus.ToString());
                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                    parameters.Add("money", request.Amount.ToString());
                    //parameters.Add("shop", shop != null ? shop.Name : "");
                    parameters.Add("ShopName", shop != null ? shop.Name : "");
                    parameters.Add("changeRemark", request.Desc);
                    parameters.Add("tradeTime", (request.TradeTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss")));

                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                    {
                        Module = "point",
                        Event = "pointchange_consume",
                        MallId = request.MallID,
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = mallcard.UID }
                    };
                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                }
                catch (Exception ex)
                {
                }

                #endregion
            }

            if (request.Bonus != 0)
            {
                #region 触发通知第三方平台积分变更
                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mallcard.UID, MallID = request.MallID, Bonus = request.Bonus, RefID = request.RefID });
                #endregion
            }

            #region 积分变更事件埋点
            try
            {
                //积分变更事件埋点
                ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                {
                    EventID = string.Format("{0}{1}{2}", mallcard.MallID, Mc.ClientUser.Enum.BonusAction.Cost, request.RefID),
                    MallID = mallcard.MallID,
                    UserID = mallcard.UID,
                    CardNo = mallcard.CardNo,
                    GetBonus = request.Bonus,
                    AfterBonus = request.CurrentBonus,
                    BonusAction = Mc.ClientUser.Enum.BonusAction.Cost,
                    Desc = request.Desc,
                    RefID = request.RefID,
                    CreateTime = DateTime.Now,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData,
                    CardTypeID = request.CardTypeID,
                    MBonusActivityRuleInfoList = request.MBonusActivityRuleInfoList
                };
                BonusChangePub.Pub(mqBonusChange);
            }
            catch (Exception ex)
            {
            }
            #endregion

            #region 消费积分事件埋点
            //消费积分事件埋点
            ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
            {
                MallID = request.MallID,
                //MallName = mallname,
                ShopID = shop != null ? shop.ID : 0,
                ShopName = shop != null ? shop.Name : "",
                ShopCode = shop != null ? shop.ShopCode : "",
                UserID = mallcard.UID,
                //UserName = model.UserName,
                CardNo = mallcard.CardNo,
                Mobile = mallcard.Mobile,
                CommercialTypeID = shop != null ? shop.CommercialTypeID : 0,
                CommercialTypeName = shop != null ? shop.CommercialTypeName : "",
                Amount = request.Amount,
                TradeID = request.RefID,
                TradeNo = request.TradeNo,
                TradeSerialNo = request.TradeSerialNo,
                DeviceID = request.DeviceID,
                TradeTime = request.TradeTime,
                ConsBonusOrigin = request.ConsBonusOrigin,
                //PayType = sub_consumeBonusamount,
                AppChannelID = request.AppChannelID,
                AppChannelName = request.AppChannelName,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                BonusAction = Mc.ClientUser.Enum.BonusAction.Cost,
                Bonus = request.Bonus,
                BasicConsumeBonus = request.BasicConsumeBonus,
                CurrentBonus = request.CurrentBonus,
                Desc = request.Desc,
                //Other = sub_consumeBonus.oth,
                //CreatorID = sub_consumeBonus..CreatorID,
                //Creator = model.Creator,
                //UpdatorID = model.UpdatorID,
                //Updator = model.Updator,
                CreateTime = request.CreateTime,
                CardTypeID = request.CardTypeID,
                ConsumePhotoList = request.ConsumePhotoList,
                ConsumePayList=request.ConsumePayList,
                MBonusActivityRuleInfoList = request.MBonusActivityRuleInfoList
            };

            ConsumeBonusPub.Pub(mqconsume);
            #endregion

            return baseModel;
        }
    }
}
