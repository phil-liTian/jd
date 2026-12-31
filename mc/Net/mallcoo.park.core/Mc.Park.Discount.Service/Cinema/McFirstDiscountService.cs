using Mc.Cinema.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 影院 首单权益
    /// </summary>
    //[ParameterCheck(false)]
    public class McFirstDiscountService : CinemaServiceBase, IDiscountService
    {
        public McFirstDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.BuyCount <= 0 || request.UID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var cinemaConfig = await cinemaConfigRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.OpenStatus == Cinema.Enum.CinemaOpenStatus.Normal);
            if (cinemaConfig == null)
            {
                result.Code = CodeEnum.CinemaConfigNotExist.GetValue();
                result.Message = CodeEnum.CinemaConfigNotExist.GetDesc();
                return result;
            }
            var cinemaDiscount = await cinemaDiscountRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID);
            if (cinemaDiscount == null)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = CodeEnum.CinemaDiscountNotExist.GetDesc();
                return result;
            }
            var usedInfo = await firstAllowanceUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.UID == request.UID);
            if (usedInfo != null)
            {
                result.Code = CodeEnum.RightHasUsed.GetValue();
                result.Message = CodeEnum.RightHasUsed.GetDesc();
                return result;
            }
            if (cinemaDiscount.FirstAllowance.Discount == 0)
            {
                result.Code = CodeEnum.RightHasUsed.GetValue();
                result.Message = "首单补贴未配置";
                return result;
            }
            if (cinemaDiscount.FirstAllowance.RemainPrize == 0)
            {
                result.Code = CodeEnum.RightHasUsed.GetValue();
                result.Message = "优惠预算不足,无法使用";
                return result;
            }
            if (cinemaDiscount.FirstAllowance.IsDeadline && cinemaDiscount.FirstAllowance.StartTime.HasValue && cinemaDiscount.FirstAllowance.EndTime.HasValue)
            {
                if (DateTime.Now < cinemaDiscount.FirstAllowance.StartTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "首单补贴优惠未开始";
                    return result;
                }
                if (DateTime.Now > cinemaDiscount.FirstAllowance.EndTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "首单补贴优惠已结束";
                    return result;
                }
            }
            //if (!string.IsNullOrEmpty(cinemaDiscount.FirstAllowance.Desc))
            //    result.Data.RuleName = cinemaDiscount.FirstAllowance.Desc;

            //if (cinemaDiscount.FirstAllowanceIsOpen)
            //{
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = request.UID.ToString();
            if (cinemaDiscount.FirstAllowance.DiscountType == Mc.Cinema.Enum.DiscountType.Single)
            {
                m.Amount = (int)cinemaDiscount.FirstAllowance.Discount;                
            }
            else
            {
                if (cinemaDiscount.FirstAllowance.UserDiscountNumber > request.BuyCount)
                    m.Amount = (int)cinemaDiscount.FirstAllowance.Discount * request.BuyCount;
                else
                    m.Amount = (int)cinemaDiscount.FirstAllowance.Discount * cinemaDiscount.FirstAllowance.UserDiscountNumber;
            }
            if (m.Amount > cinemaDiscount.FirstAllowance.RemainPrize)
            {
                result.Data.IsShow = false;
                result.Code = CodeEnum.RightHasUsed.GetValue();
                result.Message = "优惠预算不足,无法使用";
                return result;
            }
            m.RightsType = 0;
            m.RightsName = $"购票首单享受优惠{(m.Amount / (double)100.0).ToString("0.##")}元";
            result.Data.RightsList.Add(m);
            //}

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.Status = result.Data.RightsList.Count > 0;
            if(request.Mobile == "15901996270" && DateTime.Now.ToString("yyyyMMdd")=="20190821")
                await Task.Delay(5000);
            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    //var usedInfo = await firstAllowanceUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.ShopID == order.ShopID && x.UID == order.UID);
                    //if (usedInfo != null)
                    //{
                    //    result.Code = CodeEnum.RightHasUsed.GetValue();
                    //    result.Message = CodeEnum.RightHasUsed.GetDesc();
                    //    return result;
                    //}

                    // 修改剩余预算
                    var isSuccess = await cinemaDiscountRepo.ModifyFirstAllowance(mallID: order.MallID, shopID: order.ShopID, amount: -(long)amount);
                    if (!isSuccess)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "首单优惠剩余预算不足";
                        return result;
                    }
                    await firstAllowanceUseInfoRepo.InsertAsync(new FirstAllowanceUseInfo(order.MallID, order.ShopID, order.UID, order.Mobile, (decimal)amount));
                    await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 5,
                                             adjustmentAmount: -(long)amount, creatorID: 0, creator: "use");
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await firstAllowanceUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID);
                    await cinemaDiscountRepo.ModifyFirstAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)rightModel.Amount);
                    await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 5,
                                             adjustmentAmount: (long)rightModel.Amount, creatorID: 0, creator: "use");
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
