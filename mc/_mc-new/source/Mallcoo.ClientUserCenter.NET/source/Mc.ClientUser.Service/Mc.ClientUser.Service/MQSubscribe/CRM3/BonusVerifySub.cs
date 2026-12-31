using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 积分审核事件
    /// </summary>
    public class BonusVerifySub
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
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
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
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusVerify>("crm3.riskreview.usercenter", "crm3.event", "crm3.riskreview", CRMBonusVerify);
        }

        private static bool CRMBonusVerify(MQ_SubCRM3_BonusVerify sub_CRMBonusVerify)
        {
            if (sub_CRMBonusVerify == null
                || sub_CRMBonusVerify.projectId <= 0
                || string.IsNullOrEmpty(sub_CRMBonusVerify.refId))
            {
                return true;
            }

            Console.WriteLine("BonusVerify Msg: "+Newtonsoft.Json.JsonConvert.SerializeObject(sub_CRMBonusVerify));

            //异步处理状态，仅支持成功或者失败两种状态
            if (sub_CRMBonusVerify.auditStatus != BonusVerifyStatus.Closed
                && sub_CRMBonusVerify.auditStatus != BonusVerifyStatus.Verified
                && sub_CRMBonusVerify.auditStatus != BonusVerifyStatus.Normal)
            {
                return true;
            }

            var projectconfig = projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_CRMBonusVerify.projectId)).Result;
            if (projectconfig == null)
            {
                return true;
            }

            //商场信息
            var mall = mallRepo.GetAsync(t => t.ID == sub_CRMBonusVerify.projectId && t.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }

            //积分变更记录处理方式
            var bonusHistoryUser = bonusHistoryUserRepo.GetAsync(t => t.MallID == sub_CRMBonusVerify.projectId && t.RefID == sub_CRMBonusVerify.refId && (t.AuditStatus == BonusVerifyStatus.WaitVerify || t.BonusAsyncStatus != null)).Result;
            if (bonusHistoryUser == null)
            {
                return true;
            }

            //会员信息
            var mallCard = mallCardRepo.GetAsync(t => t.MallID == sub_CRMBonusVerify.projectId && t.UID == bonusHistoryUser.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
            if (mallCard == null)
            {
                return true;
            }

            DateTime curTime = DateTime.Now;
            var dataStatus = DataStatus.Normal;
            DateTime? invalidTime = null;
            if (sub_CRMBonusVerify.auditStatus == BonusVerifyStatus.Closed)
            {
                dataStatus = DataStatus.Invalid;
                invalidTime = curTime;
            }

            bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonusHistoryUser.ID,
                 BonusHistoryUserRepo.Update.Set(t => t.Bonus, sub_CRMBonusVerify.bonus)
                 .Set(t => t.RealBonus, sub_CRMBonusVerify.bonus)
                 .Set(t => t.AuditStatus, sub_CRMBonusVerify.auditStatus)
                 .Set(t => t.AuditorTime, sub_CRMBonusVerify.auditTime)
                 .Set(t => t.DataStatus, dataStatus)
                 .Set(t => t.BonusAsyncStatus, sub_CRMBonusVerify.asyncStatus)
                 .Set(t => t.InvalidTime, invalidTime)
                 .Set(t => t.UpdateTime, curTime)).Wait();

            ConsBonusHistory consBonusHistory = null;
            //消费积分处理
            if (bonusHistoryUser.BonusAction == BonusAction.Cost)
            {
                consBonusHistory = consBonusHistoryRepo.GetAsync(t => t.MallID == sub_CRMBonusVerify.projectId && t.TradeID == sub_CRMBonusVerify.refId && (t.AuditStatus == BonusVerifyStatus.WaitVerify || t.BonusAsyncStatus != null)).Result;
                if (consBonusHistory != null)
                {
                    consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == consBonusHistory.ID,
                                 ConsBonusHistoryRepo.Update.Set(t => t.Bonus, sub_CRMBonusVerify.bonus)
                                 .Set(t => t.RealBonus, sub_CRMBonusVerify.bonus)
                                 .Set(t => t.AuditStatus, sub_CRMBonusVerify.auditStatus)
                                 .Set(t => t.BonusAsyncStatus, sub_CRMBonusVerify.asyncStatus)
                                 .Set(t => t.AuditorTime, sub_CRMBonusVerify.auditTime)
                                 .Set(t => t.DataStatus, dataStatus)
                                 .Set(t => t.InvalidTime, invalidTime)
                                 .Set(t => t.UpdateTime, curTime)).Wait();

                    //消费积分记录相关消费信息
                    var consume = consumeRepo.GetAsync(t => t.MallID == consBonusHistory.MallID && t.TradeID == consBonusHistory.TradeID).Result;
                    if (consume != null)
                    {
                        //如果积分审核状态为关闭修改消费数据状态为作废
                        if (sub_CRMBonusVerify.auditStatus == BonusVerifyStatus.Closed)
                        {
                            consumeRepo.FindOneAndUpdateAsync(t => t.ID == consume.ID, ConsumeRepo.Update.Set(t => t.DataStatus, DataStatus.Invalid).Set(t => t.UpdateTime, curTime).Set(t => t.InvalidTime, curTime)).Wait();
                        }
                        long refid = 0;
                        //消费积分来源是客服台积分或者拍照积分
                        //&&RefID有值能转换
                        if ((consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord || consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            && !string.IsNullOrEmpty(consume.RefID)
                            && long.TryParse(consume.RefID, out refid))
                        {
                            //临时增加状态处理
                            PosTicketBonusStatus csTicketBonusStatus = PosTicketBonusStatus.Approved;
                            PosTicketBonusStatus posTicketBonusStatus = PosTicketBonusStatus.Approved;
                            var desc = "";
                            var bonus = sub_CRMBonusVerify.bonus;
                            if (sub_CRMBonusVerify.auditStatus == BonusVerifyStatus.Closed)
                            {
                                posTicketBonusStatus = PosTicketBonusStatus.Reject;
                                csTicketBonusStatus = PosTicketBonusStatus.Fail;
                                desc = sub_CRMBonusVerify.remark;
                                bonus = 0;
                            }
                           /* //异步积分处理失败
                            else if(sub_CRMBonusVerify.auditStatus == BonusVerifyStatus.Verified && sub_CRMBonusVerify.asyncStatus == BonusAsyncStatus.Fail)
                            {
                                posTicketBonusStatus = PosTicketBonusStatus.Reject;
                                csTicketBonusStatus = PosTicketBonusStatus.Fail;
                                desc = "异步积分处理失败"; //sub_CRMBonusVerify.remark;
                                bonus = 0;
                            }*/

                            //查询客服台积分表
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID && t.Status == PosTicketBonusStatus.Approving,
                                    CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.Bonus), bonus)
                                   .Set(nameof(CsTicketBonus.Status), csTicketBonusStatus)
                                   .Set(nameof(CsTicketBonus.VerifyTime), curTime)
                                   .Set(nameof(CsTicketBonus.VerifyMsg), desc)).Wait();
                            }
                            //查询拍照积分表
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                var entity = posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid && t.Status == PosTicketBonusStatus.Approving, PosTicketBonusRepo.Update
                                             .Set(nameof(PosTicketBonus.Bonus), bonus)
                                             .Set(nameof(PosTicketBonus.Status), posTicketBonusStatus)
                                             .Set(nameof(PosTicketBonus.IsOnlyMark), consBonusHistory.IsOnlyMark)
                                             .Set(nameof(PosTicketBonus.Reason), desc)
                                             .Set(nameof(PosTicketBonus.VerifyTime), curTime)
                                             .Set(nameof(PosTicketBonus.VerifyMsg), desc)).Result;
                                if (entity != null)
                                {
                                    if (posTicketBonusStatus == PosTicketBonusStatus.Approved)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", sub_CRMBonusVerify.currentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointchecksuccess",
                                                MallId = (int)consume.MallID,
                                                Parameters = parameters,
                                                UserId = consume.UserID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //推送拍照积分审核通过消息
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("curScore", sub_CRMBonusVerify.currentBonus.ToString());
                                            parameters.Add("auditTime", curTime.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            parameters.Add("ShopName", entity.ShopName);
                                            parameters.Add("changeScore", entity.Bonus.ToString());
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointchecksuccess",
                                                MallId = consume.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = consume.UserID }
                                            };
                                            Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                    else if (posTicketBonusStatus == PosTicketBonusStatus.Reject)
                                    {
                                        #region 消息中心推送1.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter.Protocol.Std.TemplateMessage templateMessage = new MessageCenter.Protocol.Std.TemplateMessage()
                                            {
                                                BusinessModuleId = "point",
                                                BusinessNodeId = "pointcheckfail",
                                                MallId = (int)entity.MallID,
                                                Parameters = parameters,
                                                UserId = entity.UID
                                            };
                                            //推送消息
                                            MessageCenter.Client.Std.TemplateMessageService.Instance.SendAsync(templateMessage);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                        #region 消息中心推送2.0
                                        try
                                        {
                                            //发消息
                                            //消息推送参数
                                            Dictionary<string, string> parameters = new Dictionary<string, string>();
                                            parameters.Add("auditFailReason", entity.Reason);
                                            parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                            MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                            {
                                                Module = "point",
                                                Event = "pointcheckfail",
                                                MallId = entity.MallID,
                                                Parameters = parameters,
                                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = entity.UID }
                                            };
                                            Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                        }
                                        catch (Exception ex)
                                        {

                                        }
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                }
            }

            try
            {
                #region 积分处理结果事件发布订阅
                //积分处理结果事件发布订阅
                ClientUser.MQ.Model.MQBonusHandleResult mqBonusHandleResult = new ClientUser.MQ.Model.MQBonusHandleResult()
                {
                    BonusHistoryUserID = bonusHistoryUser.ID,
                    MallID = mallCard.MallID,
                    UserID = mallCard.UID,
                    MallCardID = mallCard.ID,
                    CardNo = mallCard.CardNo,
                    Mobile = mallCard.Mobile,
                    BonusAction = bonusHistoryUser.BonusAction,
                    TradeID = bonusHistoryUser.RefID,
                    BonusVerifyStatus = sub_CRMBonusVerify.auditStatus,
                    BonusVerifyTime = sub_CRMBonusVerify.auditTime,
                    Bonus = sub_CRMBonusVerify.bonus,
                    DesiredBonus = bonusHistoryUser.DesiredBonus,
                    BonusTime = bonusHistoryUser.BonusTime,
                    Desc = sub_CRMBonusVerify.remark,
                    CreateTime = curTime
                };

                if (consBonusHistory != null)
                {
                    mqBonusHandleResult.ShopID = consBonusHistory.ShopID;
                    mqBonusHandleResult.ShopName = consBonusHistory.ShopName;
                    mqBonusHandleResult.ShopCode = consBonusHistory.ShopCode;
                    mqBonusHandleResult.Amount = consBonusHistory.Amount;
                    mqBonusHandleResult.TradeNo = consBonusHistory.TradeNo;
                    mqBonusHandleResult.TradeSerialNo = consBonusHistory.TradeSerialNo;
                    mqBonusHandleResult.TradeTime = consBonusHistory.TradeTime;
                }

                try
                {
                    BonusHandlerPub.Pub(mqBonusHandleResult);
                    //MQ.MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusHandleResult), "usertopic.bonushandleresult." + mall.ID, "usertopic");
                }
                catch (Exception)
                {
                }
                #endregion
            }
            catch (Exception ex)
            {
            }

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
            return true;
        }
    }
}
