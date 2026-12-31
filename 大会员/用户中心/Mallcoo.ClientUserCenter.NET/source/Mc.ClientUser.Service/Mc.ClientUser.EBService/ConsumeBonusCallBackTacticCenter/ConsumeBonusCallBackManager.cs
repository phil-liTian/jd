using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using Mc.ClientUser.Util;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.ClientUser.EBService
{
    using ResponseModel = ClientUser.Service.ContractModel.ResponseModel;
    public class ConsumeBonusCallBackManager
    {
        #region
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
        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }
        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }
        private static ConsumeSkuRepo consumeSkuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeSkuRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }


        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            var res = new ResponseModel();

            try
            {
                var consume = await consumeRepo.GetAsync(t => t.ID == ebTask.RefID, readPreference: ReadPreference.PrimaryPreferred);
                if (consume == null)
                {
                    res.Code = -1;
                    res.Message = "未找到对应的consume数据";
                    return res;
                }

                if (consume.IsComplate != true
                    || consume.Amount < 0
                    || !consume.TradeTime.HasValue
                    || consume.UserID <= 0
                    || (consume.ShopID <= 0 && string.IsNullOrEmpty(consume.ShopCode)))
                {
                    res.Code = -1;
                    res.Message = "consume数据不是完整的可以积分的数据";
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(ebTask.MallID, consume.UserID, "消费积分", $"ConsumeBonusCallBackManager执行失败：consume数据不完整，ID={consume.ID}, IsComplate={consume.IsComplate}, Amount={consume.Amount}, UserID={consume.UserID}, ShopID={consume.ShopID}, ShopCode={consume.ShopCode}");
                    }catch{}
                    return res;
                }

                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == consume.MallID);

                //积分操作
                var consumePayList = await consumePayRepo.GetListAsync(t => t.ConsumeID == consume.ID);
                //将支付方式Paytype冗余到consumepay表中
                if (consume.PayType > 0)
                {
                    if (consumePayList == null)
                    {
                        consumePayList = new List<ConsumePay>();
                        var consumepay = new ConsumePay()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = consume.Amount,
                            PayNo = "",
                            PayType = consume.PayType,
                        };
                        consumePayList.Add(consumepay);
                    }
                    else if (consumePayList.Any(x => x.PayType.Equals(consume.PayType)) == false)
                    {
                        var consumepay = new ConsumePay()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = consume.Amount,
                            PayNo = "",
                            PayType = consume.PayType,
                        };
                        consumePayList.Add(consumepay);
                    }
                }
                var consumePromotionList = await consumePromotionRepo.GetListAsync(t => t.ConsumeID == consume.ID);
                var consumeSkuList = await consumeSkuRepo.GetListAsync(t => t.MallID == consume.MallID && t.ConsumeID == consume.ID && t.Status == Mall.Enum.Status.Normal);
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
                    SubmitTime = consume.SubmitTime,
                    Desc = consume.Desc,
                    Other = consume.Other,
                    ConsBonusOrigin = consume.ConsBonusOrigin,
                    AppChannelID = consume.AppChannelID,
                    AppChannelName = consume.AppChannelName,
                    BusinessSourceID = consume.BusinessSourceID,
                    BusinessSourceData = consume.BusinessSourceData,
                    OpreateUserID = consume.CreatorID,
                    OpreateUserName = consume.Creator,
                    PayType = consume.PayType,
                    TotalAmount = consume.TotalAmount,
                    PromotionAmount = consume.PromotionAmount,
                    ConsumePromotionList = (consumePromotionList != null && consumePromotionList.Count > 0 ? ModelConverter.ConvertObject<List<ConsumePromotion>, List<ClientUser.Service.ContractModel.ConsumePromotion>>(consumePromotionList) : null),
                    ConsumePayList = (consumePayList != null && consumePayList.Count > 0 ? ModelConverter.ConvertObject<List<ConsumePay>, List<ClientUser.Service.ContractModel.ConsumePay>>(consumePayList) : null),
                    ConsumeSkuList = (consumeSkuList != null && consumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<ConsumeSku>, List<ClientUser.Service.ContractModel.ConsumeSku>>(consumeSkuList) : null),
                    ConsumePhotoList = consume.ConsumePhotoList,

                    Currency = consume.Currency,
                    CurrencyAmount = consume.CurrencyAmount,
                    ExchangeRate = consume.ExchangeRate,
                    ExchangeRateItems = (consume.ExchangeRateItems != null && consume.ExchangeRateItems.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ClientUser.Service.ContractModel.ExchangeRateItem>>(consume.ExchangeRateItems) : null),
                    Multiplier = consume.Multiplier,
                    NotBonus = consume.NotBonus,
                };

                var consBonusRes = await Mc.ClientUser.Business.ConsumeBonusBusiness.GetConsumeBonus(consRequest);

                ConsumeBonusCallBackTacticContext context = new ConsumeBonusCallBackTacticContext(consume.MallID, consume.ConsBonusOrigin);
                var callbackres = await context.CallBackTactic(consBonusRes, consume, ebTask.RunNumber >= 4);

                ConsumeBusiness cbEntity = new ConsumeBusiness()
                {
                    ConsumeID = consume.ID,
                    MallID = consume.MallID,
                    UserID = consume.UserID,
                    BusinessType = 1,
                };

                cbEntity.CallBackStatus = callbackres.Code == 1;
                cbEntity.CallBackErrMessage = callbackres.Message;
                cbEntity.BusinessStatus = true;

                if (consBonusRes.Code != CodeEnum.Success.GetValue()
                    && consBonusRes.Code != ConsumeCodeEnum.ConsumeHasBonus.GetValue())
                {
                    cbEntity.BusinessStatus = false;
                    cbEntity.ErrMessage = consBonusRes.Message;

                    res.Code = consBonusRes.Code;
                    res.Message = consBonusRes.Message;
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(ebTask.MallID, consume.UserID, "消费积分", $"ConsumeBonusCallBackManager执行失败：GetConsumeBonus返回失败，Code={consBonusRes.Code}, Message={consBonusRes.Message}");
                    }catch{}
                }
                else
                {
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(ebTask.MallID, consume.UserID, "消费积分", $"ConsumeBonusCallBackManager执行成功：GetConsumeBonus返回成功，Code={consBonusRes.Code}, Bonus={consBonusRes.Data?.Bonus ?? 0}");
                    }catch{}
                }

                //fix:该方法一定会去调用BonusTacticContext.BonusTactic方法，而在那个方法中会添加MallCardSNSTask，如此这里继续添加则会重复添加一条
                /*if (consBonusRes.Code == CodeEnum.Success.GetValue())
                {
                    #region 触发通知第三方平台积分变更
                    //2.0-saas、2.0私有化、3.0-saas、3.0私有化 不会推，交由积分相关的推送事件来完成
                    if (mallcardsetting!=null && mallcardsetting.CRMType != 3 && mallcardsetting.CRMType != 4 && mallcardsetting.CRMType != 5 && mallcardsetting.CRMType != 6)
                    {
                        if (consBonusRes.Data!=null && consBonusRes.Data.Bonus != 0)
                        {
                            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = consume.UserID, MallID = consume.MallID, Bonus = consBonusRes.Data.Bonus, RefID = consume.TradeID });
                        }
                    }
                    #endregion
                }*/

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
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(ebTask.MallID, 0, "消费积分", $"ConsumeBonusCallBackManager执行异常：Exception={ex.Message}");
                }catch{}
            }

            return res;
        }
    }
}