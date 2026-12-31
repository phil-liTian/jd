using Mc.ClientUser.Business.ReturnConsumerCenter.Model;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.ReturnConsumerCenter.Tactics
{
    public class CRM2ReturnConsumeTac : ReturnConsumeSuper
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

        public override async Task<ReturnConsumeBonusDModel> Handling(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator, ReturnChannelType channel, bool isAliPay, bool isOnlyCheck = false,string remarks="", string returnSerialNo = "", List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList = null)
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

            //long shopID = 0;
            //if (consBonusHistory.ShopID.HasValue)
            //{
            //    var shop = await shopRepo.GetAsync(t => t.ID == consBonusHistory.ShopID.Value && t.Status == Mall.Enum.Status.Normal);
            //    if (shop != null && long.TryParse(shop.ShopCode, out shopID))
            //    {

            //    }
            //}

            if (!consBonusHistory.TradeTime.HasValue)
            {
                rcdmodel.DStatus = 0;
                rcdmodel.Message = "消费积分的TradeTime为空";
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = "消费积分的TradeTime为空";
                return rcdmodel;
            }

            long myUID;
            if (!long.TryParse(mallcard.RefID, out myUID))
            {
                myUID = 0;
            }

            var response = await Mc.CRM.Service.Client.APIClient.GetInstance.ReturnConsumeForOpenAsync(new Mc.CRM.Service.ContractModel.ReturnConsumeForOpenRequest
            {
                UID = myUID,
                SerialNumberWeak = new Mc.CRM.Service.ContractModel.SerialNumberWeak
                {
                    MallID = MallID,
                    ShopID = consBonusHistory.ShopID.HasValue? consBonusHistory.ShopID.Value:0,
                    TradeTime = consBonusHistory.TradeTime.Value,
                    Amount = consBonusHistory.Amount,
                    DeviceID = consBonusHistory.DeviceID,
                    TradeSerialNo = consBonusHistory.TradeSerialNo
                },

                Channel = (CRM.Enum.ReturnChannelType) channel,
                ReturnAmount = Amount,
                IsAmountDifference = isAmountDifference,
                BonusAmountDifference = bonusAmountDifference,
                CurrentReturnID = returnBonusHistoryID,
                ConsumeBonusHistoryID = 0,
                UpdatorID=updateID,
                Updator=updator,
                IsOnlyCheck=isOnlyCheck,
                Remarks=remarks,
                ReturnSerialNo=returnSerialNo,
                IsDifferenceReturn = isAliPay
            });

            ///成功或者重试成功
            if (response.Code == 1 && response.Data != null)
            {
                rcdmodel.BonusDifference = response.Data.BonusDifference;
                rcdmodel.CurrentReturnID = response.Data.CurrentReturnID;
                rcdmodel.RealBonus = response.Data.RealBonus;
                rcdmodel.ComsumeBonus = response.Data.ComsumeBonus;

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
                    double resRealBonus = -Math.Abs(response.Data.RealBonus);
                    double resComsumeBonus = -Math.Abs(response.Data.ComsumeBonus);

                    long cardTypeID = 0;
                    //获取返回的积分前会员等级
                    if (response.Data.CardTypeID>0)
                    {
                        var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.Code == response.Data.CardTypeID.ToString() && t.Status == Mall.Enum.Status.Normal);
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
            else if (response.Code == Mc.CRM.Code.ConsumeCodeEnum.BonusNeedDifference.GetValue() && response.Data != null)
            {
                rcdmodel.DStatus = ConsumeCodeEnum.BonusNeedDifference.GetValue();
                rcdmodel.Message = ConsumeCodeEnum.BonusNeedDifference.GetDesc();
                rcdmodel.BonusSyncState = (SyncState) response.Data.BonusSyncState;
                rcdmodel.BonusErrMsg = response.Data.BonusErrMsg;
                rcdmodel.BonusDifference = response.Data.BonusDifference;
                rcdmodel.CurrentReturnID = response.Data.CurrentReturnID;
            }
            else
            {
                rcdmodel.DStatus = response.Code;
                rcdmodel.Message = response.Message;
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = response.Data?.ErrMsg;
            }
            return rcdmodel;
        }
    }
}
