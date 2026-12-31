using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity.Consumes;
using MongoDB.Bson;

namespace Mc.ClientUser.EBService.Tactics
{
    public class CRMRecordTac : ConsumeBonusCallBackTacticSuper
    {
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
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
                    await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.Bonus), consBonusRes.Data.Bonus)
                                   .Set(nameof(CsTicketBonus.Status), PosTicketBonusStatus.Approved)
                                   .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now)
                                   .Set(nameof(CsTicketBonus.VerifyMsg), ""));
                }
            }
            else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonus.GetValue())
            {
                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                   //.Set(nameof(CsTicketBonus.VerifyMsg), ConsumeCodeEnum.ConsumeHasBonus.GetDesc())
                                   .Set("Status", PosTicketBonusStatus.Approved)
                                    .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now)
                                    .Set(nameof(CsTicketBonus.Bonus), consBonusRes.Data.Bonus));
                                   //.Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code));
            }
            else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonusByOther.GetValue())
            {
                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                    .Set(nameof(CsTicketBonus.VerifyMsg), ConsumeCodeEnum.ConsumeHasBonusByOther.GetDesc())
                                     //.Set("Status", PosTicketBonusStatus.Fail)
                                     .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now)
                                    .Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code));
            }
            else if (consBonusRes.Code == CodeEnum.TimeOut.GetValue())
            {
                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.VerifyMsg), CodeEnum.TimeOut.GetDesc())
                                    //.Set("Status", PosTicketBonusStatus.Fail)
                                    .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now)
                                   .Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code));
            }else if (consBonusRes.Code == BonusCodeEnum.AboveLimit.GetValue())
            {
                await csTicketBonusRepo.UpdateOneAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                      .Set("Status", PosTicketBonusStatus.Fail)
                                      .Set(nameof(CsTicketBonus.VerifyMsg), consBonusRes.Message)
                                      .Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code)
                                      .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now));
            }
            else
            {
                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid, CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.VerifyMsg), consBonusRes.Message)
                                   .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now)
                                   .Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code));
            }
            if (isover && consBonusRes.Code != CodeEnum.Success.GetValue())
            {
                await csTicketBonusRepo.UpdateOneAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                                      .Set("Status", PosTicketBonusStatus.Fail)
                                      .Set(nameof(CsTicketBonus.VerifyMsg), consBonusRes.Message)
                                      .Set(nameof(CsTicketBonus.VerifyErrCode), consBonusRes.Code)
                                      .Set(nameof(CsTicketBonus.VerifyTime), DateTime.Now));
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
            await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.CsTicketBonusIncNo == refid && t.MallID == consume.MallID, CsTicketBonusRepo.Update
                              .Set(nameof(CsTicketBonus.VerifyMsg), "")
                              .Set(nameof(CsTicketBonus.Status), PosTicketBonusStatus.Approving)
                              .Set(nameof(CsTicketBonus.VerifyTime), BsonNull.Value));


            return res;
        }
    }
}
