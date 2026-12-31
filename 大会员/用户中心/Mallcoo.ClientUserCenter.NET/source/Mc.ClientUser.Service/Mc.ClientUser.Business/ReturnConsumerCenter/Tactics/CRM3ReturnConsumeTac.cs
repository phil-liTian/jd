using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenApiModel = Mc.CRM3OpenApi.Model.CRM3;

namespace Mc.ClientUser.Business.ReturnConsumerCenter.Tactics
{
    public class CRM3ReturnConsumeTac : ReturnConsumeSuper
    {

        #region 仓储

        private static MallCardRepo mallCardRepo
        {
            get { return RepositoryContainer.Resolve<MallCardRepo>(); }
        }

        private static ShopRepo shopRepo
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get { return RepositoryContainer.Resolve<BonusHistoryUserRepo>(); }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        #endregion

        public override async Task<ReturnConsumeBonusDModel> Handling(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator, ReturnChannelType channel, bool isAliPay, bool isOnlyCheck = false, string remarks = "", string returnSerialNo = "", List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList = null)
        {
            ReturnConsumeBonusDModel rcdmodel = new ReturnConsumeBonusDModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == MallID && t.UID == UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                rcdmodel.DStatus = 0;
                rcdmodel.Message = "用户会员卡不存在";
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = "用户会员卡不存在";
                return rcdmodel;
            }

            if (!consBonusHistory.TradeTime.HasValue)
            {
                rcdmodel.DStatus = 0;
                rcdmodel.Message = "消费积分的TradeTime为空";
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = "消费积分的TradeTime为空";
                return rcdmodel;
            }

            List<OpenApiModel.DTO.ConsumePayCModel> consumePayCModels = null;
            if (consumePayList?.Count > 0)
            {
                consumePayCModels = new List<OpenApiModel.DTO.ConsumePayCModel>();
                consumePayList.ForEach(t =>
                {
                    consumePayCModels.Add(new OpenApiModel.DTO.ConsumePayCModel()
                    {
                        PayType = t.PayType.GetValue(),
                        Amount = t.Amount,
                        PayNo = t.PayNo
                    });
                });
            }

            var request = new OpenApiModel.DTO.ReturnConsumeRequest {
                userRefId=mallcard.RefID,
                serialNumberWeak = new OpenApiModel.DTO.SerialNumberWeak
                {
                    projectId = MallID,
                    shopId = consBonusHistory.ShopID.HasValue ? consBonusHistory.ShopID.Value : 0,
                    tradeTime = consBonusHistory.TradeTime.Value,
                    amount = consBonusHistory.Amount,
                    deviceId = consBonusHistory.DeviceID,
                    tradeSerialNo = consBonusHistory.TradeSerialNo
                },

                channel = channel.GetValue(),
                returnAmount = Amount,
                isAmountDifference = isAmountDifference,
                bonusAmountDifference = bonusAmountDifference,
                currentReturnId = returnBonusHistoryID,
                consumeBonusHistoryId = 0,
                updatorId = updateID,
                updator = updator,
                IsOnlyCheck = isOnlyCheck,
                returnSerialNo = returnSerialNo,
                Remarks=remarks,
                IsDifferenceReturn = isAliPay,
                consumePay = consumePayCModels
            };
            var response = await CRM3OpenApiService.GetInstance.InvokeOpenAPIAsync<OpenApiModel.DTO.ReturnConsumeDTO>(request, CRM3OpenApiUrlConfig.CRM3_returnConsumeForOpen);
           
            ///成功或者重试成功
            if (response.Code == 1 && response.Data != null)
            {
                rcdmodel.BonusDifference = response.Data.bonusDifference;
                rcdmodel.CurrentReturnID = response.Data.currentReturnId;
                rcdmodel.RealBonus = response.Data.realBonus;
                rcdmodel.ComsumeBonus = response.Data.consumeBonus;

                //不为检查，直接执行退
                if (!isOnlyCheck)
                {
                    consBonusHistory.ReturnAmount = (double)((decimal)consBonusHistory.ReturnAmount + (decimal)Amount);
                    consBonusHistory.ReturnBonus = (double)((decimal)consBonusHistory.ReturnBonus + (decimal)rcdmodel.RealBonus);

                    consBonusHistory.RealAmount = (double)((decimal)consBonusHistory.Amount - (decimal)consBonusHistory.ReturnAmount);
                    consBonusHistory.RealBonus = consBonusHistory.RealBonus - rcdmodel.ComsumeBonus; //realbonus;
                                                                                                  //更改用户积分记录
                    var bonushistoryuser = await bonusHistoryUserRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.RefID == consBonusHistory.TradeID && t.BonusAction == BonusAction.Cost);
                    if (bonushistoryuser != null)
                    {
                        bonushistoryuser.RealBonus = (double)((decimal)bonushistoryuser.RealBonus - (decimal)rcdmodel.ComsumeBonus);
                        await bonusHistoryUserRepo.FindOneAndUpdateAsync(t => t.ID == bonushistoryuser.ID, BonusHistoryUserRepo.Update.Set("RealBonus", bonushistoryuser.RealBonus).Set("UpdateTime", DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }

                    //返回的积分不确定正负值，这里绝对值取负值
                    double resRealBonus = -Math.Abs(response.Data.realBonus);
                    double resComsumeBonus = -Math.Abs(response.Data.consumeBonus);

                    long cardTypeID = 0;
                    //获取返回的积分前会员等级
                    if (response.Data.cardTypeId>0)
                    {
                        var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.Code == response.Data.cardTypeId.ToString() && t.Status == Mall.Enum.Status.Normal);
                        if (memecc != null)
                        {
                            cardTypeID = memecc.ID;
                        }
                    }

                    #region 退货退积分变更记录
                    //会员积分历史
                    var model = new BonusHistoryUser();
                    model.MallID = MallID;

                    model.UserID = UID;
                    model.RefID = returnBonusHistoryID.ToString();
                    model.BonusAction = BonusAction.Cost_Return;
                    model.ActionName = BonusAction.Cost_Return.GetDesc();
                    model.Bonus = resRealBonus;
                    model.UsableBonus = mallcard.Bonus;
                    model.RealBonus = resRealBonus;
                    model.Desc = "";
                    model.Other = "";
                    model.MallCardID = mallcard.ID;
                    model.CardNo = mallcard.CardNo;
                    model.OpenCardNo = mallcard.RefID;
                    model.Mobile = mallcard.Mobile;
                    model.BonusTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.CalculateTime = model.UpdateTime;
                    model.CardTypeID = cardTypeID;
                    await bonusHistoryUserRepo.InsertAsync(model);
                    #endregion
                }
            }
            else if (response.Code ==2107 && response.Data != null)
            {
                rcdmodel.DStatus = ConsumeCodeEnum.BonusNeedDifference.GetValue();
                rcdmodel.Message = ConsumeCodeEnum.BonusNeedDifference.GetDesc();
                rcdmodel.BonusSyncState = (SyncState) response.Data.bonusSyncState;
                rcdmodel.BonusErrMsg = response.Data.bonusErrMsg;
                rcdmodel.BonusDifference = response.Data.bonusDifference;
                rcdmodel.CurrentReturnID = response.Data.currentReturnId;
            }
            else
            {
                rcdmodel.DStatus = response.Code;
                rcdmodel.Message = response.Message;
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = response.Data?.errMsg;
            }
            return rcdmodel;
        }
        
    }
}
