using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Protocol.Std;
using MongoDB.Repository;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.BonusTacticCenter
{
    public class BonusTacticContext
    {
        BonusTacticSuper super;

        private static MallCardUpDeQueueRepo mallCardUpDeQueueRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeQueueRepo>();
            }
        }

        private static BonusFailHistoryRepo bonusFailHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusFailHistoryRepo>();
            }
        }
        private static MallCardUpDeTaskRepo mallCardUpDeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
            }
        }

        private static PreUserBonusRepo preUserBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PreUserBonusRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        public BonusTacticContext(BonusTacticSuper bsuper = null)
        {
            super = bsuper;
        }

        //public async Task BonusTacticContext(long mallID, BonusAction action, bool isOnlyCkeck = false)
        //{
        //    super = await BonusTacticFactary.HandlerFactory(mallID, action, isOnlyCkeck);
        //}
        /// <summary>
        /// 执行积分策略
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="bonus">积分</param>
        /// <param name="cost">消费金额</param>
        /// <returns></returns>

        public async Task<BonusPostResponse> BonusTactic(long mallID, long shopID, long userID, BonusAction bac, string refid, double? bonus, double? cost, string tradeSerialNo, DateTime? bonusTime, string r = "", long creatorID = 0, string Creator = "", bool isOnlyCkeck = false, string shopCode = "", string deviceID = "", int channelID = 0, string channelName = ""
            , string remark1 = ""
            , string remark2 = ""
            , string remark3 = ""
            , string remark4 = ""
            , string other = ""
            , string appchannelID = ""
            , string appchannelName = ""
            , PayType payType = 0
            , int BusinessSourceID = 0,
            string BusinessSourceData = ""
            , double totalAmount = 0
            , double promotionAmount = 0
            , List<ConsumePromotion> consumePromotionList = null
            , List<ConsumePay> consumePayList = null
            , List<ConsumeSku> consumeSkuList = null
            , bool isBatch = false
            , bool isAsynchronous = false
            , bool isRollback = false
            ,string rollBackRefID=""
            ,List<string> consumePhotoList=null
            ,string tradeNo = ""
            , DateTime? bonusClearTime = null
            , DateTime? submitTime = null
            , string kfDesc = ""
            , Currency? currency = null
            , double currencyAmount = 0
            , decimal exchangeRate = 1
            , List<ExchangeRateItem> exchangeRateItems = null)

        {
            if (super != null)
            {
                try
                {
                    if (!bonusTime.HasValue)
                    {
                        bonusTime = DateTime.Now;
                    }
                    if (!submitTime.HasValue)
                    {
                        submitTime = DateTime.Now;
                    }
                    var res = await super.Handling(mallID, shopID, userID, bac, refid, r, bonus, cost, tradeSerialNo, bonusTime, creatorID, Creator, isOnlyCkeck, shopCode, deviceID, channelID, channelName, remark1, remark2, remark3, remark4, other, paytype: payType, BusinessSourceID: BusinessSourceID, BusinessSourceData: BusinessSourceData, totalAmount: totalAmount, promotionAmount: promotionAmount, consumePromotionList: consumePromotionList, consumePayList: consumePayList, consumeSkuList: consumeSkuList, isBatch: isBatch, isAsynchronous: isAsynchronous, rollBackRefID: rollBackRefID, consumePhotoList: consumePhotoList, tradeNo: tradeNo, bonusClearTime: bonusClearTime, submitTime: submitTime, kfDesc: kfDesc, currency:currency,currencyAmount:currencyAmount, exchangeRate: exchangeRate, exchangeRateItems:exchangeRateItems);
                    var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                    var userContext = await ThirdPartContext.GetUserHelper(mallID);
                    res.Data.IsThirdCRM = userContext.IsThirdCRM();
                    //接口返回成功或者返回11（风控中心待审核）或者12(异步积分处理中)
                    if (res.Code == CodeEnum.Success.GetValue()||res.Code==11 || res.Code == 12)
                    {
                        #region 触发升降级
                        //此处可以添加开启实时升级的开关
                        //触发升级动作,消费动作或加积分触发升级
                        if (res.Data.GetBonus > 0 || bac == BonusAction.Cost)
                        {
                            //消费在消费中触发升级
                            if (bac == BonusAction.Cost || bac == BonusAction.CostScan || bac == BonusAction.CostPhotograph)
                            {
                            }
                            else
                            {
                                //List<int> crmTypeList = new List<int>() { 2, 3,5 };
                                //第三方crm为异步加积分，加积分在异步服务中触发
                                //if (mallCardSetting != null && !mallCardSetting.IsThirdCRM && mallCardSetting.IsCardAutoUpgrade && !crmTypeList.Contains(mallCardSetting.CRMType))
                                if (mallCardSetting != null && !mallCardSetting.IsThirdCRM && mallCardSetting.IsCardAutoUpgrade && mallCardSetting.CRMType==1)
                                {
                                    await mallCardUpDeTaskRepo.InsertAsync(new Entity.Task.MallCardUpDeTask()
                                    {
                                        MallID = mallID,
                                        UserID = userID,
                                        UpDeTaskType = UpDeTaskType.Normal,
                                        OrderTime = DateTime.Now,
                                        CalculateTime = DateTime.Now
                                    });
                                }
                            }
                        }
                        #endregion

                        #region 触发通知第三方平台积分变更 - 存在问题
                        //await CRMSubject.MallCardNotify(new MallCardNotifyRequest() { Act = 2, UserID = userID, MallID = mallID, Bonus = res.Data.GetBonus, RefID = refid });
                        //第三方crm为异步加积分，加积分同步线上sns在异步服务中触发
                        //第三方crm减积分、消费积分与签到加积分在此触发
                        /* if (!mallCardSetting.IsThirdCRM
                             ||(mallCardSetting.IsThirdCRM&&res.Data.GetBonus<0)
                             ||(mallCardSetting.IsThirdCRM&&res.Data.GetBonus>0&&(bac == BonusAction.Cost || bac == BonusAction.CostScan || bac == BonusAction.CostPhotograph||bac==BonusAction.SignIn)))
                         {
                             await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = userID, MallID = mallID, Bonus = res.Data.GetBonus, RefID = refid });
                         }*/
                        #endregion

                        #region 触发通知第三方平台积分变更 - 修复版
                        //1. 如果是2.0本地、2.0私有化、3.0本地、3.0私有化则一定不推，全部交由相关积分通知事件的订阅(本地化走LocalCrm),其中也包含了风控待审核场景，因为只有2.0 和3.0才有风控待审核
                        if (mallCardSetting.CRMType != 3 && mallCardSetting.CRMType != 4 && mallCardSetting.CRMType != 5 && mallCardSetting.CRMType != 6)
                        {
                            //2. 其它情况，如果走了异步任务，则交由异步任务处理；如果没有走异步任务,并且积分值不等于0时，则直接添加
                            if (res.Data.IsEventBusTask==false && res.Data.GetBonus != 0)
                            {
                                await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = userID, MallID = mallID, Bonus = res.Data.GetBonus, RefID = refid });
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        #region 积分引导开卡流程
                        if (res.Code == CodeEnum.MallCardIsNull.GetValue() && ((bac == BonusAction.Cost && channelID == (int)ConsBonusOrigin.PaPay) || bac == BonusAction.Lottery) || bac == BonusAction.Question|| bac==BonusAction.Game)//未开卡
                        {
                            //判断是否过期
                            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID, t => new { t.IsBonusGuideOpencard });
                            if (mallconfig != null && mallconfig.IsBonusGuideOpencard)
                            {
                                //判重
                                System.Linq.Expressions.Expression<Func<Entity.Bonus.PreUserBonus, bool>> filterExp = null;
                                filterExp = GetUnicIndex(mallID, shopID, cost.HasValue ? cost.Value : 0, bonusTime.Value, tradeSerialNo);
                                var premodel = await preUserBonusRepo.GetAsync(filterExp);
                                if (premodel == null)
                                {
                                    Mall.Entity.Shop shop = new Mall.Entity.Shop();
                                    if (shopID > 0)
                                    {
                                        shop = await shopRepo.GetAsync(x => x.ID == shopID, t => new { t.ID, t.Name });
                                    }
                                    Entity.Bonus.PreUserBonus preuserbonus = new Entity.Bonus.PreUserBonus()
                                    {
                                        MallID = mallID,
                                        ShopID = shopID,
                                        ShopName = shop != null ? shop.Name : "",
                                        UID = userID,
                                        Bonus = bonus,
                                        BonusTime = bonusTime,
                                        RefID = refid,
                                        TradeSerialNo = tradeSerialNo,
                                        BonusAction = bac,
                                        BonusChannel = channelID,
                                        BonusChannelName = channelName,
                                        ActionName = bac.GetDesc(),
                                        Amount = cost,
                                        ProcessStatus = ProcessStatus.Normal,
                                        DeviceID = deviceID,
                                    };
                                    await preUserBonusRepo.InsertAsync(preuserbonus);

                                    if (bac == BonusAction.Cost)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("BonusId", preuserbonus.ID.ToString());
                                            parameters.Add("Amount", cost.HasValue ? cost.Value.ToString() : "");
                                            parameters.Add("TradeTime", bonusTime.HasValue ? bonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : "");
                                            parameters.Add("ShopName", shop != null ? shop.Name : "");

                                            TemplateMessage templateMessage = new TemplateMessage()
                                            {
                                                BusinessModuleId = "member",
                                                BusinessNodeId = "guidetomember_order",
                                                MallId = (int)mallID,
                                                Parameters = parameters,
                                                UserId = userID
                                            };
                                            //推送消息
                                            var aa = TemplateMessageService.Instance.Send(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("BonusId", preuserbonus.ID.ToString());
                                            parameters.Add("Amount", cost.HasValue ? cost.Value.ToString() : "");
                                            parameters.Add("TradeTime", bonusTime.HasValue ? bonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : "");
                                            parameters.Add("ShopName", shop != null ? shop.Name : "");

                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "member",
                                                Event = "guidetomember_order",
                                                MallId = mallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userID }
                                            };
                                           await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("BonusId", preuserbonus.ID.ToString());
                                            parameters.Add("Remark", bac.GetDesc());
                                            parameters.Add("BonusTime", bonusTime.HasValue ? bonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : "");
                                            parameters.Add("Bonus", bonus.HasValue ? bonus.Value.ToString() : "");
                                            parameters.Add("BonusType", bac.GetDesc());
                                            TemplateMessage templateMessage = new TemplateMessage()
                                            {
                                                BusinessModuleId = "member",
                                                BusinessNodeId = "guidetomember_bonus",
                                                MallId = (int)mallID,
                                                Parameters = parameters,
                                                UserId = userID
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
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("BonusId", preuserbonus.ID.ToString());
                                            //parameters.Add("Remark", bac.GetDesc());
                                            parameters.Add("changeRemark", bac.GetDesc());
                                            parameters.Add("BonusTime", bonusTime.HasValue ? bonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : "");
                                            parameters.Add("Bonus", bonus.HasValue ? bonus.Value.ToString() : "");
                                            parameters.Add("BonusType", bac.GetDesc());
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "member",
                                                Event = "guidetomember_bonus",
                                                MallId = mallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userID }
                                            };
                                           await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                }
                            }
                        }
                        #endregion

                        BonusFailHistory bonusFailHistory = new BonusFailHistory()
                        {
                            MallID = mallID,
                            UserID = userID,
                            BonusAction = bac,
                            RefID = refid,
                            ErrMsg = res.Message,
                            Cost = cost,
                            Bonus = bonus
                        };
                        await bonusFailHistoryRepo.InsertAsync(bonusFailHistory);
                    }
                    return res;
                }
                catch (Exception ex)
                {
                    return new BonusPostResponse() { Code = BonusCodeEnum.Fail.GetValue(), Message = ex.Message };
                }
            }
            return new BonusPostResponse() { Code = BonusCodeEnum.NoBobusTactic.GetValue(), Message = BonusCodeEnum.NoBobusTactic.GetDesc() };
        }

        private static System.Linq.Expressions.Expression<Func<Entity.Bonus.PreUserBonus, bool>> GetUnicIndex(long mallid, long shopid, double amount, DateTime tradetime, string tradeSerialNo)
        {
            System.Linq.Expressions.Expression<Func<Entity.Bonus.PreUserBonus, bool>> filterExp = null;
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                if (shopid != 0)
                {
                    filterExp = t => t.MallID == mallid && t.ShopID == shopid && t.TradeSerialNo == tradeSerialNo && t.Amount == amount && t.BonusTime == tradetime;
                }
            }
            else
            {
                filterExp = t => t.MallID == mallid && t.ShopID == shopid && t.Amount == amount && t.BonusTime == tradetime;
            }
            return filterExp;
        }

    }
}
