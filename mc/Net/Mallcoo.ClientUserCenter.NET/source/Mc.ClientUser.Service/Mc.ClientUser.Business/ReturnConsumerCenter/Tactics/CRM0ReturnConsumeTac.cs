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
    public class CRM0ReturnConsumeTac : ReturnConsumeSuper
    {

        #region 仓储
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
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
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
        public override async Task<ReturnConsumeBonusDModel> Handling(long MallID, long UID, double Amount, double bonusAmountDifference, bool isAmountDifference, ReturnBonusRule returnBonusRule, ConsBonusHistory consBonusHistory, long returnBonusHistoryID, long updateID, string updator, ReturnChannelType channel, bool isAliPay, bool isOnlyCheck = false, string remarks = "", string returnSerialNo="", List<Mc.ClientUser.Service.ContractModel.ConsumePay> consumePayList = null)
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

            long shopID = 0;
            string shopCode = consBonusHistory.ShopCode;
            if (consBonusHistory.ShopID.HasValue)
            {
                var shop = await shopRepo.GetAsync(t => t.ID == consBonusHistory.ShopID.Value && t.Status == Mall.Enum.Status.Normal);
                if (shop != null && long.TryParse(shop.ShopCode, out shopID))
                {

                }
                //商户Code有值取商户上的ShopCode
                if (shop != null && !string.IsNullOrWhiteSpace(shop.ShopCode))
                {
                    shopCode = shop.ShopCode;
                }
            }

            List<MVip.Contract.Param.ConsumePayCModel> consumePayCModels = null;
            if (consumePayList?.Count > 0)
            {
                consumePayCModels = new List<MVip.Contract.Param.ConsumePayCModel>();
                consumePayList.ForEach(t =>
                {
                    consumePayCModels.Add(new MVip.Contract.Param.ConsumePayCModel()
                    {
                        PayType = (MVip.Code.Enum.PayType)t.PayType,
                        Amount = t.Amount,
                        PayNo = t.PayNo
                    });
                });
            }

            //调用第三方接口
            var response = MallCardHelper.MallCardOutSideHelper.ReturnConsume(new MVip.Contract.Param.ReturnConsumeParam()
            {
                MallID = MallID,
                Channel = (int)channel,
                Amount = consBonusHistory.Amount,
                TranslateTime = consBonusHistory.TradeTime,
                ShopID = shopID,
                ShopCode = shopCode,
                SerialNo = consBonusHistory.TradeSerialNo,
                ReturnAmount = Amount,
                QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, Mobile = mallcard.Mobile, DisplayCardNo = mallcard.CardNo },
                PosNo = consBonusHistory.DeviceID,
                IsAmountDifference = isAmountDifference,
                BonusAmountDifference = bonusAmountDifference,
                CurrentReturnID = returnBonusHistoryID,
                RefID = consBonusHistory.TradeID,
                UpdatorID = updateID.ToString(),
                Updator = updator,
                IsOnlyCheck = isOnlyCheck,
                Remark = remarks,
                ReturnSerialNo=returnSerialNo,
                IsDifferenceReturn=isAliPay,
                ConsumePay=consumePayCModels
            });
            if (response.Code == 1)
            {
                ///成功或者重试成功
                if (response.Data.Code == 1 || response.Data.Code == 3105)
                {
                    if (response.Data.result != null)
                    {
                        double bonusDifference;
                        if (double.TryParse(response.Data.result.BonusDifference, out bonusDifference))
                        {
                            rcdmodel.BonusDifference = bonusDifference;
                        }

                        long currentReturnID;
                        if (long.TryParse(response.Data.result.CurrentReturnID, out currentReturnID))
                        {
                            rcdmodel.CurrentReturnID = currentReturnID;
                        }

                        double realBonus;
                        if (double.TryParse(response.Data.result.RealBonus, out realBonus))
                        {
                            rcdmodel.RealBonus = realBonus;
                        }

                        rcdmodel.ComsumeBonus = response.Data.result.ComsumeBonus;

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
                            double resRealBonus = -Math.Abs(realBonus);
                            double resComsumeBonus = -Math.Abs(response.Data.result.ComsumeBonus);
                            long cardTypeID = 0;
                            //获取返回的积分前会员等级
                            if (!string.IsNullOrEmpty(response.Data.result.CardTypeID))
                            {
                                var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.Code == response.Data.result.CardTypeID && t.Status == Mall.Enum.Status.Normal);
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
                }
                else if (response.Data.Code == ConsumeCodeEnum.BonusNeedDifference.GetValue())
                {
                    if (response.Data.result != null)
                    {
                        rcdmodel.DStatus = ConsumeCodeEnum.BonusNeedDifference.GetValue();
                        rcdmodel.Message = ConsumeCodeEnum.BonusNeedDifference.GetDesc();
                        rcdmodel.BonusSyncState = (SyncState)response.Data.result.BonusSyncState;
                        rcdmodel.BonusErrMsg = response.Data.result.BonusErrMsg;
                        double bonusDifference;
                        if (double.TryParse(response.Data.result.BonusDifference, out bonusDifference))
                        {
                            rcdmodel.BonusDifference = bonusDifference;
                        }
                        long currentReturnID;
                        if (long.TryParse(response.Data.result.CurrentReturnID, out currentReturnID))
                        {
                            rcdmodel.CurrentReturnID = currentReturnID;
                        }
                    }
                }
                else
                {
                    rcdmodel.DStatus = response.Data.Code;
                    rcdmodel.Message = response.Data.ErrMsg;
                    rcdmodel.BonusSyncState = SyncState.Fail;
                    rcdmodel.BonusErrMsg = response.Data.ErrMsg;
                }
            }
            else
            {
                rcdmodel.DStatus = response.Code;
                rcdmodel.Message = response.Message;
                rcdmodel.BonusSyncState = SyncState.Fail;
                rcdmodel.BonusErrMsg = response.Message;
            }

            return rcdmodel;
        }
    }
}
