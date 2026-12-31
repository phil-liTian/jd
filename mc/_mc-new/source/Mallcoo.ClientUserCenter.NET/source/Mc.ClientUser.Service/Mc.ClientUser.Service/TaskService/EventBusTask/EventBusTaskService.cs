
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using Mc.ClientUser.Code;

namespace Mc.ClientUser.Service.TaskService.EventBusTask
{
    public class EventBusTaskService
    {

        #region 仓储
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 事件处理服务
        /// </summary>
        /// <returns></returns>
        public static async Task EventBusTaskJob()
        {
            var ebTask = await eventBusTaskRepo.FindOneAndUpdateAsync(t => (t.ProcessState == Enum.ProcessState.NotProcess || t.ProcessState == Enum.ProcessState.Processing) && t.RunTime <= DateTime.Now && t.RunNumber < 3, EventBusTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddMinutes(5))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.ProcessState, Enum.ProcessState.Processing), sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);

            if (ebTask == null)
            {
                return;
            }

            switch (ebTask.BusinessType)
            {
                case 1:
                    var consume = await consumeRepo.GetAsync(t => t.ID == ebTask.RefID);
                    if (consume == null)
                    {
                        return;
                    }

                    //积分操作
                    if (consume.IsComplate == true && consume.Amount > 0 && consume.TradeTime.HasValue && consume.UserID > 0 && (consume.ShopID > 0 || !string.IsNullOrEmpty(consume.ShopCode)))
                    {
                        ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
                        {
                            MallID = consume.MallID,
                            ShopID = consume.ShopID,
                            ShopCode = consume.ShopCode,
                            UserID = consume.UserID,
                            Amount = consume.Amount,
                            TradeID = consume.TradeID,
                            TradeNo = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            DeviceID = consume.DeviceID,
                            TradeTime = consume.TradeTime.Value,
                            Desc = consume.Desc,
                            Other = consume.Other,
                            ConsBonusOrigin = consume.ConsBonusOrigin,
                            AppChannelID = consume.AppChannelID,
                            AppChannelName = consume.AppChannelName
                        };
                        var consBonusRes = await Mc.ClientUser.Business.ConsumeBonusBusiness.GetConsumeBonus(consRequest);

                        ConsumeBusiness cbEntity = new ConsumeBusiness()
                        {
                            ConsumeID = consume.ID,
                            MallID = consume.MallID,
                            UserID = consume.UserID,
                            BusinessType = 1,
                        };

                        if (consBonusRes.Code == CodeEnum.Success.GetValue())
                        {
                            cbEntity.BusinessStatus = true;
                            //删除任务数据
                            await eventBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, PosTicketBonusRepo.Update
                                    .Set(nameof(PosTicketBonus.Bonus), consBonusRes.Data.Bonus)
                                    .Set(nameof(PosTicketBonus.Status), PosTicketBonusStatus.Approved)
                                    .Set(nameof(PosTicketBonus.IsOnlyMark), consBonusRes.Data.IsOnlyMark));
                            }
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, CsTicketBonusRepo.Update
                                   .Set(nameof(CsTicketBonus.Bonus), consBonusRes.Data.Bonus)
                                   .Set(nameof(CsTicketBonus.Status), PosTicketBonusStatus.Approved));
                            }
                        }
                        else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonus.GetValue())
                        {
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, PosTicketBonusRepo.Update
                                    .Set(nameof(PosTicketBonus.Desc), ConsumeCodeEnum.ConsumeHasBonus.GetDesc()));
                            }
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, CsTicketBonusRepo.Update
                                    .Set(nameof(CsTicketBonus.Desc), ConsumeCodeEnum.ConsumeHasBonus.GetDesc()));
                            }
                        }
                        else if (consBonusRes.Code == ConsumeCodeEnum.ConsumeHasBonusByOther.GetValue())
                        {
                            if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                            {
                                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, PosTicketBonusRepo.Update
                                    .Set(nameof(PosTicketBonus.Desc), ConsumeCodeEnum.ConsumeHasBonusByOther.GetDesc()));
                            }
                            else if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                            {
                                await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, CsTicketBonusRepo.Update
                                    .Set(nameof(CsTicketBonus.Desc), ConsumeCodeEnum.ConsumeHasBonusByOther.GetDesc()));
                            }
                        }
                        else
                        {
                            cbEntity.BusinessStatus = false;
                            cbEntity.ErrMessage = consBonusRes.Message;
                            //修改任务数据
                            if (ebTask.RunNumber >= 3)
                            {
                                await eventBusTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, EventBusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail).Set(t => t.ErrMessage, consBonusRes.Message).Set(t => t.UpdateTime, DateTime.Now));

                                await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, PosTicketBonusRepo.Update
                                       .Set("Status", PosTicketBonusStatus.Fail));
                                //if (consume.ConsBonusOrigin == ConsBonusOrigin.PhotoBonus)
                                //{
                                //    await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, PosTicketBonusRepo.Update
                                //        .Set(nameof(PosTicketBonus.Status), PosTicketBonusStatus.Fail));
                                //}
                                //else if (consume.ConsBonusOrigin == ConsBonusOrigin.CRMRecord)
                                //{
                                //    await csTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID.ToString() == consume.RefID, CsTicketBonusRepo.Update
                                //        .Set(nameof(CsTicketBonus.Status), PosTicketBonusStatus.Fail));
                                //}
                            }
                        }

                        var consBusiness = await consumeBusinessRepo.GetAsync(t => t.ConsumeID == consume.ID);
                        if (consBusiness == null)
                        {
                            await consumeBusinessRepo.InsertAsync(cbEntity);
                        }
                        else
                        {
                            await consumeBusinessRepo.FindOneAndUpdateAsync(t => t.ID == consBusiness.ID, ConsumeBusinessRepo.Update.Set(t => t.BusinessStatus, cbEntity.BusinessStatus).Set(t => t.ErrMessage, cbEntity.ErrMessage).Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
