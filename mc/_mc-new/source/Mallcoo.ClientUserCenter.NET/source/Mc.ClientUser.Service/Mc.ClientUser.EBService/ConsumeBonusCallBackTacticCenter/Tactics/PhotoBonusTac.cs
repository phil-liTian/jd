using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using Mc.ClientUser.Code;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using MongoDB.Bson;
using Mc.MessageCenter.Protocol.Std;
using Mc.MessageCenter.Client.Std;

namespace Mc.ClientUser.EBService.Tactics
{
    public class PhotoBonusTac : ConsumeBonusCallBackTacticSuper
    {
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        public override async Task<ResponseModel> Handling(GetConsumeBonusResponse consBonusRes, Mc.ClientUser.Entity.Consumes.Consume consume, bool isover)
        {
            ResponseModel res = new ResponseModel();
            long refid = 0;
            if (!long.TryParse(consume.RefID, out refid))
            {
                res.Code = -1;
                res.Message = "RefID转化失败";
                return res;
            }
            //R2024060525262: 向CRM或3RD接口调用返回态为失败时，除超时外，不再继续执行重试机制
            if (consBonusRes.Code != CodeEnum.Success.GetValue() && consBonusRes.Code != CodeEnum.TimeOut.GetValue())
            {
                isover = true;
            }
            if (consBonusRes.Code == CodeEnum.Success.GetValue())
            {
                if (consBonusRes.Data == null || (consBonusRes.Data.BusinessCode != 11 && consBonusRes.Data.BusinessCode != 12))
                {
                    var entity = await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                        .Set(nameof(PosTicketBonus.Bonus), consBonusRes.Data.Bonus)
                        .Set(nameof(PosTicketBonus.Status), PosTicketBonusStatus.Approved)
                        .Set(nameof(PosTicketBonus.IsOnlyMark), consBonusRes.Data.IsOnlyMark)
                        .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                        .Set(nameof(PosTicketBonus.VerifyMsg), "")
                        .Set(nameof(PosTicketBonus.UpdateTime),DateTime.Now));
                    if (entity != null)
                    {
                        try
                        {
                            #region 消息中心推送1.0
                            try
                            {
                                //推送拍照积分审核通过消息
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("curScore", consBonusRes.Data.CurBonus.ToString());
                                parameters.Add("auditTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                parameters.Add("applyTime", entity.CreateTime.ToLocalTime().ToString("yyyy年MM月dd日 HH:mm:ss"));
                                parameters.Add("ShopName", entity.ShopName);
                                parameters.Add("changeScore", entity.Bonus.ToString());
                                TemplateMessage templateMessage = new TemplateMessage()
                                {
                                    BusinessModuleId = "point",
                                    BusinessNodeId = "pointchecksuccess",
                                    MallId = (int)consume.MallID,
                                    Parameters = parameters,
                                    UserId = consume.UserID
                                };
                                //推送消息
                                TemplateMessageService.Instance.SendAsync(templateMessage);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                            #region 消息中心推送2.0
                            //推送拍照积分审核通过消息
                            try
                            {
                                Dictionary<string, string> parameters = new Dictionary<string, string>();
                                parameters.Add("curScore", consBonusRes.Data.CurBonus.ToString());
                                parameters.Add("auditTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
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
                                await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                            }
                            catch (Exception ex)
                            {

                            }
                            #endregion
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonus.GetValue())
            {
                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                    //.Set(nameof(PosTicketBonus.VerifyMsg), ConsumeCodeEnum.ConsumeHasBonus.GetDesc())
                    .Set("Status", PosTicketBonusStatus.Approved)
                    .Set(nameof(PosTicketBonus.Bonus), consBonusRes.Data.Bonus)
                    //.Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                    .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                    .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonusByOther.GetValue())
            {
                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                    .Set(nameof(PosTicketBonus.VerifyMsg), ConsumeCodeEnum.ConsumeHasBonusByOther.GetDesc())
                    //.Set("Status", PosTicketBonusStatus.Fail)
                    .Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                    .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                    .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            else if (consBonusRes.Code == CodeEnum.TimeOut.GetValue())
            {
                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                                   .Set(nameof(PosTicketBonus.VerifyMsg), CodeEnum.TimeOut.GetDesc())
                                   //.Set("Status", PosTicketBonusStatus.Fail)
                                   .Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                                   .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                                   .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            else if (consBonusRes.Code == BonusCodeEnum.AboveLimit.GetValue())
            {
                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                                      .Set("Status", PosTicketBonusStatus.Fail)
                                       .Set(nameof(PosTicketBonus.VerifyMsg), consBonusRes.Message)
                                      .Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                                      .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                                      .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            else
            {
                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                                   .Set(nameof(PosTicketBonus.VerifyMsg), consBonusRes.Message)
                                    .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                                   .Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                                   .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            if (isover && consBonusRes.Code != CodeEnum.Success.GetValue())
            {
                await posTicketBonusRepo.UpdateOneAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                                      .Set("Status", PosTicketBonusStatus.Fail)
                                       .Set(nameof(PosTicketBonus.VerifyMsg), consBonusRes.Message)
                                      .Set(nameof(PosTicketBonus.VerifyErrCode), consBonusRes.Code)
                                      .Set(nameof(PosTicketBonus.VerifyTime), DateTime.Now)
                                      .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));
            }
            return res;
        }

        public override async Task<ResponseModel> PreHandling(Entity.Consumes.Consume consume)
        {
            ResponseModel res = new ResponseModel();
            long refid = 0;
            if (!long.TryParse(consume.RefID, out refid))
            {
                res.Code = -1;
                res.Message = "RefID转化失败";
                return res;
            }
            await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == refid, PosTicketBonusRepo.Update
                              .Set(nameof(PosTicketBonus.VerifyMsg), "")
                              .Set(nameof(PosTicketBonus.Status), PosTicketBonusStatus.Approving)
                              .Set(nameof(PosTicketBonus.VerifyTime), BsonNull.Value)
                              .Set(nameof(PosTicketBonus.UpdateTime), DateTime.Now));


            return res;
        }
    }
}
