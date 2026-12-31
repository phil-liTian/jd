using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
namespace Mc.ClientUser.Service.TaskService.ConsumeBonusUnlockedTask
{
    public class ConsumeBonusUnlockedService
    {
        #region 仓储
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }

        private static ReturnCouponHistoryRepo returnCouponHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnCouponHistoryRepo>();
            }
        }
        #endregion
        public static async Task ConsumeBonusUnlockedJob()
        {
            DateTime time = DateTime.Now.AddMinutes(-10);
            var consList = await consBonusHistoryRepo.GetListAsync(t => t.ReturnLock == true && t.UpdateTime <= time);
            if (consList != null && consList.Count > 0)
            {
                foreach (var item in consList)
                {
                    var rbHistory = await returnBonusHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == item.ID && t.CurrentReturnID == item.CurrentReturnID && t.Status == Mall.Enum.Status.Normal&&t.SyncState==SyncState.Processing, readPreference: ReadPreference.PrimaryPreferred);
                    if (rbHistory != null)
                    {
                        //补差价的退货退积分订单
                        if (rbHistory.BonusErrCode == 3103)
                        {
                            await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == rbHistory.ID, ReturnBonusHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted), writeConcern: WriteConcern.Acknowledged);
                            await returnCouponHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == item.MallID && t.ConsBonusHistoryID == item.ID && t.CurrentReturnID == item.CurrentReturnID && t.Status == Mall.Enum.Status.Normal, ReturnCouponHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                        }
                        else if(rbHistory.BonusErrCode!=1)//其他处理中退积分失败的订单处理为最终失败
                        {
                            await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == rbHistory.ID, ReturnBonusHistoryRepo.Update.Set(t => t.SyncState,SyncState.Fail), writeConcern: WriteConcern.Acknowledged);
                        }
                        
                        ///解锁消费积分记录表
                        await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsBonusHistoryRepo.Update.Set(t => t.ReturnLock, false).Set(t => t.CurrentReturnID, 0).Set(t => t.ConsRefundType, ConsRefundType.UnRefund).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    }
                    //await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ConsBonusHistoryID == item.ID && t.CurrentReturnID == item.CurrentReturnID && t.Status == Mall.Enum.Status.Normal && t.BonusErrCode == 3103, ReturnBonusHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted), writeConcern: WriteConcern.Acknowledged);
                    //await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, ConsBonusHistoryRepo.Update.Set(t => t.ReturnLock, false).Set(t => t.CurrentReturnID, 0).Set(t => t.ConsRefundType, ConsRefundType.UnRefund).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    ////退券单解冻
                    //var returnCoupon = await returnCouponHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == item.ID && t.MallID == item.MallID && t.UID == item.UserID && t.Status == Mall.Enum.Status.Freezed);
                    //if (returnCoupon != null)
                    //{
                    //    //Coupon.API.ContractModel.APIResponse<Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Model> couponRes = new Coupon.API.ContractModel.APIResponse<Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Model>();
                    //    try
                    //    {
                    //        if (returnCoupon.BussinessIDList != null && returnCoupon.BussinessIDList.Count > 0)
                    //        {
                    //            foreach (var bus in returnCoupon.BussinessIDList)
                    //            {
                    //                ///冻结券
                    //                Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2(new Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                    //                {
                    //                    IsAllSuccess = false,
                    //                    IsFreeze = false,
                    //                    BussinessID = bus,
                    //                    MallID = item.MallID,
                    //                    UserID = item.UserID,
                    //                    ChangePeople = "会员系统",
                    //                    ChangePeopleID = 1,
                    //                    ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.UserSystem,
                    //                    ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web
                    //                });
                    //            }
                    //        }

                    //    }
                    //    catch (Exception ex)
                    //    {

                    //    }

                    //    await returnCouponHistoryRepo.FindOneAndUpdateAsync(t => t.ID == returnCoupon.ID && t.Status == Mall.Enum.Status.Freezed, ReturnCouponHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    //    //if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponRes.Data != null && couponRes.Data.IsSuccess)
                    //    //{
                    //    //    await returnCouponHistoryRepo.FindOneAndUpdateAsync(t => t.ID == returnCoupon.ID && t.Status == Mall.Enum.Status.Freezed, ReturnCouponHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    //    //}
                    //}
                }
            }
        }
    }
}
