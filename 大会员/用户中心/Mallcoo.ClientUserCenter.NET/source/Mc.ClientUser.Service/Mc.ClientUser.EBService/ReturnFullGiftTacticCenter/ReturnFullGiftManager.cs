using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.ReturnFullGiftTacticCenter
{
    public class ReturnFullGiftManager
    {
        #region 仓储
        private static ReturnFullGiftBusTaskRepo returnFullGiftBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnFullGiftBusTaskRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static ReturnConsumeRewardHistoryRepo returnConsumeRewardHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnConsumeRewardHistoryRepo>();
            }
        }
        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.ReturnFullGiftBusTask task)
        {
            ResponseModel res = new ResponseModel();

            var consBonus = await consBonusHistoryRepo.GetAsync(t => t.ID == task.RefID);
            if (consBonus == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "消费积分记录不存在";
                return res;
            }

            var mallID = consBonus.MallID;
            var userID = consBonus.UserID;

            //TODO 查询IMS营销信息
            var imsRes = await IMS.Client.ServiceClient.GetInstance.GetOrderSendRes(new IMS.Service.ContractModel.GetOrderSendRequest()
            {
                mallID = mallID,
                userID = userID,
                tradeID = consBonus.TradeID
            });

            if (imsRes.Code != CodeEnum.Success.GetValue())
            {
                res.Code = imsRes.Code;
                res.Message = imsRes.Message;
                return res;
            }

            var imsResult = imsRes.result;
            if (imsResult == null || imsResult.Count == 0)
            {
                return res;
            }

            //当前退货退积分单
            var curReturnBonusHistory = await returnBonusHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == consBonus.ID && t.MallID == mallID && t.CurrentReturnID == task.CurrentReturnID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var curRBHID = curReturnBonusHistory != null ? curReturnBonusHistory.ID : 0;

            //TODO 积分退还
            #region 积分退还
            //IMS营销积分
            var imsBonusList = imsResult.Where(t => t.Type == "bonus").ToList();
            if (imsBonusList?.Count > 0)
            {
                var bonusRewardList = new List<ReturnConsumeRewardHistory>();
                foreach (var item in imsBonusList)
                {
                    ///判断这笔奖励(积分)是否是这笔消费积分单退过的
                    var rcrModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == consBonus.ID && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Bonus && t.BonusBussinessID == item.BussinessID && t.Bonus == item.BonusNum, readPreference: ReadPreference.PrimaryPreferred);
                    if (rcrModel != null)
                    {
                        continue;
                    }
                    //判断这笔奖励(积分)是否是其他消费积分单退过的 (多笔消费积分单触发的营销奖励)EventSerialNo 事件ID唯一
                    var rcrNoModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.MallID == mallID && t.EventSerialNo == item.EventSerialNo && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Bonus && t.BonusBussinessID == item.BussinessID && t.Bonus == item.BonusNum, readPreference: ReadPreference.PrimaryPreferred);
                    if (rcrNoModel != null)
                    {
                        continue;
                    }

                    bonusRewardList.Add(new ReturnConsumeRewardHistory()
                    {
                        ConsBonusHistoryID = consBonus.ID,
                        ReturnBonusHistoryID = curRBHID,
                        CurrentReturnID = task.CurrentReturnID,
                        MallID = mallID,
                        UserID = userID,
                        TradeID = consBonus.TradeID,
                        RewardID = item.PlanID,
                        RewardName = item.PlanName,
                        RewardCentent = $"{item.BonusNum}积分",
                        RewardType = Enum.ReturnRewardType.Bonus,
                        BonusBussinessID = item.BussinessID,
                        Bonus = item.BonusNum,
                        BonusRefID = item.BussinessID,
                        BonusAction = (BonusAction)item.BonusAction,
                        DistributionChannel = Enum.DistributionChannel.IMS,
                        EventSerialNo = item.EventSerialNo
                    });
                }

                if (bonusRewardList?.Count > 0)
                {
                    foreach (var item in bonusRewardList)
                    {
                        Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse bonusRes = new Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse();
                        try
                        {
                            var rollBackRefID = string.Format("{0}{1}", item.BonusBussinessID, (item.CurrentReturnID > 0 ? item.CurrentReturnID : task.CurrentReturnID).ToString());
                            bonusRes = await Service.BonusService.ModifyVipBonusRevoke(new Service.ContractModel.ModifyVipBonusRevokeRequest()
                            {
                                MallID = mallID,
                                UserID = userID,
                                RefID = item.BonusBussinessID,
                                BonusAction = item.BonusAction,
                                RollBackRefID = rollBackRefID
                            });
                        }
                        catch (Exception ex)
                        {
                            bonusRes.Code = -1;
                            bonusRes.Message = "超时";
                        }

                        if (bonusRes != null)
                        {
                            if (bonusRes.Code == 1)
                            {
                                item.ReturnResult = ReturnResult.Success;
                                item.FailReason = "";
                            }
                            else
                            {
                                item.ReturnResult = ReturnResult.Fail;
                                item.FailReason = bonusRes.Message;
                            }
                        }
                        else
                        {
                            item.ReturnResult = ReturnResult.Fail;
                            item.FailReason = "超时";
                        }
                    }

                    await returnConsumeRewardHistoryRepo.InsertBatchAsync(bonusRewardList);
                }
            }
            #endregion
            //TODO 券退还
            #region 券退还
            //券三级渠道ID集合
            var bussinessIDList = imsResult.Where(t => t.Type == "coupon" && !string.IsNullOrEmpty(t.BussinessID)).Select(t => t.BussinessID).ToList();
            if (bussinessIDList?.Count > 0)
            {
                var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDs(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam() { BusinessIDList = bussinessIDList, MallID = mallID, UID = userID });
                if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return res;
                }

                if (couponRes.Data == null || couponRes.Data.GetCouponListByBusinessIDsDic == null || couponRes.Data.GetCouponListByBusinessIDsDic.Count == 0)
                {
                    return res;
                }

                var couponRewardList = new List<ReturnConsumeRewardHistory>();
                foreach (var item in couponRes.Data.GetCouponListByBusinessIDsDic)
                {
                    var biOrder = imsResult.FirstOrDefault(t => t.Type == "coupon" && t.BussinessID == item.Key);
                    if (item.Value == null || item.Value.Count == 0)
                    {
                        continue;
                    }

                    foreach (var cp in item.Value)
                    {
                        ///根据券状态判断是否是不可退的券
                        if (cp.State == CouponCenter.Enum.State.Deleted || (cp.UseState != CouponCenter.Enum.UseCouponState.Normal && cp.UseState != CouponCenter.Enum.UseCouponState.Expire))
                        {
                            continue;
                        }
                        ///判断这笔奖励(券)是否是这笔消费积分单退过的
                        var rcrModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == consBonus.ID && t.DistributionChannel == Enum.DistributionChannel.IMS && t.RewardType == Enum.ReturnRewardType.Coupon && t.CouponBussinessID == biOrder.BussinessID && t.CouponVCode == cp.VCode, readPreference: ReadPreference.PrimaryPreferred);
                        if (rcrModel != null)
                        {
                            continue;
                        }
                        //判断这笔奖励(券)是否是其他消费积分单退过的 (多笔消费积分单触发的营销奖励)EventSerialNo 事件ID唯一
                        var rcrNoModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.MallID == mallID && t.EventSerialNo == biOrder.EventSerialNo && t.DistributionChannel == Enum.DistributionChannel.IMS && t.RewardType == Enum.ReturnRewardType.Coupon && t.BonusBussinessID == biOrder.BussinessID && t.CouponVCode == cp.VCode, readPreference: ReadPreference.PrimaryPreferred);
                        if (rcrNoModel != null)
                        {
                            continue;
                        }

                        couponRewardList.Add(new ReturnConsumeRewardHistory()
                        {
                            ConsBonusHistoryID = consBonus.ID,
                            ReturnBonusHistoryID = curRBHID,
                            CurrentReturnID = task.CurrentReturnID,
                            MallID = mallID,
                            UserID = userID,
                            TradeID = consBonus.TradeID,
                            RewardID = biOrder.PlanID,
                            RewardName = biOrder.PlanName,
                            RewardCentent = cp.Name,
                            RewardType = Enum.ReturnRewardType.Coupon,
                            DistributionChannel = Enum.DistributionChannel.IMS,
                            CouponID = cp.CouponID,
                            CouponName = cp.Name,
                            CouponBussinessID = biOrder.BussinessID,
                            CouponVCode = cp.VCode,
                            EventSerialNo = biOrder.EventSerialNo
                        });
                    }
                }

                if (couponRewardList?.Count > 0)
                {
                    var vCodes = couponRewardList.Select(t => t.CouponVCode).ToList();
                    List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel> cancelByBusinessIDModels = null;
                    var couponCode = 0;
                    var couponMessage = "";
                    try
                    {
                        //券作废接口
                        var couponCancelRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
                        {
                            MallID = mallID,
                            UID = userID,
                            VCodes = vCodes,
                            ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.UserSystem,
                            ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                        });
                        couponCode = (int)couponCancelRes.Code;
                        couponMessage = couponCancelRes.Message;
                        cancelByBusinessIDModels = couponCancelRes.Data;

                    }
                    catch (Exception ex)
                    {
                        couponCode = -1;
                        couponMessage = "超时";
                    }

                    foreach (var item in couponRewardList)
                    {
                        if (couponCode == 1 && cancelByBusinessIDModels?.Count > 0)
                        {
                            var cbModel = cancelByBusinessIDModels.FirstOrDefault(t => t.BussinessID == item.CouponBussinessID && t.VCode == item.CouponVCode);
                            if (cbModel != null)
                            {
                                if (cbModel.Code == Coupon.API.ClientCode.APIClientCode.Success || cbModel.Code == Coupon.API.ClientCode.APIClientCode.CancelCouponAgain)
                                {
                                    item.ReturnResult = ReturnResult.Success;
                                    item.FailReason = "";
                                }
                                else
                                {
                                    item.ReturnResult = ReturnResult.Fail;
                                    item.FailReason = cbModel.CodeMsg;
                                }
                            }
                            else
                            {
                                item.ReturnResult = ReturnResult.Fail;
                                item.FailReason = "券退还失败";
                            }
                        }
                        else
                        {
                            item.ReturnResult = ReturnResult.Fail;
                            item.FailReason = string.IsNullOrEmpty(couponMessage) ? "券退还失败" : couponMessage;
                        }
                    }

                    await returnConsumeRewardHistoryRepo.InsertBatchAsync(couponRewardList);
                }
            } 
            #endregion
            return res;
        }
    }
}
